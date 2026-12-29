# Graph Report - Rogue Chess  (2026-12-29)

## Corpus Check
- 48 files · ~8,948 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 613 file(s) not represented in the graph (top: .meta 553, .asset 40, .asmdef 8)
- WARNING: 613 of 1098 files seen (56%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 919 nodes · 1987 edges · 79 communities (30 shown, 49 thin omitted)
- Extraction: 84% EXTRACTED · 16% INFERRED · 0% AMBIGUOUS · INFERRED: 309 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Graph Freshness
- Built from commit: `05a92d2c`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Chess.Core
- com.unity.render-pipelines.core
- com.unity.2d.tilemap@1.0.0
- Lock: dt.app-ui
- Lock: settings-manager
- com.unity.modules.jsonserialize@1.0.0
- com.unity.collab-proxy
- Lock: modules.cloth
- Package Manifest A
- Package Manifest B
- PieceDefinitionAsset
- com.unity.2d.sprite@1.0.0
- com.unity.nuget.newtonsoft-json@3.2.1
- Chess.Core.Tests
- RunState
- com.unity.2d.common@15.0.0
- com.unity.burst@1.8.4
- GameController.cs
- GameController
- Coord
- com.unity.modules.terrain
- com.unity.modules.physics2d@1.0.0
- Coord
- BoardView
- PieceType
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- GhostAbility
- com.unity.mathematics@1.2.6
- com.unity.inputsystem
- com.unity.modules.imgui@1.0.0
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
4. `BoardView` - 21 edges
5. `Coord` - 21 edges
6. `Move` - 19 edges
7. `RunState` - 18 edges
8. `GameController` - 17 edges
9. `GameState` - 17 edges
10. `PieceDefinition` - 16 edges

## Surprising Connections (you probably didn't know these)
- `Rogue_Chess` --conceptually_related_to--> `Unity Editor 6000.6.6f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `AbilityTests` --calls--> `ArmoredAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/AbilityTests.cs → Assets/_Project/Scripts/Core/Abilities/ArmoredAbility.cs
- `FairyPiecesTests` --calls--> `PieceDefinition`  [INFERRED]
  Assets/_Project/Tests/Tests/FairyPiecesTests.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs
- `RunStateTests` --calls--> `ArmoredAbility`  [INFERRED]
  Assets/_Project/Tests/Tests/RunStateTests.cs → Assets/_Project/Scripts/Core/Abilities/ArmoredAbility.cs
- `GameController` --references--> `BoardView`  [EXTRACTED]
  Assets/_Project/Scripts/Presentation/GameController.cs → Assets/_Project/Scripts/Presentation/BoardView.cs

## Import Cycles
- None detected.

## Communities (79 total, 49 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.10
Nodes (18): Board, Size, MoveGenerator, MoveRecord, Piece, Definition, HasMoved, HasShield (+10 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.10
Nodes (13): MinimaxAI, GameState, Board, IsOver, SideToMove, Winner, Move, Side (+5 more)

### Community 3 - "com.unity.render-pipelines.core"
Cohesion: 0.05
Nodes (43): dependencies, depth, source, version, dependencies, depth, source, url (+35 more)

### Community 4 - "com.unity.2d.tilemap@1.0.0"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.07
Nodes (31): dependencies, depth, source, url, version, dependencies, depth, source (+23 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.05
Nodes (39): dependencies, depth, source, url, version, dependencies, depth, source (+31 more)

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

### Community 12 - "PieceDefinitionAsset"
Cohesion: 0.13
Nodes (9): ArmoredAbility, Description, Name, AbilityAsset, ArmoredAbilityAsset, GhostAbilityAsset, PieceDefinitionAsset, Welcome2DScript (+1 more)

### Community 13 - "com.unity.2d.sprite@1.0.0"
Cohesion: 0.12
Nodes (18): dependencies, depth, source, url, version, dependencies, dependencies, depth (+10 more)

### Community 14 - "com.unity.nuget.newtonsoft-json@3.2.1"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, url, version, dependencies, depth, source (+5 more)

### Community 15 - "Chess.Core.Tests"
Cohesion: 0.16
Nodes (5): Evaluator, KingValue, GreedyAI, Chess.Core.Tests, Chess.AI

### Community 16 - "RunState"
Cohesion: 0.07
Nodes (17): Army, Placements, BattleSetup, RunState, CombatIndex, PlayerArmy, RewardOptions, Status (+9 more)

### Community 17 - "com.unity.2d.common@15.0.0"
Cohesion: 0.11
Nodes (18): depth, source, url, version, dependencies, depth, source, url (+10 more)

### Community 18 - "com.unity.burst@1.8.4"
Cohesion: 0.05
Nodes (44): dependencies, depth, source, version, dependencies, dependencies, depth, source (+36 more)

### Community 19 - "GameController.cs"
Cohesion: 0.22
Nodes (3): Chess.UI, Chess.Data, Chess.Presentation

### Community 21 - "Coord"
Cohesion: 0.14
Nodes (11): Ability, Description, Name, PieceDefinition, Abilities, Jumps, Name, Slides (+3 more)

### Community 22 - "com.unity.modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 23 - "com.unity.modules.physics2d@1.0.0"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, url, version, dependencies, depth, source (+11 more)

### Community 26 - "PieceType"
Cohesion: 0.22
Nodes (8): PieceType, Bishop, Custom, King, Knight, Pawn, Queen, Rook

### Community 27 - "packages-lock.json"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 30 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.06
Nodes (34): dependencies, depth, source, version, dependencies, depth, source, version (+26 more)

### Community 31 - "GhostAbility"
Cohesion: 0.50
Nodes (3): GhostAbility, Description, Name

### Community 32 - "com.unity.mathematics@1.2.6"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 36 - "com.unity.inputsystem"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, url, version, depth, source, version (+8 more)

### Community 38 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.08
Nodes (25): dependencies, depth, source, version, dependencies, depth, source, version (+17 more)

### Community 88 - "dependencies"
Cohesion: 0.08
Nodes (24): dependencies, depth, source, version, dependencies, depth, source, version (+16 more)

## Knowledge Gaps
- **44 isolated node(s):** `Size`, `Board`, `IsOver`, `SideToMove`, `Winner` (+39 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 338 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **49 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `dependencies` to `com.unity.render-pipelines.core`, `com.unity.2d.tilemap@1.0.0`, `Lock: dt.app-ui`, `Lock: settings-manager`, `com.unity.modules.jsonserialize@1.0.0`, `com.unity.collab-proxy`, `Lock: modules.cloth`, `com.unity.2d.sprite@1.0.0`, `com.unity.nuget.newtonsoft-json@3.2.1`, `com.unity.2d.common@15.0.0`, `com.unity.burst@1.8.4`, `com.unity.modules.terrain`, `com.unity.modules.physics2d@1.0.0`, `packages-lock.json`, `com.unity.modules.unitywebrequest@1.0.0`, `com.unity.mathematics@1.2.6`, `com.unity.inputsystem`, `com.unity.modules.imgui@1.0.0`?**
  _High betweenness centrality (0.192) - this node is a cross-community bridge._
- **Are the 40 inferred relationships involving `Board` (e.g. with `BoardMoveTests.BlackPawn_OnFirstRank_BecomeQueen()` and `BoardMoveTests.MakeMove_FromEmptySquare_Throws()`) actually correct?**
  _`Board` has 40 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Size`, `Board`, `IsOver` to the rest of the system?**
  _44 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.09540702016430172 - nodes in this community are weakly interconnected._
- **Why does `Piece` connect `Board & Greedy AI` to `Minimax AI & Coordinates`, `Chess.Core`, `RunState`, `Coord`, `PieceType`, `BoardView.GetSprite`?**
  _High betweenness centrality (0.021) - this node is a cross-community bridge._
- **Are the 38 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 38 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.09716599190283401 - nodes in this community are weakly interconnected._