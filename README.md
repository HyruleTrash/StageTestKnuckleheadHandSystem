# Stage opdracht Knucklehead

![](ReadMeImages/image-001.png)

_Door: Lucas Hoogerbrugge Datum: 29/11/2026_

# Inleiding

Om op stagegesprek te mogen komen, heeft Knucklehead mij een test opdracht aangeleverd. In dit document documenteer ik de opdracht en de stappen die ik heb ondernomen.

# Staat project

Dit kopje bevind zich alleen in de git versie van de documentatie.
Hierin beschrijf ik de meest recentelijke veranderingen.

## Staat:

Class diagram net afgerond, heb Gemini een python script laten schrijven dat deze bestanden automatisch genereerd.
Deze bestanden heb ik opgeschoont en in folders geplaatst

Ik heb ook een hand model gemaakt en gerigged, deze zit nu in het unity project

![](ReadMeImages/image-003.png)

Hierna heb ik een wii controller geconnect met een api en interprator van een oud project.
En basis pak op en laat los geimplementeerd voor items/ equipment

![](ReadMeImages/image-004.png)

En een systeem dat me tussen de twee handen laat verwisselen. Dit systeem schakeld de verschillende input handlers uit per hand.

![](ReadMeImages/image-006.png)

Hierna heb ik een pistool model toegevoegd, dat een standaard rotatie heeft (andere objecten hebben dat niet)

![](ReadMeImages/image-005.png)

# Opdracht

Implementeer een equipment system in Unity (met C#) om items te beheren die een speler in zijn handen (en op zijn hoofd) kan dragen en gebruiken.

## Context

Een speler heeft twee handen waarin items ge-equipped kunnen worden. Items kunnen verschillende functies hebben, maar de meeste moeten op een vergelijkbare manier te gebruiken zijn (bijvoorbeeld via een knop op een controller). Het kan hierbij gaan om wapens of statische objecten. Daarnaast heeft de speler een hoofd waarop bepaalde items ge-equipped kunnen worden; deze kunnen echter niet worden gebruikt.

De kwaliteit van graphics en animaties is niet belangrijk, zolang de werking van het systeem goed wordt gedemonstreerd. Het gebruik van externe packages voor het afhandelen van interactie wordt afgeraden.

## Opdracht benodigdheden

De implementatie moet ten minste de volgende items bevatten:

- **Gun**: De gun kan een ammo-clip bevatten met kogels die afgevuurd worden. Het moet mogelijk zijn om in single mode of full automatic mode te vuren.
- **Ammo-clip**: De ammo-clip bevat een verzameling kogels. Het gebruiken van de ammo-clip in de ene hand terwijl er een gun in de andere hand is ge-equipped, moet die gun herladen en de ammo-clip verbruiken.
- **Flashlight**: Het moet mogelijk zijn om de flashlight aan of uit te zetten.
- **Rock**: Het gebruiken van de rock zorgt ervoor dat deze wordt gegooid en daarbij wordt ge-unequipped.
- **Hat**: De hat kan op het hoofd ge-equipped worden.

## Bonus opdracht (+ benodigdheden)

Implementeer een systeem waarmee de speler met zijn handen kan interacteren met objecten die niet ge-equipped kunnen worden.

- **Voorbeelden van interactieve objecten**: een deur openen, een hendel overhalen, een sleutel omdraaien of op een knop drukken.

# User stories

| Als … | Wil ik … | Omdat … |
| --- | --- | --- |
| Speler | Dingen kunnen op pakken, vasthouden, loslaten | Ze dat ik dingen kan verplaatsen of gebruiken |
| Opdrachtgever | Een pistool item met ammo clip. Met twee schiet modes | Ik hiermee kan zien dat items functionaliteit kunnen hebben binnen de implementatie |
| Opdrachtgever | Ammo clip item | Een gebruiksobject wil, dat bruikbaar is naast typische speler knoppen |
| Opdrachtgever | Flashlight item | Wil zien dat jouw code herbruikbaar is (minimale code duplicatie tussen pistool en flashlight) |
| Opdrachtgever | Steen item | Er ook items moeten zijn zonder functie |
| Opdrachtgever | Hoed item | Het item systeem niet vast moet zitten aan alleen handen, het moet dynamisch/abstract genoeg geprogrammeerd zijn |
| Opdrachtgever | Item interactie met objecten die niet op-pakbaar zijn | Wij willen zien of jij verder kunt denken dan alleen de gegeven context/ Of zien of jij verder wilt gaan dan nodig. |

### Tip Bas

“Een stap verder dan basic shapes is altijd goed meegenomen, ik en de andere dev stagiair zijn aangenomen omdat onze basis goed was en dat we een schepje bovenop legde, like extra features”

# Feature lijst

## Items (Generiek)

Items moeten bestaan in de wereld.

- Beweegbaar, en statisch.
- Met functie:
    - Via speler input,
    - Functie door aanwezigheid,
    - En functieloos.

## Handen & Hoofd

Speler moet hadden hebben die items kunnen:

- Oppakken
- Loslaten
- Vasthouden & Gebruiken

## Visuals

Simpel, duidelijk, en functioneel.
Een stapje verder dan basic shapes, maar niet verder dan dat. Geen heel spel

## Items (Specifiek)

### Gun

- Op-pakbaar
- Gebruik:
    - Schiet knop
    - Knop die schiet mode veranderd (Automatisch, single shot)
- Heeft een inventory (Ammo clip)

### Ammo clip

- Op-pakbaar
- Bevat X ammo, kan in gun gestopt worden

### Flashlight

- Op-pakbaar
- Gebruik:
    - Aan en uit, schijnt licht

### Steen

- Op-pakbaar

### Hoed

- Op-pakbaar
- Kan op hoofd gezet worden

### Een statisch item, bv deurhendel

- Kan in speler hand, maar alleen met restrictie bewegen
- Heeft impact op wereld, zoals deur van statisch naar bewegend maken.

### Gloeistok (eigen toevoeging)

- Op-pakbaar
- Wanneer snelheid X raakt, begint licht te geven. Wat langzaam daalt

# Class diagram

Deze class diagram, bevat een simpele implementatie van de benodigde features van deze opdracht.

![](ReadMeImages/image-002.png)

Ik heb ervoor gekozen deze relatief simpel te houden, omdat de context van deze opdracht niet eist voor:

- Verschillende ammo types
- Ammo dat zich voordoet als objecten met physics
    (Denk aan een shirt in een shirt canon stoppen, en deze afvuren)

# Planning

**Sessie 1**:

- Documenteer opdracht
- Maak UML (Class diagram)
- Maak Git
- Maak Unity project aan
- Maak Hand model

**Sessie 2**:

- Implementeer basis interfaces
- Implementeer equip & unequip
- Start player input (flashlight)

**Sessie 3**:

- Implementeer Metadata & hoed

**Sessie 4**:

- Implementeer gun

**Sessie 5**:

- Implementeer extra features
    - Glowstick
    - Backpack
