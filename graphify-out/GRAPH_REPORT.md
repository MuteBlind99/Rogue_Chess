# Graph Report - Rogue Chess  (2026-12-27)

## Corpus Check
- 46 files · ~8,200 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 595 file(s) not represented in the graph (top: .meta 540, .asset 39, .asmdef 8)
- WARNING: 595 of 1077 files seen (55%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 889 nodes · 1912 edges · 82 communities (39 shown, 43 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 303 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Graph Freshness
- Built from commit: `c060e68a`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Core Script Modules
- com.unity.render-pipelines.core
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
- RunState
- com.unity.2d.common@15.0.0
- packages-lock.json
- com.unity.modules.ai
- Lock: ext.nunit
- PieceDefinition
- com.unity.modules.terrain
- com.unity.modules.physics2d@1.0.0
- com.unity.2d.sprite@1.0.0
- com.unity.2d.tooling
- Lock: modules.subsystems
- packages-lock.json
- com.unity.modules.imgui@1.0.0
- com.unity.2d.spriteshape
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.2d.psdimporter
- dependencies
- com.unity.nuget.mono-cecil@1.11.5
- dependencies
- com.unity.mathematics@1.2.6
- com.unity.inputsystem
- com.unity.modules.ui@1.0.0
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
- dependencies

## God Nodes (most connected - your core abstractions)
1. `Board` - 64 edges
2. `Piece` - 58 edges
3. `Chess.Core` - 30 edges
4. `Coord` - 21 edges
5. `Move` - 19 edges
6. `BoardView` - 19 edges
7. `RunState` - 18 edges
8. `GameState` - 17 edges
9. `GameController` - 17 edges
10. `PieceDefinition` - 16 edges

## Surprising Connections (you probably didn't know these)
- `Rogue_Chess` --conceptually_related_to--> `Unity Editor 6000.6.6f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `AbilityTests` --calls--> `ArmoredAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/AbilityTests.cs → Assets/_Project/Scripts/Core/Abilities/ArmoredAbility.cs
- `RunStateTests` --calls--> `ArmoredAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/RunStateTests.cs → Assets/_Project/Scripts/Core/Abilities/ArmoredAbility.cs
- `FairyPiecesTests` --calls--> `PieceDefinition`  [INFERRED]
  Assets/_Project/Tests/Tests/FairyPiecesTests.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs
- `Piece` --references--> `PieceDefinition`  [EXTRACTED]
  Assets/_Project/Scripts/Core/Piece.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs

## Import Cycles
- None detected.

## Communities (82 total, 43 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.08
Nodes (24): Board, Size, GameState, Board, IsOver, SideToMove, Winner, MoveGenerator (+16 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.10
Nodes (9): MinimaxAI, Coord, Move, Side, Black, White, SideExtensions, CoordTests (+1 more)

### Community 2 - "Core Script Modules"
Cohesion: 0.06
Nodes (20): Evaluator, KingValue, GreedyAI, ArmoredAbility, Description, Name, GhostAbility, Description (+12 more)

### Community 3 - "com.unity.render-pipelines.core"
Cohesion: 0.05
Nodes (43): dependencies, depth, source, version, dependencies, depth, source, url (+35 more)

### Community 4 - "com.unity.2d.tilemap@1.0.0"
Cohesion: 0.12
Nodes (17): dependencies, depth, dependencies, depth, source, url, version, source (+9 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, url, version, dependencies, depth, source (+10 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 8 - "com.unity.collab-proxy"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.collab-proxy

### Community 9 - "Lock: modules.cloth"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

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
Cohesion: 0.09
Nodes (26): dependencies, dependencies, depth, source, url, version, dependencies, depth (+18 more)

### Community 16 - "RunState"
Cohesion: 0.09
Nodes (16): Army, Placements, BattleSetup, RunState, CombatIndex, PlayerArmy, RewardOptions, Status (+8 more)

### Community 17 - "com.unity.2d.common@15.0.0"
Cohesion: 0.33
Nodes (6): depth, source, url, version, com.unity.2d.common@15.0.0, com.unity.2d.common

### Community 18 - "packages-lock.json"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, url, version, depth, dependencies, depth (+9 more)

### Community 19 - "com.unity.modules.ai"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.ai

### Community 20 - "Lock: ext.nunit"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, url (+5 more)

### Community 21 - "PieceDefinition"
Cohesion: 0.05
Nodes (22): Ability, Description, Name, PieceDefinition, Abilities, Jumps, Name, Slides (+14 more)

### Community 22 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 23 - "com.unity.modules.physics2d@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 24 - "com.unity.2d.sprite@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.2d.sprite@1.0.0, com.unity.2d.sprite

### Community 25 - "com.unity.2d.tooling"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.tooling

### Community 26 - "Lock: modules.subsystems"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 27 - "packages-lock.json"
Cohesion: 0.08
Nodes (29): dependencies, depth, source, version, dependencies, depth, source, version (+21 more)

### Community 28 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 29 - "com.unity.2d.spriteshape"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.spriteshape

### Community 30 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.06
Nodes (39): dependencies, depth, source, version, dependencies, depth, source, version (+31 more)

### Community 31 - "com.unity.2d.psdimporter"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.psdimporter

### Community 32 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.aseprite

### Community 33 - "com.unity.nuget.mono-cecil@1.11.5"
Cohesion: 0.29
Nodes (7): dependencies, depth, source, url, version, com.unity.nuget.mono-cecil@1.11.5, com.unity.nuget.mono-cecil

### Community 34 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ai.assistant

### Community 35 - "com.unity.mathematics@1.2.6"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.mathematics@1.2.6, com.unity.mathematics

### Community 36 - "com.unity.inputsystem"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, url, version, dependencies, depth, source (+10 more)

### Community 38 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 88 - "dependencies"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, version (+6 more)

## Knowledge Gaps
- **44 isolated node(s):** `Name`, `Description`, `Placements`, `InCombat`, `ChoosingReward` (+39 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 333 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **43 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.render-pipelines.core`, `com.unity.2d.tilemap@1.0.0`, `Lock: dt.app-ui`, `Lock: settings-manager`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.collab-proxy`, `Lock: modules.cloth`, `com.unity.modules.accessibility`, `dependencies`, `com.unity.nuget.newtonsoft-json@3.2.1`, `com.unity.modules.imageconversion@1.0.0`, `com.unity.2d.common@15.0.0`, `packages-lock.json`, `com.unity.modules.ai`, `Lock: ext.nunit`, `com.unity.modules.terrain`, `com.unity.modules.physics2d@1.0.0`, `com.unity.2d.sprite@1.0.0`, `com.unity.2d.tooling`, `Lock: modules.subsystems`, `packages-lock.json`, `com.unity.modules.imgui@1.0.0`, `com.unity.2d.spriteshape`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.2d.psdimporter`, `dependencies`, `com.unity.nuget.mono-cecil@1.11.5`, `dependencies`, `com.unity.mathematics@1.2.6`, `com.unity.inputsystem`, `com.unity.modules.ui@1.0.0`?**
  _High betweenness centrality (0.205) - this node is a cross-community bridge._
- **Are the 40 inferred relationships involving `Board` (e.g. with `BoardMoveTests.BlackPawn_OnFirstRank_BecomeQueen()` and `BoardMoveTests.MakeMove_FromEmptySquare_Throws()`) actually correct?**
  _`Board` has 40 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Name`, `Description`, `Placements` to the rest of the system?**
  _44 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.07723577235772358 - nodes in this community are weakly interconnected._
- **Why does `Piece` connect `Board & Greedy AI` to `Core Script Modules`, `RunState`, `PieceDefinition`?**
  _High betweenness centrality (0.021) - this node is a cross-community bridge._
- **Are the 38 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 38 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.09915966386554621 - nodes in this community are weakly interconnected._