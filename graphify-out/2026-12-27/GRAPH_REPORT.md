# Graph Report - Rogue Chess  (2026-12-27)

## Corpus Check
- 41 files · ~7,086 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 590 file(s) not represented in the graph (top: .meta 535, .asset 39, .asmdef 8)
- WARNING: 590 of 1067 files seen (55%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 838 nodes · 1774 edges · 80 communities (36 shown, 44 thin omitted)
- Extraction: 83% EXTRACTED · 17% INFERRED · 0% AMBIGUOUS · INFERRED: 294 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Graph Freshness
- Built from commit: `52515be3`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Core Script Modules
- Lock: searcher
- com.unity.2d.tilemap@1.0.0
- Lock: dt.app-ui
- Lock: settings-manager
- com.unity.modules.jsonserialize@1.0.0
- com.unity.collab-proxy
- Lock: modules.cloth
- Package Manifest A
- Package Manifest B
- Lock: modules.ai
- dependencies
- com.unity.nuget.newtonsoft-json@3.2.1
- com.unity.burst@1.8.4
- Coord
- com.unity.2d.common@15.0.0
- com.unity.nuget.mono-cecil@1.11.5
- com.unity.modules.terrain
- Lock: ext.nunit
- PieceDefinition
- com.unity.modules.imgui@1.0.0
- com.unity.modules.imageconversion@1.0.0
- com.unity.collections@2.4.3
- PieceDefinition
- Lock: modules.subsystems
- packages-lock.json
- com.unity.modules.imgui@1.0.0
- com.unity.mathematics@1.2.6
- packages-lock.json
- com.unity.2d.psdimporter
- com.unity.2d.sprite@1.0.0
- dependencies
- com.unity.burst@1.8.4
- com.unity.inputsystem
- com.unity.ugui
- Manifest: 2d.animation
- Manifest: 2d.sprite
- Manifest: 2d.spriteshape
- Manifest: 2d.tilemap
- Manifest: 2d.tilemap.extras
- Manifest: 2d.tooling
- Manifest: ai.assistant
- Manifest: ai.inference
- Manifest: ide.rider
- Manifest: ide.visualstudio
- Manifest: inputsystem
- Manifest: learn.iet-framework
- Manifest: modules.accessibility
- Manifest: modules.adaptiveperformance
- Manifest: modules.animation
- Manifest: modules.assetbundle
- Manifest: modules.audio
- Manifest: modules.cloth
- Manifest: modules.imgui
- Manifest: modules.jsonserialize
- Manifest: modules.particlesystem
- Manifest: modules.physics
- Manifest: modules.physics2d
- Manifest: modules.physicscore2d
- Manifest: modules.terrain
- Manifest: modules.timelinefoundation
- Manifest: modules.ui
- Manifest: modules.uielements
- Manifest: modules.umbra
- Manifest: modules.unityanalytics
- Manifest: modules.unitywebrequest
- Manifest: modules.unitywebrequestassetbundle
- Manifest: modules.unitywebrequesttexture
- Manifest: modules.unitywebrequestwww
- Manifest: modules.vectorgraphics
- Manifest: modules.vehicles
- Manifest: modules.video
- Manifest: modules.xr
- Manifest: render-pipelines.universal
- Manifest: test-framework
- Manifest: ugui
- Manifest: visualscripting
- Project Docs

## God Nodes (most connected - your core abstractions)
1. `Board` - 68 edges
2. `Piece` - 62 edges
3. `Chess.Core` - 27 edges
4. `Coord` - 21 edges
5. `BoardView` - 19 edges
6. `Move` - 19 edges
7. `GameController` - 17 edges
8. `PieceDefinition` - 17 edges
9. `AbilityTests` - 16 edges
10. `GameState` - 16 edges

## Surprising Connections (you probably didn't know these)
- `Rogue_Chess` --conceptually_related_to--> `Unity Editor 6000.6.6f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `AbilityTests` --calls--> `ArmoredAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/AbiliyTests.cs → Assets/_Project/Scripts/Core/Abilities/ArmoredAbility.cs
- `AbilityTests` --calls--> `GhostAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/AbiliyTests.cs → Assets/_Project/Scripts/Core/Abilities/GhostAbility.cs
- `AbilityTests` --calls--> `PieceDefinition`  [INFERRED]
  Assets/_Project/Tests/Tests/AbiliyTests.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs
- `FairyPiecesTests` --calls--> `PieceDefinition`  [INFERRED]
  Assets/_Project/Tests/Tests/FairyPiecesTests.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs

## Import Cycles
- None detected.

## Communities (80 total, 44 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.10
Nodes (17): Board, Size, MoveRecord, Piece, Definition, HasMoved, HasShield, Side (+9 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.10
Nodes (13): MinimaxAI, GameState, Board, IsOver, SideToMove, Winner, Move, Side (+5 more)

### Community 2 - "Core Script Modules"
Cohesion: 0.06
Nodes (16): Evaluator, KingValue, GreedyAI, ArmoredAbility, Description, Name, AbilityAsset, ArmoredAbilityAsset (+8 more)

### Community 3 - "Lock: searcher"
Cohesion: 0.05
Nodes (43): dependencies, depth, source, version, dependencies, depth, source, url (+35 more)

### Community 4 - "com.unity.2d.tilemap@1.0.0"
Cohesion: 0.06
Nodes (36): dependencies, depth, source, url, version, dependencies, depth, dependencies (+28 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.15
Nodes (13): dependencies, dependencies, depth, source, version, dependencies, depth, source (+5 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 8 - "com.unity.collab-proxy"
Cohesion: 0.16
Nodes (11): dependencies, depth, source, url, version, dependencies, depth, source (+3 more)

### Community 9 - "Lock: modules.cloth"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 10 - "Package Manifest A"
Cohesion: 0.13
Nodes (14): com.unity.collab-proxy@2.13.6, com.unity.modules.androidjni@1.0.0, com.unity.modules.imageconversion@1.0.0, com.unity.modules.terrainphysics@1.0.0, com.unity.modules.tilemap@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.androidjni, com.unity.modules.director (+6 more)

### Community 11 - "Package Manifest B"
Cohesion: 0.13
Nodes (15): dependencies, com.unity.2d.aseprite@6.0.0, com.unity.2d.psdimporter@15.0.1, com.unity.modules.ai@1.0.0, com.unity.modules.director@1.0.0, com.unity.modules.screencapture@1.0.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.wind@1.0.0 (+7 more)

### Community 12 - "Lock: modules.ai"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, version (+11 more)

### Community 13 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.animation

### Community 14 - "com.unity.nuget.newtonsoft-json@3.2.1"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.nuget.newtonsoft-json@3.2.1, com.unity.nuget.newtonsoft-json

### Community 15 - "com.unity.burst@1.8.4"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, depth, source, url (+4 more)

### Community 17 - "com.unity.2d.common@15.0.0"
Cohesion: 0.17
Nodes (12): depth, source, url, version, dependencies, depth, source, url (+4 more)

### Community 18 - "com.unity.nuget.mono-cecil@1.11.5"
Cohesion: 0.08
Nodes (25): dependencies, dependencies, depth, source, url, version, dependencies, depth (+17 more)

### Community 19 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 20 - "Lock: ext.nunit"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, url (+5 more)

### Community 21 - "PieceDefinition"
Cohesion: 0.09
Nodes (4): MoveGenerator, PieceDefinitionAsset, BoardView, GameController

### Community 22 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 23 - "com.unity.modules.imageconversion@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 24 - "com.unity.collections@2.4.3"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.collections@2.4.3, com.unity.collections

### Community 25 - "PieceDefinition"
Cohesion: 0.07
Nodes (22): Ability, Description, Name, GhostAbility, Description, Name, PieceDefinition, Abilities (+14 more)

### Community 26 - "Lock: modules.subsystems"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 27 - "packages-lock.json"
Cohesion: 0.08
Nodes (29): dependencies, depth, source, version, dependencies, depth, source, version (+21 more)

### Community 28 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 29 - "com.unity.mathematics@1.2.6"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 30 - "packages-lock.json"
Cohesion: 0.08
Nodes (29): dependencies, depth, source, version, dependencies, depth, source, version (+21 more)

### Community 31 - "com.unity.2d.psdimporter"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.psdimporter

### Community 32 - "com.unity.2d.sprite@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.2d.sprite@1.0.0, com.unity.2d.sprite

### Community 33 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ai.assistant

### Community 34 - "com.unity.burst@1.8.4"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.burst@1.8.4, com.unity.burst

### Community 36 - "com.unity.inputsystem"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 38 - "com.unity.ugui"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

## Knowledge Gaps
- **34 isolated node(s):** `Size`, `Definition`, `HasMoved`, `HasShield`, `Side` (+29 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 322 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **44 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `Lock: modules.ai` to `Lock: searcher`, `com.unity.2d.tilemap@1.0.0`, `Lock: dt.app-ui`, `Lock: settings-manager`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.collab-proxy`, `Lock: modules.cloth`, `dependencies`, `com.unity.nuget.newtonsoft-json@3.2.1`, `com.unity.burst@1.8.4`, `com.unity.2d.common@15.0.0`, `com.unity.nuget.mono-cecil@1.11.5`, `com.unity.modules.terrain`, `Lock: ext.nunit`, `com.unity.modules.imgui@1.0.0`, `com.unity.modules.imageconversion@1.0.0`, `com.unity.collections@2.4.3`, `Lock: modules.subsystems`, `packages-lock.json`, `com.unity.modules.imgui@1.0.0`, `com.unity.mathematics@1.2.6`, `packages-lock.json`, `com.unity.2d.psdimporter`, `com.unity.2d.sprite@1.0.0`, `dependencies`, `com.unity.burst@1.8.4`, `com.unity.inputsystem`, `com.unity.ugui`?**
  _High betweenness centrality (0.231) - this node is a cross-community bridge._
- **Are the 44 inferred relationships involving `Board` (e.g. with `AbilityTests.CreateArmoredPosition()` and `AbilityTests.GhostRook_PassesThroughAlly()`) actually correct?**
  _`Board` has 44 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Size`, `Definition`, `HasMoved` to the rest of the system?**
  _34 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.10472067614924757 - nodes in this community are weakly interconnected._
- **Why does `Piece` connect `Board & Greedy AI` to `Minimax AI & Coordinates`, `Core Script Modules`, `PieceDefinition`, `PieceDefinition`?**
  _High betweenness centrality (0.020) - this node is a cross-community bridge._
- **Are the 42 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 42 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.09815078236130868 - nodes in this community are weakly interconnected._