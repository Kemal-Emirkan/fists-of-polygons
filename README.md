[English version below](#english)

# Fists of Polygons

2.5D-Fighting-Game im Low-Poly-PS1-Stil mit CRT-Filter, gebaut mit Unity und C#.

## Kurzbeschreibung

Zwei Spieler kämpfen in einer 3D-Arena. Die Figuren sind Low-Poly-3D-Modelle, gekämpft wird aber auf einer 2D-Achse, mit dynamischer Kamera. Es gibt keine Computergegner. Mindestens geboten wird ein lokaler Multiplayer am selben Gerät. Darauf aufbauend ist ein P2P-Online-Modus das Ziel, soweit es die Zeit zulässt.

Leitprinzip ist „System vor Content": Steuerung, Kampfdynamik und Mechaniken werden zuerst an einer Base-Stage mit zwei Basis-Charakteren perfektioniert, die sich nur in ihrer Spezialattacke unterscheiden. Charakter- und Stage-Auswahl sind von Anfang an vorgesehen, damit sich später weitere Inhalte ergänzen lassen.

Als Inspiration dienen ältere Street-Fighter- und Tekken-Teile (vor allem Tekken 3), Dragon Ball FighterZ (nur die Kamera), Mortal Kombat (Rundenanzeige) und JoJo's Bizarre Adventure: All-Star Battle R. Die Spiele sind **nur Inspiration**: Es kommt nichts aus ihnen ins Repository, alle Inhalte sind selbst erstellt oder frei lizenziert.

## Status

In Entwicklung, aktuell nur das Grundgerüst.

## Geplante Features

Alle Punkte sind **geplant** und noch nicht umgesetzt.

- Lokaler Zwei-Spieler-Modus (Tastatur links, Tastatur rechts, Gamepad, beliebige Kombination)
- Bewegung, Hitboxen, leichte und schwere Angriffe (stehend, geduckt, Luft), Blocken, eine Spezialattacke pro Charakter
- Best of 3 mit Rundenpunkten, wählbarer Rundentimer, Lebensleiste, HUD, Menüs, Pause
- Charakter- und Stage-Auswahl, erweiterbar um weitere Charaktere und Stages
- Dynamische Kamera
- Low-Poly-PS1-Look mit Shadern und CRT-Filter (in den Settings abschaltbar)
- Optional, wenn die Zeit reicht: P2P-Online-Modus mit Rollback-Netcode

## Technik

- Unity **6000.3.29f1** (6.3 LTS), C#
- Universal Render Pipeline (URP)
- Unity Input System
- Deterministische Kampfsimulation in reinem C# mit festem 60-Hz-Zeitschritt, getrennt von der Darstellung

## Voraussetzungen

- Unity Hub
- Unity 6000.3.29f1 (6.3 LTS)
- Git und Git LFS

## Schnellstart

```
git lfs install
git clone https://github.com/Kemal-Emirkan/fists-of-polygons.git
```

Danach den Ordner in Unity Hub hinzufügen und mit Unity 6000.3.29f1 öffnen.

## Projektstruktur

```
fists-of-polygons/
├── docs/                      Briefing
├── Assets/
│   └── _Project/
│       ├── Scripts/
│       │   ├── Simulation/    Kampflogik, reines C# ohne UnityEngine
│       │   ├── Presentation/  Darstellung, liest nur den Zustand
│       │   └── Input/         Eingabe
│       ├── Tests/EditMode/    Tests für die Simulation
│       ├── Art/  Audio/  Prefabs/  Scenes/
│       └── Settings/  Shaders/  ScriptableObjects/
├── Packages/, ProjectSettings/
├── README.md, CONTRIBUTING.md, CREDITS.md, LICENSE
└── .editorconfig, .gitignore, .gitattributes
```

Die Ordner `Scenes/` und `Settings/` direkt unter `Assets/` stammen aus der URP-Vorlage von Unity.

## Meilensteine

| # | Meilenstein | Inhalt |
|---|---|---|
| M1 | Setup | Unity-Projekt mit URP und Input System, Input-Actions für zwei Spieler, Base-Stage (Blockout), zwei Platzhalter-Kämpfer, Kamera-Grundlage |
| M2 | Bewegung | Simulation mit festem Zeitschritt, Laufen, Springen, Ducken, Zustandsautomat, zwei Spieler |
| M3 | Kampf | Hitboxen/Hurtboxes, leichte und schwere Angriffe (stehend, geduckt, Luft), Block, Hitstun/Blockstun, Spezialattacken der beiden Basis-Charaktere, Lebensleiste, Debug-Anzeige |
| M4 | Spielfluss | Rundenlogik mit Rundenpunkten, wählbarer Timer, HUD, Menüs, Charakter- und Stage-Auswahl, Pause, Siegscreen, dynamische Kamera fertig |
| M5 | Look | PS1-Shader, CRT-Filter, Low-Poly-Charakter mit Animationen und Low-Poly-Stage, Effekte, Audio |
| M6 | P2P-Online (Stretch Goal) | Netzwerk-Prototyp mit Rollback, Verbindung zwischen zwei Geräten, Verbindungsaufbau |
| M7 | Abschluss | Polish, Playtests, README, Doku, Präsentation |

## Mitwirken

Siehe [`CONTRIBUTING.md`](CONTRIBUTING.md).

## Credits

Verwendete Assets und Bibliotheken stehen in [`CREDITS.md`](CREDITS.md). Es wird nur eigenes oder frei lizenziertes Material verwendet, nichts aus den Vorbildspielen.

## Team

Kemal-Emirkan Akkaş, Emrecan Karatas

## Lizenz

Der Code steht unter der [MIT-Lizenz](LICENSE). Medien haben eigene Lizenzen, siehe [`CREDITS.md`](CREDITS.md).

---

<a id="english"></a>

# Fists of Polygons (English)

2.5D fighting game in a low-poly PS1 style with a CRT filter, built with Unity and C#.

## Overview

Two players fight in a 3D arena. The fighters are low-poly 3D models, but combat takes place on a 2D axis with a dynamic camera. There are no computer-controlled opponents. The minimum goal is local multiplayer on one device. Building on that, a P2P online mode is the target as far as time allows.

The guiding principle is "system before content": controls, combat dynamics and mechanics are perfected first on one base stage with two base characters that differ only in their special attack. Character and stage selection are part of the system from the start, so more content can be added later.

Older Street Fighter and Tekken games (mainly Tekken 3), Dragon Ball FighterZ (camera only), Mortal Kombat (round indicator) and JoJo's Bizarre Adventure: All-Star Battle R serve as **inspiration only**. Nothing from these games goes into the repository, all content is original or freely licensed.

## Status

In development, currently only the project skeleton.

## Planned features

All items are **planned** and not yet implemented.

- Local two-player mode (left keyboard, right keyboard, gamepad, any combination)
- Movement, hitboxes, light and heavy attacks (standing, crouching, airborne), blocking, one special attack per character
- Best of 3 with round points, selectable round timer, health bars, HUD, menus, pause
- Character and stage selection, extensible with more characters and stages
- Dynamic camera
- Low-poly PS1 look with shaders and a CRT filter (can be turned off in the settings)
- Optional, if time allows: P2P online mode with rollback netcode

## Tech

- Unity **6000.3.29f1** (6.3 LTS), C#
- Universal Render Pipeline (URP)
- Unity Input System
- Deterministic combat simulation in plain C# with a fixed 60 Hz time step, separated from presentation

## Requirements

- Unity Hub
- Unity 6000.3.29f1 (6.3 LTS)
- Git and Git LFS

## Quick start

```
git lfs install
git clone https://github.com/Kemal-Emirkan/fists-of-polygons.git
```

Then add the folder in Unity Hub and open it with Unity 6000.3.29f1.

## Project structure

```
fists-of-polygons/
├── docs/                      Briefing
├── Assets/
│   └── _Project/
│       ├── Scripts/
│       │   ├── Simulation/    Combat logic, plain C# without UnityEngine
│       │   ├── Presentation/  Presentation, only reads the state
│       │   └── Input/         Input
│       ├── Tests/EditMode/    Tests for the simulation
│       ├── Art/  Audio/  Prefabs/  Scenes/
│       └── Settings/  Shaders/  ScriptableObjects/
├── Packages/, ProjectSettings/
├── README.md, CONTRIBUTING.md, CREDITS.md, LICENSE
└── .editorconfig, .gitignore, .gitattributes
```

The `Scenes/` and `Settings/` folders directly under `Assets/` come from the Unity URP template.

## Milestones

| # | Milestone | Content |
|---|---|---|
| M1 | Setup | Unity project with URP and Input System, input actions for two players, base stage (blockout), two placeholder fighters, camera basics |
| M2 | Movement | Fixed time step simulation, walking, jumping, crouching, state machine, two players |
| M3 | Combat | Hitboxes/hurtboxes, light and heavy attacks (standing, crouching, airborne), block, hitstun/blockstun, special attacks of the two base characters, health bar, debug view |
| M4 | Game flow | Round logic with round points, selectable timer, HUD, menus, character and stage selection, pause, victory screen, dynamic camera finished |
| M5 | Look | PS1 shaders, CRT filter, animated low-poly character and low-poly stage, effects, audio |
| M6 | P2P online (stretch goal) | Network prototype with rollback, connection between two devices, connection setup |
| M7 | Wrap-up | Polish, playtests, README, documentation, presentation |

## Contributing

See [`CONTRIBUTING.md`](CONTRIBUTING.md) (German).

## Credits

Used assets and libraries are listed in [`CREDITS.md`](CREDITS.md). Only original or freely licensed material is used, nothing from the inspiration games.

## Team

Kemal-Emirkan Akkaş, Emrecan Karatas

## License

The code is licensed under the [MIT License](LICENSE). Media have their own licenses, see [`CREDITS.md`](CREDITS.md).
