# Fists of Polygons: Projekt-Briefing v1 (2.5D-Fighting-Game im Low-Poly-PS1-Stil mit CRT-Filter)

Stand: 25.11.2026 · Team: Kemal-Emirkan Akkaş, Emrecan Karatas

Projektname: **Fists of Polygons** (Arbeitstitel). Repo: `fists-of-polygons`.

---

## 1. Überblick

Ein 2.5D-Fighting-Game im Low-Poly-PS1-Stil mit CRT-Filter für **zwei Spieler**. Mindestens geboten wird ein **lokaler Multiplayer am selben Gerät**. Darauf aufbauend ist ein **P2P-Online-Multiplayer zwischen zwei Geräten** das Ziel, auf das wir hinarbeiten, soweit es die Zeit zulässt. Die Figuren sind 3D-Modelle, gekämpft wird aber auf einer 2D-Achse in einer 3D-Arena mit dynamischer Kamera.

Alle Figuren teilen sich dasselbe **Grundgerüst** aus Bewegung, Hitboxen und Standard-Angriffen. Sie unterscheiden sich später durch individuelle **Spezial-Attacken und Projektile**.

Leitprinzip: **„System vor Content".** Steuerung, Kampfdynamik und Mechaniken werden zuerst an **einer Base-Stage mit einem einzigen Base-Charakter** perfektioniert. Erst danach kommt weiterer Content dazu.

### Vorbilder und Inspiration

| Spiel | Wofür es Vorbild ist |
|---|---|
| Dragon Ball FighterZ | 2.5D-Arena, dynamische Kamera, flüssiges Tempo, Effekte |
| Street Fighter | Kernmechaniken: Hitboxen, Frame-Daten, Blocken, Rundenformat |
| Tekken (v. a. Tekken 3) | Low-Poly-PS1-Look, 3D-Figuren in Fighting-Game-Arena |
| JoJo's Bizarre Adventure: All-Star Battle R | Stilisierte HUD, Kamera-Inszenierung, Charakter-Persönlichkeit |

Die Spiele sind **nur Inspiration**. Figuren, Modelle, Sprites, Namen und Sounds aus diesen Spielen kommen nicht ins Repo. Alle Inhalte sind eigen oder frei lizenziert.

## 2. Technik-Entscheidungen

| Thema | Entscheidung |
|---|---|
| Engine | **Unity**, aktuelle **LTS-Version** (genaue Version steht in der README und in `ProjectVersion.txt`, für beide gleich) |
| Sprache | **C#** |
| Rendering | **URP** (Universal Render Pipeline), PS1-Look über Shader Graph/HLSL, CRT-Filter als Post-Processing. Spielszene in niedriger Auflösung, **UI getrennt in voller Auflösung** |
| Eingabe | **Unity Input System** mit Input-Actions-Asset und Control Schemes (Tastatur, Gamepad, beliebige Kombination für zwei Spieler). Keine Gerätelogik im Code |
| Kampflogik | **Eigene deterministische Simulation** mit festem Zeitschritt (60 Hz), **kein Rigidbody/PhysX** für die Kämpfer |
| Daten | Angriffe, Charakterwerte und Tuning-Werte als **ScriptableObjects** |
| Kamera | Eigenes, schlankes Kamera-Skript (Cinemachine nur als Fallback) |
| Audio | Unity-Audio, Mixer mit Master, Music und SFX |
| Online | **P2P zwischen zwei Geräten als Zielbild** (Stretch Goal, M6), nicht Teil des MVP. Die Architektur wird von Anfang an darauf ausgelegt. Die Technik (Rollback-Netcode, Transport) wird erst in M6 nach Recherche gewählt |

**Warum keine Unity-Physik für die Kämpfer:** Unitys Physik ist nicht deterministisch und schwer genau zu steuern. Ein Fighting Game lebt von exakten Frame-Daten (Startup, Active, Recovery) und reproduzierbaren Ergebnissen. Eine eigene, kleine Simulation mit Boxen-Überschneidungen ist leichter zu verstehen, zu testen und zu balancieren.

**Warum die Architektur jetzt auf Online vorbereiten:** Rollback-Netcode setzt voraus, dass die Spielsimulation bei gleichen Eingaben immer dasselbe Ergebnis liefert und sich als Zustand speichern lässt. Wenn das von Anfang an gilt (Simulation getrennt von Darstellung, Zustand als Datenstruktur), kostet es kaum etwas. Nachträglich wäre es sehr aufwendig.

### Architekturprinzipien

- **Simulation und Darstellung sind getrennt.** Die Simulation ist reines C# ohne `UnityEngine`-Abhängigkeit und damit testbar. Unity-`MonoBehaviour`s lesen nur den Zustand und zeichnen ihn.
- **Fester Zeitschritt:** Die Simulation läuft in 60 Ticks pro Sekunde, unabhängig von der Bildrate. Alle Zeiten im Kampfsystem sind in **Frames**, nicht in Sekunden.
- **Zustand als Daten:** Der gesamte Kampfzustand liegt in einer Struktur. Ein Tick ist `(Zustand, Eingaben) → neuer Zustand`.
- **Positionen und Geschwindigkeiten in Ganzzahlen** (z. B. Tausendstel einer Einheit) statt Gleitkomma, damit das Ergebnis auf allen Rechnern identisch ist. Ob das bis zum Ende so bleibt, wird nach M2 geprüft (siehe Risiken).

### Ordnerstruktur (Zielbild)

Leere Ordner enthalten eine `.gitkeep`-Datei, weil Git keine leeren Ordner speichert. Die Struktur ist ein Plan und darf sich ändern.

```
fists-of-polygons/
├── docs/                    Briefing, Wireframes, Doku-Material
├── Assets/
│   └── _Project/            Alles Eigene, getrennt von Paketen und Beispielen
│       ├── Scripts/
│       │   ├── Simulation/      Kampflogik ohne UnityEngine (ab M2)
│       │   ├── Presentation/    Darstellung, Animation, Effekte (ab M2)
│       │   │   ├── Camera/      Dynamische Kamera (ab M1)
│       │   │   ├── UI/          HUD, Menüs, Settings (ab M4)
│       │   │   └── Config/      ScriptableObject-Definitionen
│       │   └── Input/           Eingabe und Input-Buffer (ab M1)
│       ├── Tests/EditMode/      Tests für die Simulation
│       ├── ScriptableObjects/   Instanzen (Charaktere, Angriffe, Tuning)
│       ├── Art/                 Modelle, Texturen, Materialien (ab M5)
│       ├── Shaders/             PS1- und CRT-Shader (ab M5)
│       ├── Audio/               Musik und SFX
│       ├── Prefabs/
│       ├── Scenes/
│       └── Settings/            URP- und Projekt-Einstellungen
├── Packages/, ProjectSettings/
├── README.md, CONTRIBUTING.md, CREDITS.md, LICENSE
└── .editorconfig, .gitignore, .gitattributes
```

## 3. Gameplay

### Aufbau

- Zwei Kämpfer in einer **3D-Arena**, bewegt wird auf einer **geraden 2D-Achse** (links/rechts, hoch/runter). Die Figuren sind 3D-Modelle (Low-Poly, PS1-Stil).
- Die Kamera zeigt den Kampf von der Seite, mit leichter Perspektive und Bewegung (siehe Abschnitt 5).
- Die Kämpfer sind einander **immer zugewandt**. Wechseln sie die Seite, drehen sie sich um.
- **Rundenformat:** Best of 3, Rundentimer (Startwert 99 Sekunden), Lebensleiste pro Spieler. KO oder höhere Restleben bei Zeitablauf gewinnt die Runde.

### Aktionen (MVP, Base-Charakter)

| Aktion | Beschreibung |
|---|---|
| Laufen | Vor- und zurückbewegen |
| Springen | Senkrecht, vor und zurück |
| Ducken | Verkleinert die Hurtbox, erlaubt Duck-Angriffe |
| Blocken | Hohe und tiefe Blocks, Rückwärts gehalten oder Block-Taste |
| Leichter Angriff | Schnell, wenig Schaden |
| Schwerer Angriff | Langsamer, mehr Schaden, mehr Rückstoß |

- **Keine Spezial-Attacken im MVP.** Sie kommen nach den Basismechaniken und sind je Charakter individuell.
- **Steuerung über das Unity Input System:** Die Aktionen (Bewegen, Springen, Ducken, Leicht, Schwer, Blocken, Pause) sind in einem **Input-Actions-Asset** definiert, nicht im Code. Dazu gibt es **Control Schemes** für Tastatur links (WASD und Tasten), Tastatur rechts (Pfeiltasten und Numpad) und Gamepad. Beim Start wird jedem Spieler ein Gerät zugewiesen, jede Kombination ist möglich: zwei Spieler auf einer Tastatur, Tastatur gegen Gamepad oder zwei Gamepads. Der Code fragt nie nach Gerätetypen, sondern nur nach Aktionen.
- Vorschlag für die Standardbelegung: Tastatur links A/D laufen, W springen, S ducken, J leicht, K schwer, L blocken. Tastatur rechts: Pfeiltasten und Numpad 1/2/3. Gamepad: Stick oder Steuerkreuz und drei Aktionstasten.
- Umbelegung durch die Spieler ist ein optionales Extra (das Input System unterstützt Rebinding).
- **Esc** pausiert und öffnet das Pausenmenü.

## 4. Kampfsystem

### Frame-Daten

Jeder Angriff hat drei Phasen, gemessen in Frames (60 pro Sekunde):

| Phase | Bedeutung |
|---|---|
| **Startup** | Vorlauf, der Angriff trifft noch nicht |
| **Active** | Die Hitbox ist aktiv und kann treffen |
| **Recovery** | Nachlauf, der Kämpfer ist verwundbar und kann nichts anderes tun |

Zusätzlich pro Angriff: **Schaden, Hitstun, Blockstun, Rückstoß** (Treffer und Block). Alle diese Werte stehen in ScriptableObjects (`Assets/_Project/ScriptableObjects/`), nicht im Code.

### Hitboxen

- **Hurtbox:** Bereich, in dem ein Kämpfer getroffen werden kann.
- **Hitbox:** Bereich, den ein aktiver Angriff abdeckt.
- **Pushbox:** Verhindert, dass sich die Kämpfer überlappen.
- Alle Boxen sind in der Simulation **2D-Rechtecke** relativ zur Figur. Sie sind im Debug-Modus sichtbar, damit Abstimmung und Fehlersuche einfach sind.

### Zustandsautomat

Jeder Kämpfer ist zu jedem Tick in genau einem Zustand: Idle, Walk, Jump, Crouch, Attack, Block, Hitstun, Blockstun, KO. Übergänge sind explizit definiert. Das macht das Verhalten nachvollziehbar und testbar.

### Eingabe

- Eingaben werden pro Tick abgetastet und in einem **Input-Buffer** gehalten (wenige Frames), damit Tasten kurz vor dem Ende einer Aktion noch zählen.
- Die Eingabeschicht liefert pro Spieler und Tick nur einen kleinen Datensatz (Richtung, Tasten). Die Simulation kennt keine Geräte.

### Kampffluss

- Treffer: Schaden, Hitstun, Rückstoß, kurzer **Hitstop** (Einfrieren weniger Frames für Wucht), Combo-Zähler im HUD.
- Block: reduzierter oder kein Schaden, Blockstun.
- KO beendet die Runde, kurze Zeitlupe, dann nächste Runde oder Siegscreen.

## 5. Kamera und Arena

- **Dynamische Kamera:** Sie folgt dem **Mittelpunkt** zwischen beiden Spielern, zoomt je nach Abstand (näher bei kleinem Abstand, weiter bei großem), bleibt innerhalb der Stage-Grenzen und bewegt sich weich (Dämpfung).
- Leichte Perspektive, kein starres Seitenprofil, damit der 3D-Charakter der Figuren und der Arena zur Geltung kommt.
- **Base-Stage:** Eine Arena mit festen Grenzen (Wände), ein einfacher Hintergrund. Weitere Stages kommen nach dem MVP.
- Kamera und Darstellung dürfen die Simulation nicht beeinflussen. Die Kamera liest nur Positionen.

## 6. Look: Low-Poly-PS1 und CRT

Ziel ist der Look früher 3D-Spiele (Tekken 3 als Referenz):

| Merkmal | Umsetzung |
|---|---|
| Niedrige Polygonzahl | Low-Poly-Modelle (wenige hundert bis wenige tausend Dreiecke pro Figur) |
| **Vertex Snapping / Jitter** | Shader rundet Vertexpositionen auf ein grobes Raster |
| **Affine Texture Mapping** | Verzerrtes Texturen-Mapping über Shader-Parameter |
| Niedrige Texturauflösung | Texturen klein, **Point-Filtering** (keine Glättung) |
| Niedrige Render-Auflösung | Die **Spielszene** wird in niedriger Auflösung gerendert und hochskaliert. Der Wert ist einstellbar und wird im Playtest festgelegt (Kandidaten ca. 640×360 bis 854×480). 320×240 wäre für lesbare Kämpfe zu grob |
| Dithering und begrenzte Farben | Optionaler Post-Effekt |
| **CRT-Filter** | Scanlines, leichte Bildschirmkrümmung, Bloom, Vignette, optional leichte Farbverschiebung |

- Der PS1-Look steckt in **Shadern und Materialien**, nicht in den Modellen allein. So lassen sich auch neue Figuren und Stages leicht anpassen.
- Der CRT-Filter ist fester Bestandteil des Looks, aber als **Option** in den Settings an- und ausschaltbar (Barrierefreiheit und Lesbarkeit).
- **Die UI wird getrennt von der Spielszene gerendert** (Screen Space Overlay in voller Bildschirmauflösung), damit Lebensleiste, Timer und Schrift scharf lesbar bleiben. Der CRT-Filter läuft als letzter Schritt über das Bild. Ob er auch die UI erfasst, entscheiden wir im Test in M5.
- Der Shader-Aufwand wird früh getestet (M5-Risiko), damit die Optik nicht die Spielbarkeit stört.

## 7. UI und Screens

Wireframes entstehen in `docs/ui/`.

- **Hauptmenü:** Lokal spielen (2 Spieler), Online spielen (ab M6, falls erreicht), Settings, Beenden.
- **HUD:** Lebensleiste je Spieler, Rundenzähler, Timer, Combo-Anzeige.
- **Pause** (Esc): Weiter, Settings, zurück ins Hauptmenü.
- **Runden- und Siegscreen:** Ergebnis, Rematch, Menü.
- **Settings:** Audio (Master, Music, SFX), CRT-Filter an/aus, Fenstermodus/Auflösung, Steuerung (Geräte-Zuweisung für Spieler 1 und 2, Belegung anzeigen).
- Alle sichtbaren Texte kommen aus einer zentralen Textquelle (damit DE/EN später ohne Umbau geht).

## 8. MVP und Meilensteine

| # | Meilenstein | Inhalt |
|---|---|---|
| M1 | **Setup** | Unity-Projekt mit URP und Input System, Input-Actions für zwei Spieler, Base-Stage (Blockout), Platzhalter-Kämpfer, Kamera-Grundlage |
| M2 | **Bewegung** | Simulation mit festem Zeitschritt, Laufen, Springen, Ducken, Zustandsautomat, zwei Spieler |
| M3 | **Kampf** | Hitboxen/Hurtboxes, leichter und schwerer Angriff, Block, Hitstun/Blockstun, Lebensleiste, Debug-Anzeige |
| M4 | **Spielfluss** | Rundenlogik, Timer, HUD, Menüs, Pause, Siegscreen, dynamische Kamera fertig |
| M5 | **Look** | PS1-Shader, CRT-Filter, Low-Poly-Charakter und -Stage, Effekte, Audio |
| M6 | **P2P-Online (Stretch Goal)** | Netzwerk-Prototyp mit Rollback, Verbindung zwischen zwei Geräten, Verbindungsaufbau |
| M7 | **Abschluss** | Polish, Playtests, README, Doku, Präsentation |

Die Doku (Assets, Screenshots, Probleme und Lösungen) läuft ab M1 mit und wird nicht erst in M7 geschrieben. M6 ist ein **Stretch Goal**: Nach M4 entscheiden wir gemeinsam (Go/No-Go), ob und wie früh wir damit beginnen. Wird M6 nicht rechtzeitig stabil, hat M7 Vorrang, und der lokale Modus bleibt das vollwertige Ergebnis.

**Später/optional** (nur wenn Zeit bleibt, nicht vor Abschluss der Basismechaniken): Spezial-Attacken und Projektile, zweiter Charakter, weitere Stages, Tastenumbelegung.

## 9. Risiken

- **Spielgefühl (Hitboxen, Frame-Daten)** lässt sich nur durch Spielen abstimmen. Playtests ab M3, Werte stehen als ScriptableObjects für schnelles Anpassen.
- **Asset-Beschaffung:** Passende Low-Poly-Modelle und **Animationen** (Rigging, Idle, Laufen, Angriffe) sind aufwendig. Zuerst Platzhalter, Entscheidung zu Eigenbau oder freien Assets nach M3.
- **Lizenzen:** Es dürfen nur eigene oder frei lizenzierte Assets ins öffentliche Repo (siehe 10.4).
- **PS1-Shader in URP** können mit dem Post-Processing und der Pixel-Auflösung kollidieren. Früh testen.
- **Determinismus:** Ganzzahl-Arithmetik macht den Code etwas umständlicher. Wir prüfen nach M2, ob sie sich bewährt (wichtig für P2P-Online), und halten das im zugehörigen Issue fest.
- **Unity-Merge-Konflikte** bei Szenen und Prefabs (siehe 10.5).
- **Eingabelatenz:** Bildrate und VSync wirken sich auf das Spielgefühl aus. Zeitschritt und Eingabeabtastung früh testen.
- **P2P-Online** ist ein eigenes großes Thema: Rollback-Netcode, Verbindungsaufbau hinter Routern (NAT) und Latenz. Deshalb ein Stretch Goal mit Go/No-Go nach M4. Der lokale Modus bleibt das vollwertige Ergebnis.

## 10. Konventionen

Diese Regeln gelten für beide im Team. Sie stehen auch in `CONTRIBUTING.md`.

### 10.1 Commit-Messages

Wir nutzen **Conventional Commits**:

```
<typ>(<bereich>): <kurze beschreibung>

<optionaler text: was und warum, nicht wie>

<optionaler footer: Issue-Verweise, Breaking Changes>
```

**Typen**

| Typ | Wofür |
|---|---|
| `feat` | neue Funktion für den Nutzer |
| `fix` | Fehler behoben |
| `docs` | nur Dokumentation (README, Briefing, Kommentare) |
| `style` | nur Formatierung, keine Logik |
| `refactor` | Umbau ohne Verhaltensänderung |
| `perf` | Verbesserung der Performance |
| `test` | Tests hinzugefügt oder geändert |
| `build` | Build-System, Unity-Projekteinstellungen, Pakete |
| `ci` | Automatisierung (z. B. GitHub Actions) |
| `chore` | Sonstiges ohne Einfluss auf den Code (z. B. `.gitignore`) |
| `revert` | Rücknahme eines früheren Commits |

**Bereiche (scope)**: `combat`, `movement`, `input`, `camera`, `ui`, `shader`, `stage`, `character`, `audio`, `config`, `docs`, `deps`. Neue Bereiche sind erlaubt, wenn sie sinnvoll sind. Ohne passenden Bereich darf er weggelassen werden.

**Regeln für die erste Zeile**
- Auf **Englisch**, im **Imperativ Präsens** („add", nicht „added" oder „adds").
- Klein geschrieben, **kein Punkt** am Ende.
- Möglichst höchstens 50 Zeichen, **hart maximal 72**.
- Beschreibt, **was** sich ändert, nicht wie.

**Regeln für Text und Footer**
- Leerzeile zwischen erster Zeile und Text, Zeilen im Text auf ca. 72 Zeichen umbrechen.
- Der Text erklärt **warum** etwas geändert wurde, wenn es nicht offensichtlich ist.
- Issues verknüpfen: `Closes #12` (schließt es) oder `Refs #12`.
- Breaking Changes: `!` hinter dem Bereich (`feat(config)!: rename key map`) und ein Footer `BREAKING CHANGE: …`.

**Gute Beispiele**

```
feat(combat): add hitbox and hurtbox overlap check
fix(input): drop buffered input after hitstun starts
refactor(movement): extract jump arc into config
docs(readme): add controls and installation steps
chore: add Unity gitignore entries
```

**Schlechte Beispiele** (nicht so)

```
update stuff
Fixed bug.
WIP
feat: Added the new punch thing and also changed some UI and fixed lint
```

**Atomare Commits**
- Ein Commit = **eine** logische Änderung. Keine Mischung aus Funktion, Umbau und Formatierung.
- Nach jedem Commit **öffnet sich das Projekt in Unity ohne Fehler**, und das Spiel startet.
- Lieber öfter und klein committen als selten und riesig.
- Nicht ins Repo gehören: `Library/`, `Temp/`, `Logs/`, `UserSettings/`, Build-Ausgaben, große oder geschützte Mediendateien, Passwörter und Schlüssel.

### 10.2 Branches und Pull Requests

Es gibt zwei dauerhafte Branches:

- **`main`**: stabiler, getesteter Stand. Er ist immer lauffähig und wird bewertet. Aus `main` entsteht die Präsentationsversion.
- **`dev`**: Integrationsbranch. Hier kommen alle fertigen Features zusammen und werden gemeinsam getestet.

Beide sind per Regel geschützt: Änderungen nur per **Pull Request**, kein Force-Push, nicht löschbar. Jeder Pull Request braucht **1 Approval** der jeweils anderen Person.

**Ablauf**

1. Ein Feature-Branch startet immer von `dev` (`git switch dev`, `git pull`, `git switch -c feature/12-hitbox-check`).
2. Der **Pull Request geht nach `dev`** (im PR „base: dev" prüfen). Die andere Person schaut drüber, gemerged wird per **„Squash and merge"**, damit pro PR ein sauberer Commit auf `dev` steht.
3. Auf `dev` wird getestet (Spiel in Unity starten, Szene durchspielen).
4. Läuft ein Stand (zum Beispiel ein Meilenstein), geht ein Pull Request **von `dev` nach `main`**. Hier wird per **„Create a merge commit"** gemerged (nicht Squash, sonst laufen die Branches auseinander). In die Beschreibung kommen `Closes #12, closes #13` für die enthaltenen Issues: GitHub schließt Issues nur beim Merge in den Standard-Branch `main`.
5. Nach jedem Meilenstein wird auf `main` ein Tag gesetzt (zum Beispiel `v0.1`).

**Regeln**

- **Branch-Namen**: `feature/<kurzname>`, `fix/<kurzname>`, `docs/<kurzname>`, `refactor/<kurzname>`, klein geschrieben mit Bindestrichen, optional mit Issue-Nummer (`feature/12-hitbox-check`).
- Branches sind **kurzlebig** und werden nach dem Merge gelöscht.
- **PR-Titel** folgt dem Commit-Schema (`feat(combat): add hitbox overlap check`). Die Beschreibung hat die Abschnitte **Was**, **Warum**, **Getestet** und **Refs** (verknüpftes Issue).
- **Review**: Die jeweils andere Person schaut kurz drüber, bevor gemerged wird.
- Arbeit wird als **GitHub Issues** geplant (ein Issue pro Aufgabe, zugeordnet zu einem Meilenstein aus Abschnitt 8, mit Bereichs-Label, bearbeitet von einer Person) und auf einem Board verfolgt (Todo, In Progress, Ready for review, Done). Beide sind für das gesamte Projekt verantwortlich: Jeder Pull Request wird von der anderen Person geprüft, und bei Bedarf wird gemeinsam nachgebessert. Meilensteine werden der Reihe nach abgearbeitet, innerhalb eines Meilensteins ist die Reihenfolge der Issues frei.
- **Änderungen am Plan:** Erkenntnisse während der Entwicklung werden als neue Issues erfasst und einem passenden Meilenstein oder dem Meilenstein „Backlog" (später) zugeordnet. Ändert sich eine Designentscheidung, wird dieses Briefing per `docs`-PR angepasst, die Begründung steht im PR.
- Commits und PR-Titel sind auf Englisch. Issues und PR-Beschreibungen sind auf Deutsch.

### 10.3 Code-Style (C#)

**Sprache und Formatierung**
- **Code, Kommentare und Commit-Messages auf Englisch.** Issues, Briefing und Doku auf Deutsch, die README zweisprachig.
- Formatierung regelt die **`.editorconfig`** (Einrückung, Zeilenenden LF, Klammerstil). Rider und Visual Studio setzen sie automatisch um. Formatierung wird nie von Hand diskutiert.
- **Nullable Reference Types** sind aktiviert, wo Unity es zulässt. Warnungen gelten als Fehler, die behoben werden.

**Namensgebung**

| Was | Schreibweise | Beispiel |
|---|---|---|
| Klassen, Structs, Enums, Methoden, Properties | `PascalCase` | `FighterState`, `ComputeDamage` |
| Interfaces | `PascalCase` mit `I`-Präfix | `IFighterInput` |
| Lokale Variablen, Parameter | `camelCase` | `hitstunFrames` |
| Private Felder | `_camelCase` | `_currentState` |
| Konstanten | `PascalCase` | `MaxRoundTimeSec` |
| Dateien | wie die enthaltene Klasse | `FighterState.cs` |
| Booleans | beginnen mit `is`, `has`, `should`, `can` | `isGrounded`, `hasHit` |

- **Einheiten im Namen**: `durationFrames`, `speedUnitsPerFrame`, `timerSec`. Zeiten im Kampfsystem sind **Frames** (ganze Zahlen), nicht Sekunden.
- `[SerializeField] private` statt `public` für im Inspektor sichtbare Felder.

**Struktur**
- Ein Modul hat **eine Aufgabe**. Klassen und Dateien bleiben klein.
- **Simulation** (`Scripts/Simulation`) ist reines C# ohne `UnityEngine`. **Darstellung** (`Scripts/Presentation`) liest nur den Zustand. Keine Spiellogik in `MonoBehaviour`s.
- Abhängigkeiten laufen in eine Richtung (`Presentation`/`UI` → `Simulation`), keine Zirkelreferenzen. `Simulation` nutzt eine eigene Assembly Definition.
- **Keine Magic Numbers.** Werte zum Abstimmen (Schaden, Frames, Rückstoß, Zeiten, Kamera) stehen in ScriptableObjects oder in `Scripts/Presentation/Config`.
- Fehler werden nie still verschluckt. `Debug.Log` nur für gewollte Meldungen, keine Dauer-Ausgaben im Spiel.
- Keine Updates über `Update()`, die die Simulation vorantreiben: Die Simulation wird von einem zentralen Ticker mit festem Zeitschritt aufgerufen.

**Kommentare**
- Jede **öffentliche** Klasse, Methode und jedes öffentliche Feld bekommt einen **XML-Doc-Kommentar** (`/// <summary>`), bei Parametern mit Einheit.
- Kommentare erklären das **Warum**, nicht das Offensichtliche.
- Kein auskommentierter Code. Offene Punkte als `// TODO(#12): …` mit Issue-Nummer.

Beispiel:

```csharp
/// <summary>
/// Advances a fighter by one simulation tick.
/// </summary>
/// <param name="state">Current fighter state.</param>
/// <param name="input">Input for this tick.</param>
/// <returns>The fighter state after this tick.</returns>
public static FighterState Step(in FighterState state, in FighterInput input)
{
    // ...
}
```

**Tests (empfohlen)**: Die Simulation (Hitbox-Überschneidung, Frame-Daten, Zustandsübergänge) bekommt Unit-Tests mit dem Unity Test Framework (Edit Mode), soweit die Zeit reicht.

### 10.4 Lizenz und Medien

- **MIT** für den Code (Urheber: Kemal-Emirkan Akkaş, Emrecan Karatas).
- Medien (Modelle, Texturen, Musik, Sounds, Schriften) haben eigene Lizenzen und stehen mit Quelle und Lizenz in `CREDITS.md`. Jeder neue Eintrag gehört in **denselben Commit** wie die Mediendatei.
- Es kommen nur **selbst erstellte oder frei lizenzierte** Medien ins Repo. Keine Inhalte aus den Vorbild-Spielen. Kostenpflichtige Asset-Store-Pakete dürfen nicht ins öffentliche Repo, solange ihre Lizenz die Weitergabe nicht erlaubt.

### 10.5 Unity und Git

- **Asset Serialization: Force Text** und **Meta Files: Visible Meta Files**. `.meta`-Dateien gehören ins Repo.
- **Git LFS** für Binärdateien (`.fbx`, `.png`, `.psd`, `.wav`, `.mp3`, `.ogg` usw.), geregelt über `.gitattributes`.
- **Eine Person pro Szene und pro Prefab gleichzeitig.** Szenen und Prefabs lassen sich schlecht mergen. Deshalb teilen wir früh in kleine Prefabs und additive Szenen auf und sprechen im Discord ab, wer woran arbeitet.
- **Unity-Version ist fest** (siehe README und `ProjectVersion.txt`). Ein Wechsel nur gemeinsam und per eigenem PR.
- Pakete (Input System, URP, …) werden über den Package Manager hinzugefügt. Änderungen an `Packages/manifest.json` kommen in einem eigenen `build(deps)`-Commit.

### 10.6 Dokumentation

- **README** ist zweisprachig (Deutsch zuerst, am Ende ein englischer Block). Wer die README ändert, aktualisiert die englische Zusammenfassung mit.
- Größere Entscheidungen und Probleme samt Lösung werden kurz in den Issues und PRs begründet. Das ist später die Grundlage für „Problemlösung" in der Doku.
- `CREDITS.md` ist zugleich die Liste der verwendeten Assets und Bibliotheken für die Doku.
- Jede Person hält in den Issues und PRs fest, was sie gemacht hat. Das erleichtert den individuellen Teil der Doku.

