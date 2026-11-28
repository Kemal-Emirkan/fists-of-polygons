# Mitwirken bei Fists of Polygons

Diese Regeln gelten für beide im Team (Kemal-Emirkan Akkaş, Emrecan Karatas). Die Langfassung steht in [`docs/BRIEFING.md`](docs/BRIEFING.md), Abschnitt 10.

## 1. Einstieg

1. **Unity 6000.3.29f1** (6.3 LTS) über Unity Hub installieren. Die Version ist fest.
2. Git LFS einrichten:

   ```
   git lfs install
   ```

3. Repository klonen.
4. Das Projekt in Unity Hub mit **exakt** dieser Version öffnen.

## 2. Branches

| Branch | Zweck |
|---|---|
| `main` | Stabiler, getesteter Stand. Immer lauffähig. |
| `dev` | Integrationsbranch. Hier kommen fertige Features zusammen. |
| `feature/<kurzname>` | Neue Funktion |
| `fix/<kurzname>` | Fehlerbehebung |
| `docs/<kurzname>` | Dokumentation |
| `refactor/<kurzname>` | Umbau ohne Verhaltensänderung |

- Namen klein geschrieben, mit Bindestrichen, optional mit Issue-Nummer, zum Beispiel `feature/12-hitbox-check`.
- Feature-Branches starten immer von `dev` und sind kurzlebig. Nach dem Merge werden sie gelöscht.
- **Kein direktes Pushen auf `main` und `dev`.** Die Schutzregeln (Ruleset) richten wir später ein, bis dahin gilt die Regel als Absprache.

## 3. Ablauf pro Aufgabe

1. Issue nehmen und sich selbst zuweisen, Status auf *In Progress* setzen.
2. Branch von `dev` anlegen:

   ```
   git switch dev
   git pull
   git switch -c feature/12-hitbox-check
   ```

3. Arbeiten, in kleinen, atomaren Commits.
4. Pull Request **nach `dev`** öffnen (im PR „base: dev" prüfen), Status auf *Ready for review* setzen. Gemerged wird per **Squash and merge**.
5. Die andere Person reviewt und gibt frei. **Eine Freigabe** ist nötig.
6. Nach dem Merge: Status auf *Done*.
7. Läuft ein Stand auf `dev`, geht ein Pull Request **von `dev` nach `main`**, gemerged per **Merge-Commit** (nicht Squash). In die Beschreibung kommen alle erledigten Issues mit `Closes #n`, zum Beispiel `Closes #12, closes #13`.

## 4. Meilensteine und Issues

- Arbeit wird als GitHub Issues geplant: ein Issue pro Aufgabe, einem Meilenstein zugeordnet, mit Bereichs-Label (`area:*`), von einer Person bearbeitet.
- Die Meilensteine **M1 bis M7 werden der Reihe nach abgearbeitet**. Innerhalb eines Meilensteins ist die Reihenfolge der Issues frei.
- Pro Meilenstein wird auf `main` ein Tag gesetzt.
- Erkenntnisse während der Entwicklung werden als neue Issues erfasst und einem Meilenstein oder dem Meilenstein „Backlog" zugeordnet. Ändert sich eine Designentscheidung, wird das Briefing per `docs`-PR angepasst.
- Sprachen: Code, Kommentare und Commit-Messages auf Englisch, PR-Titel ebenfalls (Commit-Schema). Issues, PR-Beschreibungen, Briefing und Doku auf Deutsch, die README zweisprachig.

## 5. Commits

Wir nutzen **Conventional Commits** auf Englisch:

```
<typ>(<bereich>): <kurze beschreibung>

<optionaler text: was und warum, nicht wie>

<optionaler footer: Issue-Verweise, Breaking Changes>
```

**Typen:** `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.

**Bereiche:** `combat`, `movement`, `input`, `camera`, `ui`, `shader`, `stage`, `character`, `audio`, `config`, `docs`, `deps`. Neue Bereiche sind erlaubt, wenn sie sinnvoll sind. Ohne passenden Bereich darf er weggelassen werden.

**Betreffzeile:**

- Englisch, **Imperativ Präsens** („add", nicht „added").
- Klein geschrieben, kein Punkt am Ende.
- Möglichst höchstens 50 Zeichen, **hart maximal 72**.
- Beschreibt, *was* sich ändert, nicht wie.

**Text und Footer:**

- Leerzeile zwischen Betreffzeile und Text, Zeilen auf ca. 72 Zeichen umbrechen.
- Der Text erklärt, *warum* etwas geändert wurde.
- Issues verknüpfen mit `Closes #12` oder `Refs #12`.
- Breaking Changes: `!` hinter dem Bereich und ein Footer `BREAKING CHANGE: …`.

**Atomare Commits:** Ein Commit ist eine logische Änderung, ohne Mischung aus Funktion, Umbau und Formatierung. Nach jedem Commit öffnet sich das Projekt in Unity ohne Fehler und das Spiel startet.

**Pakete:** Änderungen an `Packages/manifest.json` kommen in einem **eigenen `build(deps)`-Commit**.

**Richtige Beispiele**

```
feat(combat): add hitbox and hurtbox overlap check
fix(input): drop buffered input after hitstun starts
```

**Falsche Beispiele**

```
update stuff
feat: Added the new punch thing and also changed some UI and fixed lint
```

Nicht ins Repository gehören: `Library/`, `Temp/`, `Logs/`, `UserSettings/`, Build-Ausgaben, große oder geschützte Mediendateien, Passwörter und Schlüssel.

## 6. Pull Requests

- Der **Titel** folgt dem Commit-Schema, zum Beispiel `feat(combat): add hitbox overlap check`.
- Die Beschreibung nennt, was geändert wurde, warum, wie getestet wurde und das verknüpfte Issue (`Refs #12` oder `Closes #12`).
- Größere Entscheidungen und Probleme samt Lösung werden im Issue oder PR kurz begründet.
- Die andere Person schaut vor dem Merge drüber. Beide sind für das gesamte Projekt verantwortlich, bei Bedarf wird gemeinsam nachgebessert.

## 7. Unity und Git

- Asset Serialization: **Force Text**. Meta Files: **Visible Meta Files**.
- **`.meta`-Dateien immer mitcommitten.**
- **Git LFS** für Binärdateien, geregelt über [`.gitattributes`](.gitattributes).
- **Eine Person pro Szene und pro Prefab gleichzeitig.** Szenen und Prefabs lassen sich schlecht mergen. Deshalb früh in kleine Prefabs und additive Szenen aufteilen und im Discord absprechen, wer woran arbeitet.
- Die **Unity-Version nicht eigenmächtig ändern.** Ein Wechsel nur gemeinsam und per eigenem PR.
- **Keine Fremd-Assets ohne Eintrag in [`CREDITS.md`](CREDITS.md).** Der Eintrag gehört in denselben Commit wie die Mediendatei. Es kommen nur selbst erstellte oder frei lizenzierte Medien ins Repository, nichts aus den Vorbild-Spielen.

## 8. Code

Kurzfassung der Konventionen aus dem Briefing (Abschnitt 10.3). Formatierung regelt die [`.editorconfig`](.editorconfig).

- Code, Kommentare und Commit-Messages auf **Englisch**, PR-Titel ebenfalls. Issues, PR-Beschreibungen, Briefing und Doku auf Deutsch, die README zweisprachig.
- Namen: `PascalCase` für Klassen, Structs, Enums, Methoden, Properties und Konstanten. `I`-Präfix für Interfaces. `camelCase` für Parameter und lokale Variablen. `_camelCase` für private Felder. Booleans beginnen mit `is`, `has`, `should` oder `can`.
- Einheiten im Namen (`durationFrames`, `timerSec`). Zeiten im Kampfsystem sind Frames (ganze Zahlen).
- `[SerializeField] private` statt `public` für Inspektor-Felder.
- Keine Magic Numbers: Tuning-Werte stehen in ScriptableObjects.
- Öffentliche Klassen, Methoden und Felder bekommen XML-Doc-Kommentare. Kein auskommentierter Code, offene Punkte als `// TODO(#12): …`.
- **`Simulation` bleibt reines C# ohne `UnityEngine`.** Die Darstellung liest nur den Zustand, und die Simulation wird von einem zentralen Ticker mit festem Zeitschritt aufgerufen, nicht über `Update()`.

## 9. Definition of Done

- [ ] Kompiliert ohne Fehler und ohne neue Warnungen.
- [ ] Getestet (Simulation: EditMode-Tests).
- [ ] `.meta`-Dateien sind enthalten.
- [ ] `CREDITS.md` ist aktuell.
- [ ] Pull Request ist von der anderen Person reviewt.
