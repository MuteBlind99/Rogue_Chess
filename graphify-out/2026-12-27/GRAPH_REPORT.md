# Graph Report - Rogue Chess  (2026-12-27)

## Corpus Check
- 44 files · ~7,482 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 593 file(s) not represented in the graph (top: .meta 538, .asset 39, .asmdef 8)
- WARNING: 593 of 1073 files seen (55%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 857 nodes · 1833 edges · 92 communities (49 shown, 43 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 301 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Graph Freshness
- Built from commit: `b985d14a`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Core Script Modules
- com.unity.searcher
- com.unity.2d.tilemap@1.0.0
- Lock: dt.app-ui
- Lock: settings-manager
- com.unity.modules.jsonserialize@1.0.0
- com.unity.collab-proxy
- Lock: modules.cloth
- Package Manifest A
- Package Manifest B
- com.unity.modules.accessibility
- dependencies
- com.unity.nuget.newtonsoft-json@3.2.1
- com.unity.modules.imageconversion@1.0.0
- com.unity.render-pipelines.core
- com.unity.2d.common@15.0.0
- packages-lock.json
- dependencies
- Lock: ext.nunit
- PieceDefinition
- com.unity.modules.imgui@1.0.0
- com.unity.modules.physics2d@1.0.0
- com.unity.profiling.core
- PieceDefinition
- Lock: modules.subsystems
- com.unity.modules.particlesystem@1.0.0
- com.unity.modules.imgui@1.0.0
- com.unity.mathematics@1.2.6
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.2d.sprite@1.0.0
- dependencies
- com.unity.nuget.mono-cecil@1.11.5
- com.unity.ide.rider
- com.unity.modules.animation@1.0.0
- com.unity.inputsystem
- com.unity.modules.assetbundle
- com.unity.ugui
- com.unity.modules.audio@1.0.0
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
- com.unity.modules.director@1.0.0
- com.unity.modules.ui@1.0.0
- com.unity.modules.unitywebrequestassetbundle
- com.unity.modules.unitywebrequestaudio
- com.unity.visualscripting
- com.unity.modules.tetgen
- com.unity.modules.umbra
- com.unity.modules.unityanalytics
- dependencies

## God Nodes (most connected - your core abstractions)
1. `Board` - 68 edges
2. `Piece` - 63 edges
3. `Chess.Core` - 27 edges
4. `Coord` - 21 edges
5. `Move` - 19 edges
6. `BoardView` - 19 edges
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

## Communities (92 total, 43 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.10
Nodes (17): Board, Size, MoveRecord, Piece, Definition, HasMoved, HasShield, Side (+9 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.07
Nodes (15): MinimaxAI, Coord, GameState, Board, IsOver, SideToMove, Winner, Move (+7 more)

### Community 2 - "Core Script Modules"
Cohesion: 0.05
Nodes (23): Evaluator, KingValue, GreedyAI, Ability, Description, Name, ArmoredAbility, Description (+15 more)

### Community 3 - "com.unity.searcher"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 4 - "com.unity.2d.tilemap@1.0.0"
Cohesion: 0.12
Nodes (17): dependencies, depth, dependencies, depth, source, url, version, source (+9 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, url, version, dependencies, depth, source (+11 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 8 - "com.unity.collab-proxy"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 9 - "Lock: modules.cloth"
Cohesion: 0.07
Nodes (27): dependencies, depth, source, version, dependencies, depth, source, version (+19 more)

### Community 10 - "Package Manifest A"
Cohesion: 0.13
Nodes (14): com.unity.collab-proxy@2.13.6, com.unity.modules.androidjni@1.0.0, com.unity.modules.imageconversion@1.0.0, com.unity.modules.terrainphysics@1.0.0, com.unity.modules.tilemap@1.0.0, com.unity.modules.unitywebrequestaudio@1.0.0, com.unity.modules.androidjni, com.unity.modules.director (+6 more)

### Community 11 - "Package Manifest B"
Cohesion: 0.13
Nodes (15): dependencies, com.unity.2d.aseprite@6.0.0, com.unity.2d.psdimporter@15.0.1, com.unity.modules.ai@1.0.0, com.unity.modules.director@1.0.0, com.unity.modules.screencapture@1.0.0, com.unity.modules.tetgen@1.0.0, com.unity.modules.wind@1.0.0 (+7 more)

### Community 12 - "com.unity.modules.accessibility"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.accessibility

### Community 13 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.animation

### Community 14 - "com.unity.nuget.newtonsoft-json@3.2.1"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.nuget.newtonsoft-json@3.2.1, com.unity.nuget.newtonsoft-json

### Community 15 - "com.unity.modules.imageconversion@1.0.0"
Cohesion: 0.11
Nodes (19): dependencies, dependencies, depth, source, url, version, dependencies, depth (+11 more)

### Community 16 - "com.unity.render-pipelines.core"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 17 - "com.unity.2d.common@15.0.0"
Cohesion: 0.17
Nodes (12): depth, source, url, version, dependencies, depth, source, url (+4 more)

### Community 18 - "packages-lock.json"
Cohesion: 0.13
Nodes (17): dependencies, depth, source, version, depth, dependencies, depth, source (+9 more)

### Community 19 - "dependencies"
Cohesion: 0.13
Nodes (15): dependencies, depth, source, url, version, dependencies, depth, source (+7 more)

### Community 20 - "Lock: ext.nunit"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, version, dependencies, com.unity.ext.nunit, com.unity.ext.nunit

### Community 21 - "PieceDefinition"
Cohesion: 0.07
Nodes (9): MoveGenerator, StandardPieces, PieceDefinitionAsset, BoardView, GameController, Army, Placements, BattleSetup (+1 more)

### Community 22 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, version, dependencies, com.unity.modules.hierarchycore, com.unity.modules.hierarchycore

### Community 23 - "com.unity.modules.physics2d@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 24 - "com.unity.profiling.core"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.profiling.core, com.unity.profiling.core

### Community 25 - "PieceDefinition"
Cohesion: 0.10
Nodes (15): PieceDefinition, Abilities, Jumps, Name, Slides, Type, Value, PieceType (+7 more)

### Community 26 - "Lock: modules.subsystems"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 27 - "com.unity.modules.particlesystem@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 28 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 29 - "com.unity.mathematics@1.2.6"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 30 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 31 - "com.unity.2d.sprite@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 32 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.aseprite

### Community 33 - "com.unity.nuget.mono-cecil@1.11.5"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, url, version, dependencies, depth, source (+5 more)

### Community 34 - "com.unity.ide.rider"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ide.rider

### Community 35 - "com.unity.modules.animation@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.animation@1.0.0, com.unity.modules.animation

### Community 36 - "com.unity.inputsystem"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 37 - "com.unity.modules.assetbundle"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.assetbundle, com.unity.modules.assetbundle

### Community 38 - "com.unity.ugui"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.ugui, com.unity.ugui

### Community 39 - "com.unity.modules.audio@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.audio@1.0.0, com.unity.modules.audio

### Community 83 - "com.unity.modules.director@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.director@1.0.0, com.unity.modules.director

### Community 84 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.ui@1.0.0, com.unity.modules.ui

### Community 85 - "com.unity.modules.unitywebrequestassetbundle"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestassetbundle, com.unity.modules.unitywebrequestassetbundle

### Community 86 - "com.unity.modules.unitywebrequestaudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequestaudio

### Community 87 - "com.unity.visualscripting"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.visualscripting

### Community 88 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 89 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

### Community 90 - "com.unity.modules.unityanalytics"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unityanalytics

### Community 91 - "dependencies"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequestwww

## Knowledge Gaps
- **35 isolated node(s):** `Placements`, `Size`, `Definition`, `HasMoved`, `HasShield` (+30 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 324 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **43 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.searcher`, `com.unity.2d.tilemap@1.0.0`, `Lock: dt.app-ui`, `Lock: settings-manager`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.collab-proxy`, `Lock: modules.cloth`, `com.unity.modules.accessibility`, `dependencies`, `com.unity.nuget.newtonsoft-json@3.2.1`, `com.unity.modules.imageconversion@1.0.0`, `com.unity.render-pipelines.core`, `com.unity.2d.common@15.0.0`, `packages-lock.json`, `Lock: ext.nunit`, `com.unity.modules.imgui@1.0.0`, `com.unity.modules.physics2d@1.0.0`, `com.unity.profiling.core`, `Lock: modules.subsystems`, `com.unity.modules.particlesystem@1.0.0`, `com.unity.modules.imgui@1.0.0`, `com.unity.mathematics@1.2.6`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.2d.sprite@1.0.0`, `dependencies`, `com.unity.nuget.mono-cecil@1.11.5`, `com.unity.ide.rider`, `com.unity.modules.animation@1.0.0`, `com.unity.inputsystem`, `com.unity.modules.assetbundle`, `com.unity.ugui`, `com.unity.modules.audio@1.0.0`, `com.unity.modules.director@1.0.0`, `com.unity.modules.ui@1.0.0`, `com.unity.modules.unitywebrequestassetbundle`, `com.unity.modules.unitywebrequestaudio`, `com.unity.visualscripting`, `com.unity.modules.tetgen`, `com.unity.modules.umbra`, `com.unity.modules.unityanalytics`, `dependencies`?**
  _High betweenness centrality (0.221) - this node is a cross-community bridge._
- **Are the 44 inferred relationships involving `Board` (e.g. with `AbilityTests.CreateArmoredPosition()` and `AbilityTests.GhostRook_PassesThroughAlly()`) actually correct?**
  _`Board` has 44 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Placements`, `Size`, `Definition` to the rest of the system?**
  _35 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.09876773711725167 - nodes in this community are weakly interconnected._
- **Why does `Piece` connect `Board & Greedy AI` to `Core Script Modules`, `PieceDefinition`, `PieceDefinition`?**
  _High betweenness centrality (0.021) - this node is a cross-community bridge._
- **Are the 43 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 43 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.07400555041628122 - nodes in this community are weakly interconnected._