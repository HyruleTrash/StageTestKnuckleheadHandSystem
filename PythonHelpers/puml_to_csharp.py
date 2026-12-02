from __future__ import annotations

import argparse
import re
from dataclasses import dataclass, field
from pathlib import Path


@dataclass
class TypeSpec:
    kind: str  # "interface", "enum", "class", "abstract class", "entity"
    name: str
    members: list[str] = field(default_factory=list)
    bases: list[str] = field(default_factory=list)


BLOCK_START_RE = re.compile(
    r"^\s*(?:(abstract\s+class|interface|enum|class|entity))\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?:\{)?\s*$"
)
SINGLE_LINE_TYPE_RE = re.compile(
    r"^\s*(?:(abstract\s+class|interface|enum|class|entity))\s+([A-Za-z_][A-Za-z0-9_]*)\s*$"
)
REL_RE = re.compile(
    r"^\s*([A-Za-z_][A-Za-z0-9_]*)\s+([.<>|*o-]+)\s+([A-Za-z_][A-Za-z0-9_]*)\s*(?::.*)?$"
)


def parse_plantuml(puml_text: str) -> dict[str, TypeSpec]:
    specs: dict[str, TypeSpec] = {}
    current: TypeSpec | None = None
    brace_depth = 0

    def ensure_spec(kind: str, name: str) -> TypeSpec:
        normalized_kind = " ".join(kind.split())
        if name not in specs:
            specs[name] = TypeSpec(kind=normalized_kind, name=name)
        elif specs[name].kind == "class" and normalized_kind != "class":
            specs[name].kind = normalized_kind
        return specs[name]

    for raw_line in puml_text.splitlines():
        line = raw_line.strip()
        if not line or line.startswith("@") or line.startswith("'") or line.startswith("note "):
            continue

        if current is None:
            m = BLOCK_START_RE.match(line)
            if m:
                spec = ensure_spec(m.group(1), m.group(2))
                if line.endswith("{"):
                    current = spec
                    brace_depth = 1
                continue

            m_single = SINGLE_LINE_TYPE_RE.match(line)
            if m_single:
                ensure_spec(m_single.group(1), m_single.group(2))
                continue

            m_rel = REL_RE.match(line)
            if m_rel:
                left, arrow, right = m_rel.group(1), m_rel.group(2), m_rel.group(3)
                ensure_spec("class", left)
                ensure_spec("class", right)

                # Inheritance / realization arrows: Base <|-- Derived or Derived --|> Base
                if "<|--" in arrow or "<|.." in arrow:
                    ensure_spec("class", left)
                    child = ensure_spec("class", right)
                    if left not in child.bases:
                        child.bases.append(left)
                elif "--|>" in arrow or "..|>" in arrow:
                    ensure_spec("class", right)
                    child = ensure_spec("class", left)
                    if right not in child.bases:
                        child.bases.append(right)
        else:
            brace_depth += line.count("{") - line.count("}")
            if brace_depth <= 0:
                current = None
                brace_depth = 0
                continue
            current.members.append(line)

    return specs


def split_member_line(line: str) -> tuple[str, str | None]:
    """Splits a member line into code and an optional inline comment."""
    comment: str | None = None
    in_string = False
    for i, ch in enumerate(line):
        if ch == '"':
            in_string = not in_string
        elif not in_string and line[i : i + 2] == "//":
            comment = line[i + 2 :].strip()
            line = line[:i].strip()
            break
    return line.strip(), comment


def clean_member_prefix(line: str) -> str:
    return re.sub(r"^\{\s*(?:method|field)\s*\}\s*", "", line, flags=re.IGNORECASE).strip()


def format_enum_values(members: list[str]) -> list[str]:
    values: list[str] = []
    for raw in members:
        code, comment = split_member_line(raw)
        for token in code.split(","):
            item = token.strip().rstrip(";")
            if not item:
                continue
            item = re.sub(r"[^A-Za-z0-9_=]", "", item)
            if item:
                values.append(item)
    return values


def format_interface_member(raw: str, interface_name: str) -> str:
    code, comment = split_member_line(raw)
    code = clean_member_prefix(code).rstrip(";").strip()
    suffix = f" // {comment}" if comment else ""

    # Auto-property style: "string ItemName {get; set;}"
    prop_match = re.match(r"^(.+?)\s+(\w+)\s*\{(.*)\}$", code)
    if prop_match:
        prop_type, prop_name, accessors = prop_match.groups()
        clean_acc = " ".join(part.strip().capitalize() + ";" for part in accessors.split(";") if part.strip())
        return f"{prop_type.strip()} {prop_name} {{ {clean_acc} }}{suffix}"

    # Method style: "WhileEquipped()" or "void WhileEquipped()"
    if "(" in code and code.endswith(")"):
        sig = code
        first_token = sig.split("(", 1)[0].strip().split()[-1]
        # If there's no return type token before method name, default to void
        before_paren = sig.split("(", 1)[0].strip()
        if " " not in before_paren:
            sig = f"void {sig}"
        return f"{sig};{suffix}"

    # Fallback field/property on interface
    parts = code.split()
    if len(parts) >= 2:
        m_type = " ".join(parts[:-1])
        m_name = parts[-1]
        return f"{m_type} {m_name} {{ get; set; }}{suffix}"

    return f"// TODO ({interface_name}): {raw}"


def format_class_member(raw: str, class_name: str) -> str:
    code, comment = split_member_line(raw)
    code = clean_member_prefix(code).rstrip(";").strip()
    suffix = f" // {comment}" if comment else ""

    if not code:
        return f"//{suffix}" if suffix else ""

    # Malformed field without type in diagram, e.g. "EquipmentInventory"
    if " " not in code and "(" not in code:
        field_name = code[0].lower() + code[1:]
        return f"public {code} {field_name};{suffix}"

    # Property style: "string ItemName {get; set;}"
    prop_match = re.match(r"^(.+?)\s+(\w+)\s*\{(.*)\}$", code)
    if prop_match:
        prop_type, prop_name, accessors = prop_match.groups()
        clean_acc = " ".join(part.strip().lower() + ";" for part in accessors.split(";") if part.strip())
        return f"public {prop_type.strip()} {prop_name} {{ {clean_acc} }}{suffix}"

    # Method style: "WhileEquipped()" or "Equip(IEquipable newEquip)"
    if "(" in code and code.endswith(")"):
        before_paren = code.split("(", 1)[0].strip()
        if " " not in before_paren:
            code = f"void {code}"
        if not re.match(r"^(public|private|protected|internal)\b", code):
            code = f"public virtual {code}"
        return f"{code}\n        {{\n            throw new System.NotImplementedException();\n        }}{suffix}"

    # Field style: "Vector3 offset" or "Action OnEquip"
    parts = code.rsplit(" ", 1)
    if len(parts) == 2:
        field_type, field_name = parts[0].strip(), parts[1].strip()
        if not re.match(r"^(public|private|protected|internal)\b", field_type):
            field_type = f"public {field_type}"
        return f"{field_type} {field_name};{suffix}"

    return f"// TODO ({class_name}): {raw}"


def render_csharp_file(spec: TypeSpec, namespace: str) -> str:
    lines: list[str] = [
        "using System;",
        "",
        f"namespace {namespace}",
        "{",
    ]

    if spec.kind == "enum":
        lines.append(f"    public enum {spec.name}")
        lines.append("    {")
        enum_vals = format_enum_values(spec.members)
        for idx, val in enumerate(enum_vals):
            comma = "," if idx < len(enum_vals) - 1 else ""
            lines.append(f"        {val}{comma}")
        lines.append("    }")

    elif spec.kind == "interface":
        base_clause = f" : {', '.join(spec.bases)}" if spec.bases else ""
        lines.append(f"    public interface {spec.name}{base_clause}")
        lines.append("    {")
        for member in spec.members:
            formatted = format_interface_member(member, spec.name)
            for m_line in formatted.splitlines():
                lines.append(f"        {m_line}")
        lines.append("    }")

    else:
        abstract_kw = "abstract " if spec.kind == "abstract class" else ""
        base_clause = f" : {', '.join(spec.bases)}" if spec.bases else ""
        lines.append(f"    public {abstract_kw}class {spec.name}{base_clause}")
        lines.append("    {")
        for member in spec.members:
            formatted = format_class_member(member, spec.name)
            for m_line in formatted.splitlines():
                lines.append(f"        {m_line}" if m_line else "")
        lines.append("    }")

    lines.append("}")
    lines.append("")
    return "\n".join(lines)


def generate_csharp_files(puml_text: str, output_dir: Path, namespace: str) -> list[Path]:
    specs = parse_plantuml(puml_text)
    output_dir.mkdir(parents=True, exist_ok=True)
    written: list[Path] = []

    for name, spec in specs.items():
        file_path = output_dir / f"{name}.cs"
        file_path.write_text(render_csharp_file(spec, namespace), encoding="utf-8")
        written.append(file_path)

    return written


def main() -> None:
    parser = argparse.ArgumentParser(description="Convert PlantUML class diagram to C# files.")
    parser.add_argument("input_puml", type=Path, help="Path to the .puml file")
    parser.add_argument("-o", "--output", type=Path, default=Path("GeneratedCSharp"), help="Output directory")
    parser.add_argument("-n", "--namespace", type=str, default="EquipmentSystem", help="C# namespace")
    args = parser.parse_args()

    puml_text = args.input_puml.read_text(encoding="utf-8")
    files = generate_csharp_files(puml_text, args.output, args.namespace)
    print(f"Generated {len(files)} C# files in '{args.output}'.")


if __name__ == "__main__":
    main()