# Stage opdracht Knucklehead

![](ReadMeImages/image-001.png)

_Door: Lucas Hoogerbrugge_

_Start datum: 29/11/2026_

_Eind datum: 14/12/2026_

![](ReadMeImages/image-003.png)
[Link demo video](https://youtu.be/VoWJg-JhE_w)

# Inleiding

Om op stagegesprek te mogen komen, heeft Knucklehead mij een test opdracht aangeleverd. In dit document documenteer ik de opdracht en de stappen die ik heb ondernomen.

# Staat project

Dit kopje bevind zich alleen in de git versie van de documentatie.
Hierin beschrijf ik de meest recentelijke veranderingen.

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

* Documenteer opdracht
* Maak UML (Class diagram)
* Maak Git
* Maak Unity project aan
* Maak Hand model

**Sessie 2**:

* Implementeer controller

**Sessie 3**:

* Implementeer equip & unequip

**Sessie 4**:

* Maak Gun model
* Implementeer Item metadata
* Loslaten heeft physics

**Sessie 5**:

* Implementatie basis gun en raycast logica
* Test level opzetten

**Sessie 6**:

* Meer schiet modus toevoegen

**Sessie 7**:

* Input system verbeteren

**Sessie 8**:

* Implementeer flashlight
* Implementeer extra feature Glowstick

**Sessie 9**:

* Implementeer extra feature Deur

**Sessie 10**:

* Code-cleanup, notatie, documentatie, en presentatie video

# Eindresultaat

Ik heb de basis van de opdracht geïmplementeerd. 
Zie hier kort samengevat wat dit was:
* Equipment inventory
* Gun, met verschillende schietmodus
* Ammo-clip die in de gun geladen kan worden
* Flashlight die aan en uit kan
* Steen die gegooid kan worden
* Hoed die opgedaan kan worden

Hiernaast heb ik ook extra toegevoegd:
* Een gloeistok die gloeit als je hem schudt
* Zelfgemaakte 3d modellen voor items en de handen
* Wii remote speler input, zodat de demo voelt als een nabootsing van VR
* Een deur met handel die de speler kan openen
* In wereld knoppen om van test scenario te veranderen
Via mijn implementatie wil ik laten zien dat ik geef om een visueel aantrekkelijk en passend eindresultaat. Hiernaast is mijn code geïmplementeerd op een manier waarop gebouwd en/of verbeterd kan worden in de toekomst. (Zie notaties)

## Wat had beter gekund?

Mijn implementatie van het input systeem voelt niet dynamisch genoeg, en voelt rommelig om mee te werken. Ik vermoed dat dit komt omdat ik hier niet genoeg ben ingedoken voordat ik mijn UML had gemaakt.
Hier wil ik in de toekomst op verbeteren.
Naast mijn code heb ik ook modellen gemaakt. Mijn doel hiermee was om mijn creatieve kant te laten zien, en om mijzelf afwisselend werk te geven (daardoor kan ik langer werken). Maar helaas heb ik hier en daar soms iets te lang aan de modellen gezeten. In de toekomst wil ik hier beter mijn tijd voor blokken, zodat ik er niet te lang aan zit.

# Zie hier het eindresultaat in deze korte demonstratie video

[Link demo video](https://youtu.be/VoWJg-JhE_w)
