# Szenen- und Prefab-Aufteilung

Diese Aufteilung konkretisiert die Regeln aus Abschnitt 10.5
der BRIEFING.md und soll Merge-Konflikte bei paralleler
Entwicklung vermeiden.

## Szenen

| Szene | Aufgabe | Meilenstein |
|---|---|---|
| BaseStage.unity | Arena, Spawnpunkte, Kämpfer, Kamera und Beleuchtung | M1 |
| FightHUD.unity | Lebensanzeigen, Timer und Rundenanzeige | M4 |
| MainMenu.unity | Hauptmenü und Spielstart | M4 |

Die BaseStage ist die Hauptszene eines Kampfes.
Die FightHUD-Szene wird später additiv zur BaseStage geladen.
Das Hauptmenü bleibt eine eigenständige Szene.

Weitere Szenen werden erst bei tatsächlichem Bedarf erstellt.

## Prefabs

| Pfad unter Prefabs/ | Aufgabe |
|---|---|
| PlaceholderFighter.prefab | Gemeinsamer Platzhalter für beide Kämpfer |
| Fighters/ | Spätere Charaktermodelle und Darstellung |
| Stages/ | Wiederverwendbare Arena-Bestandteile |
| UI/ | Wiederverwendbare UI-Elemente |
| Effects/ | Visuelle Effekte |

Wiederverwendbare Objekte werden möglichst als kleine,
eigenständige Prefabs umgesetzt.

Änderungen an Charaktermodellen sollen möglichst direkt
im jeweiligen Prefab stattfinden, nicht in der BaseStage.

## Architektur

- Simulation: Spiellogik ohne UnityEngine.
- Presentation: Darstellung, Kamera und visuelle Effekte.
- Input: Verarbeitung der Spielereingaben.
- Szenen und Prefabs dienen der Darstellung und Konfiguration.
- Die Simulation ist unabhängig von der Szenenstruktur.

## Paralleles Arbeiten

1. Vor Arbeitsbeginn das Issue übernehmen und im Discord
   mitteilen, welche Szene oder welches Prefab bearbeitet wird.
2. Pro Szene oder Prefab arbeitet gleichzeitig nur eine Person.
3. Unabhängige Komponenten möglichst in separaten Dateien
   und Prefabs entwickeln.
4. Gemeinsame Szenenänderungen vorher absprechen.
5. Zusammengehörige Asset- und Meta-Dateien gemeinsam committen.
6. Merge-Konflikte in Unity-Dateien gemeinsam lösen.
7. Nach der Integration die betroffene Szene in Unity testen.

## Unity- und Git-Regeln

- Asset Serialization: Force Text.
- Meta Files: Visible Meta Files.
- Meta-Dateien werden mit den zugehörigen Assets committed.
- Binärdateien werden gemäß .gitattributes über Git LFS verwaltet.
- Die vereinbarte Unity-Version bleibt unverändert.
- Paketänderungen erfolgen in separaten Commits.
- Feature-Branches und Pull Requests folgen CONTRIBUTING.md.

## Umsetzung

Die bestehende BaseStage und das Platzhalter-Prefab bilden
die Grundlage für die weitere Entwicklung.

Zusätzliche Szenen, Prefabs und Ordner werden erst erstellt,
wenn sie für ein konkretes Issue benötigt werden.
