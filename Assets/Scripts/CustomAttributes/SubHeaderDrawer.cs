using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SubHeaderAttribute))]
public class SubHeaderDrawer : DecoratorDrawer
{
    private const float LineHeight = 18f;
    private const float TopPadding = 6f;

    public override float GetHeight() => LineHeight + TopPadding;

    public override void OnGUI(Rect position)
    {
        SubHeaderAttribute attr = (SubHeaderAttribute)this.attribute;
        Rect labelRect = new Rect(
            position.x + 8f,
            position.y + TopPadding,
            position.width - 8f,
            LineHeight
        );

        GUIStyle style = new(EditorStyles.miniBoldLabel)
        {
            normal = { textColor = new Color(0.72f, 0.72f, 0.72f) }
        };

        EditorGUI.LabelField(labelRect, attr.text, style);
    }
}