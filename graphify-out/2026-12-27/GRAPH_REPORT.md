# Graph Report - Rogue Chess  (2026-12-24)

## Corpus Check
- 32 files · ~5,922 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 562 file(s) not represented in the graph (top: .meta 514, .asset 33, .asmdef 7)
- WARNING: 562 of 1029 files seen (55%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 774 nodes · 1588 edges · 81 communities (38 shown, 43 thin omitted)
- Extraction: 83% EXTRACTED · 17% INFERRED · 0% AMBIGUOUS · INFERRED: 269 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Graph Freshness
- Built from commit: `1479dbf6`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Core Script Modules
- Lock: searcher
- Lock: 2d.tilemap
- Lock: dt.app-ui
- Lock: settings-manager
- Lock: modules.jsonserialize
- com.unity.collab-proxy
- Lock: modules.cloth
- Package Manifest A
- Package Manifest B
- Lock: modules.ai
- com.unity.collections@2.4.3
- com.unity.nuget.mono-cecil@1.11.5
- dependencies
- dependencies
- com.unity.2d.common@15.0.0
- com.unity.2d.psdimporter
- com.unity.modules.physics2d@1.0.0
- Lock: ext.nunit
- MoveGenerator.GetMoves
- com.unity.modules.imgui@1.0.0
- com.unity.modules.imageconversion@1.0.0
- com.unity.modules.ui@1.0.0
- com.unity.2d.sprite@1.0.0
- Lock: modules.subsystems
- packages-lock.json
- Lock: modules.terrain
- Lock: 2d.aseprite
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.2d.tooling
- com.unity.burst@1.8.4
- Lock: modules.unitywebrequest
- com.unity.mathematics@1.2.6
- com.unity.modules.tetgen
- com.unity.modules.umbra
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
1. `Board` - 55 edges
2. `Piece` - 52 edges
3. `Coord` - 33 edges
4. `Move` - 25 edges
5. `Chess.Core` - 24 edges
6. `GameState` - 18 edges
7. `GameController` - 16 edges
8. `com.unity.modules.jsonserialize@1.0.0` - 16 edges
9. `BoardView` - 14 edges
10. `MoveGeneratorTests` - 13 edges

## Surprising Connections (you probably didn't know these)
- `Rogue_Chess` --conceptually_related_to--> `Unity Editor 6000.6.6f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `Piece` --references--> `PieceDefinition`  [EXTRACTED]
  Assets/_Project/Scripts/Core/Piece.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs
- `StandardPieces` --calls--> `PieceDefinition`  [INFERRED]
  Assets/_Project/Scripts/Core/StandardPieces.cs → Assets/_Project/Scripts/Core/PieceDefinition.cs
- `GameState` --references--> `Board`  [EXTRACTED]
  Assets/_Project/Scripts/Core/GameState.cs → Assets/_Project/Scripts/Core/Board.cs
- `MoveRecord` --references--> `Move`  [EXTRACTED]
  Assets/_Project/Scripts/Core/MoveRecord.cs → Assets/_Project/Scripts/Core/Move.cs

## Import Cycles
- None detected.

## Communities (81 total, 43 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.10
Nodes (16): Board, Size, Coord, MoveRecord, Piece, Definition, HasMoved, Side (+8 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.07
Nodes (15): MinimaxAI, GameState, Board, IsOver, SideToMove, Winner, Move, Side (+7 more)

### Community 2 - "Core Script Modules"
Cohesion: 0.07
Nodes (16): Evaluator, KingValue, GreedyAI, PieceType, Bishop, King, Knight, Pawn (+8 more)

### Community 3 - "Lock: searcher"
Cohesion: 0.05
Nodes (43): dependencies, depth, source, version, dependencies, depth, source, url (+35 more)

### Community 4 - "Lock: 2d.tilemap"
Cohesion: 0.06
Nodes (34): dependencies, depth, dependencies, depth, source, url, version, source (+26 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, url, version, dependencies, depth, source (+11 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "Lock: modules.jsonserialize"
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

### Community 12 - "Lock: modules.ai"
Cohesion: 0.14
Nodes (14): dependencies, depth, source, version, dependencies, depth, source, version (+6 more)

### Community 13 - "com.unity.collections@2.4.3"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.collections@2.4.3, com.unity.collections

### Community 14 - "com.unity.nuget.mono-cecil@1.11.5"
Cohesion: 0.05
Nodes (38): dependencies, depth, source, url, version, dependencies, dependencies, depth (+30 more)

### Community 15 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.ai.inference

### Community 16 - "dependencies"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.animation

### Community 17 - "com.unity.2d.common@15.0.0"
Cohesion: 0.33
Nodes (6): depth, source, url, version, com.unity.2d.common@15.0.0, com.unity.2d.common

### Community 18 - "com.unity.2d.psdimporter"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.psdimporter

### Community 19 - "com.unity.modules.physics2d@1.0.0"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, url, version, dependencies, depth, source (+10 more)

### Community 20 - "Lock: ext.nunit"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, url (+5 more)

### Community 21 - "MoveGenerator.GetMoves"
Cohesion: 0.19
Nodes (8): MoveGenerator, PieceDefinition, Jumps, Name, Slides, Type, Value, StandardPieces

### Community 22 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 23 - "com.unity.modules.imageconversion@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 24 - "com.unity.modules.ui@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 25 - "com.unity.2d.sprite@1.0.0"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.2d.sprite@1.0.0, com.unity.2d.sprite

### Community 26 - "Lock: modules.subsystems"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 27 - "packages-lock.json"
Cohesion: 0.09
Nodes (23): dependencies, depth, source, version, dependencies, depth, source, version (+15 more)

### Community 28 - "Lock: modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 29 - "Lock: 2d.aseprite"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.aseprite

### Community 30 - "com.unity.modules.assetbundle"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 31 - "com.unity.modules.audio@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 32 - "com.unity.2d.tooling"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.tooling

### Community 33 - "com.unity.burst@1.8.4"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.burst@1.8.4, com.unity.burst

### Community 34 - "Lock: modules.unitywebrequest"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 35 - "com.unity.mathematics@1.2.6"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.mathematics@1.2.6, com.unity.mathematics

### Community 36 - "com.unity.modules.tetgen"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.tetgen

### Community 37 - "com.unity.modules.umbra"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.umbra

## Knowledge Gaps
- **25 isolated node(s):** `KingValue`, `Definition`, `Side`, `HasMoved`, `Type` (+20 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 308 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **43 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `Lock: modules.ai` to `Lock: searcher`, `Lock: 2d.tilemap`, `Lock: dt.app-ui`, `Lock: settings-manager`, `Lock: modules.jsonserialize`, `com.unity.collab-proxy`, `Lock: modules.cloth`, `com.unity.collections@2.4.3`, `com.unity.nuget.mono-cecil@1.11.5`, `dependencies`, `dependencies`, `com.unity.2d.common@15.0.0`, `com.unity.2d.psdimporter`, `com.unity.modules.physics2d@1.0.0`, `Lock: ext.nunit`, `com.unity.modules.imgui@1.0.0`, `com.unity.modules.imageconversion@1.0.0`, `com.unity.modules.ui@1.0.0`, `com.unity.2d.sprite@1.0.0`, `Lock: modules.subsystems`, `packages-lock.json`, `Lock: modules.terrain`, `Lock: 2d.aseprite`, `com.unity.modules.assetbundle`, `com.unity.modules.audio@1.0.0`, `com.unity.2d.tooling`, `com.unity.burst@1.8.4`, `Lock: modules.unitywebrequest`, `com.unity.mathematics@1.2.6`, `com.unity.modules.tetgen`, `com.unity.modules.umbra`?**
  _High betweenness centrality (0.271) - this node is a cross-community bridge._
- **Are the 35 inferred relationships involving `Board` (e.g. with `BoardMoveTests.BlackPawn_OnFirstRank_BecomeQueen()` and `BoardMoveTests.MakeMove_FromEmptySquare_Throws()`) actually correct?**
  _`Board` has 35 INFERRED edges - model-reasoned connections that need verification._
- **What connects `KingValue`, `Definition`, `Side` to the rest of the system?**
  _25 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.1013157894736842 - nodes in this community are weakly interconnected._
- **Why does `Piece` connect `Board & Greedy AI` to `Minimax AI & Coordinates`, `Core Script Modules`, `MoveGenerator.GetMoves`?**
  _High betweenness centrality (0.016) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.06896551724137931 - nodes in this community are weakly interconnected._