# Tundra Ökoszisztéma Szimuláció – Objektumorientált Szoftvertervezés

**Készségek és technológiák:** 
`C#` | `UML Tervezés` | `Objektumorientált Programozás (OOP)` | `Tervezési Minták (Visitor, Template Method)`

Egy komplex szoftverfejlesztési projektfeladat megoldása, amely a tundra élővilágának (ragadozók és zsákmányállatok) körökre osztott szimulációját valósítja meg. A fejlesztés egy teljes körű szoftvertervezési fázissal indult UML diagramok segítségével, majd a szigorú tervezési elvek és szoftverfejlesztési minták alkalmazásával került implementálásra C# környezetben.

## Szoftvertervezés és Architektúra

A kódolást megelőzően a rendszer magas szintű logikája és az osztályok közötti kapcsolatok az alábbi diagramok és tervek alapján lettek definiálva:

### 1. Használati eset (Use-case) diagram
A ragadozó- és zsákmánykolóniák szempontjából lényeges folyamatok, a rendszer határainak és a különböző aktorok interakcióinak vizuális ábrázolása.

<img width="887" height="650" alt="use-case" src="https://github.com/user-attachments/assets/518e8032-93d5-496b-8a2b-e652cda51ce8" />

### 2. Felhasználói történetek (User Stories)
A rendszer működésének és az egyes állapottér-átmeneteknek a részletes, szöveges specifikációja agilis (Given-When-Then) formátumban.

<img width="713" height="906" alt="user-story" src="https://github.com/user-attachments/assets/cf229097-2e07-45d1-abf1-5a7b97cba2c2" />

### 3. Kommunikációs és Objektum diagram
A futásidejű példányok (objektumok) állapotának, valamint a közöttük lezajló üzenetváltásoknak (metódushívásoknak) a modellezése a szimulációs körök során.

<img width="558" height="811" alt="komm-es-objektum-diagram" src="https://github.com/user-attachments/assets/f07ab0e1-d650-4c8f-a604-1078a1b63d0f" />

### 4. Osztálydiagram
A program statikus szerkezete. A diagramon jól látható az absztrakt ősosztályok kialakítása, az öröklődési hierarchia, valamint a tervezési minták (Látogató / Sablonfüggvény) implementálásához szükséges robusztus struktúra.

<img width="1550" height="836" alt="osztaly-diagram" src="https://github.com/user-attachments/assets/917435bd-1b41-4cce-b0fb-c655d211fa5d" />

---

> **Fejlesztői megjegyzés:** A projekt célja annak demonstrálása, hogyan lehet egy sokrétű üzleti logikával rendelkező problémát professzionális szoftvertervezési eszközökkel (UML) modellezni, majd bevált programozási mintákkal letisztult, skálázható C# kóddá alakítani.
