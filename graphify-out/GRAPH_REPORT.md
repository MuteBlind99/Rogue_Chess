# Graph Report - Rogue Chess  (2026-12-24)

## Corpus Check
- Corpus is ~5,691 words - fits in a single context window. You may not need a graph.

## Summary
- 755 nodes · 1577 edges · 83 communities (40 shown, 43 thin omitted)
- Extraction: 82% EXTRACTED · 18% INFERRED · 0% AMBIGUOUS · INFERRED: 286 edges (avg confidence: 0.85)
- Token cost: 38,906 input · 0 output

## Community Hubs (Navigation)
- Board & Greedy AI
- Minimax AI & Coordinates
- Core Script Modules
- Lock: searcher
- Lock: 2d.tilemap
- Lock: dt.app-ui
- Lock: settings-manager
- Lock: modules.jsonserialize
- Lock: collab-proxy
- Lock: modules.cloth
- Package Manifest A
- Package Manifest B
- Lock: modules.ai
- Lock: burst
- Lock: ai.assistant
- Lock: ai.inference
- Lock: 2d.animation
- Lock: 2d.common
- Lock: 2d.sprite
- Lock: mathematics
- Lock: ext.nunit
- Lock: test-framework
- Lock: modules.ui
- Lock: modules.vectorgraphics
- Lock: ugui
- Lock: inputsystem
- Lock: modules.subsystems
- Lock: timeline
- Lock: modules.terrain
- Lock: 2d.aseprite
- Lock: modules.assetbundle
- Lock: modules.audio
- Lock: modules.director
- Lock: modules.imgui
- Lock: modules.unitywebrequest
- Lock: modules.unitywebrequestassetbundle
- Lock: modules.unitywebrequestaudio
- Lock: modules.unityanalytics
- Lock: modules.unitywebrequesttexture
- Lock: modules.unitywebrequestwww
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
1. `Board` - 61 edges
2. `Piece` - 49 edges
3. `Coord` - 38 edges
4. `Move` - 30 edges
5. `Chess.Core` - 22 edges
6. `GameState` - 18 edges
7. `GameController` - 16 edges
8. `com.unity.modules.jsonserialize@1.0.0` - 16 edges
9. `BoardView` - 14 edges
10. `Side` - 13 edges

## Surprising Connections (you probably didn't know these)
- `Rogue_Chess` --conceptually_related_to--> `Unity Editor 6000.6.6f1`  [INFERRED]
  README.md → ProjectSettings/ProjectVersion.txt
- `GameState` --references--> `Board`  [EXTRACTED]
  Assets/_Project/Scripts/Core/GameState.cs → Assets/_Project/Scripts/Core/Board.cs
- `MoveGenerator` --calls--> `Coord`  [INFERRED]
  Assets/_Project/Scripts/Core/MoveGenerator.cs → Assets/_Project/Scripts/Core/Coord.cs
- `MoveRecord` --references--> `Move`  [EXTRACTED]
  Assets/_Project/Scripts/Core/MoveRecord.cs → Assets/_Project/Scripts/Core/Move.cs
- `Piece` --references--> `PieceType`  [EXTRACTED]
  Assets/_Project/Scripts/Core/Piece.cs → Assets/_Project/Scripts/Core/PieceType.cs

## Import Cycles
- None detected.

## Communities (83 total, 43 thin omitted)

### Community 0 - "Board & Greedy AI"
Cohesion: 0.12
Nodes (13): Board, Size, MoveRecord, Piece, HasMoved, Side, Type, BoardMoveTests (+5 more)

### Community 1 - "Minimax AI & Coordinates"
Cohesion: 0.06
Nodes (17): MinimaxAI, Coord, GameState, Board, IsOver, SideToMove, Winner, Move (+9 more)

### Community 2 - "Core Script Modules"
Cohesion: 0.07
Nodes (16): Evaluator, GreedyAI, PieceType, Bishop, King, Knight, Pawn, Queen (+8 more)

### Community 3 - "Lock: searcher"
Cohesion: 0.05
Nodes (43): dependencies, depth, source, version, dependencies, depth, source, url (+35 more)

### Community 4 - "Lock: 2d.tilemap"
Cohesion: 0.07
Nodes (30): dependencies, depth, dependencies, depth, source, url, version, source (+22 more)

### Community 5 - "Lock: dt.app-ui"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, url, version, dependencies, depth, source (+11 more)

### Community 6 - "Lock: settings-manager"
Cohesion: 0.11
Nodes (19): dependencies, depth, source, version, dependencies, depth, source, url (+11 more)

### Community 7 - "Lock: modules.jsonserialize"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 8 - "Lock: collab-proxy"
Cohesion: 0.11
Nodes (16): dependencies, depth, source, url, version, dependencies, depth, source (+8 more)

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

### Community 13 - "Lock: burst"
Cohesion: 0.17
Nodes (13): dependencies, dependencies, depth, source, version, dependencies, depth, source (+5 more)

### Community 14 - "Lock: ai.assistant"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, url, version, dependencies, depth, source (+5 more)

### Community 15 - "Lock: ai.inference"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, url, version, dependencies, depth, source (+5 more)

### Community 16 - "Lock: 2d.animation"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 17 - "Lock: 2d.common"
Cohesion: 0.17
Nodes (12): depth, source, url, version, dependencies, depth, source, url (+4 more)

### Community 18 - "Lock: 2d.sprite"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 19 - "Lock: mathematics"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 20 - "Lock: ext.nunit"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

### Community 21 - "Lock: test-framework"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, url, version, dependencies, depth, source (+4 more)

### Community 22 - "Lock: modules.ui"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 23 - "Lock: modules.vectorgraphics"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, dependencies, depth, source (+4 more)

### Community 24 - "Lock: ugui"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, url (+4 more)

### Community 25 - "Lock: inputsystem"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, url, version, depth, source, version (+3 more)

### Community 26 - "Lock: modules.subsystems"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 27 - "Lock: timeline"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 28 - "Lock: modules.terrain"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 29 - "Lock: 2d.aseprite"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, url, version, com.unity.2d.aseprite

### Community 30 - "Lock: modules.assetbundle"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.assetbundle, com.unity.modules.assetbundle

### Community 31 - "Lock: modules.audio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.audio@1.0.0, com.unity.modules.audio

### Community 32 - "Lock: modules.director"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.director@1.0.0, com.unity.modules.director

### Community 33 - "Lock: modules.imgui"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.imgui@1.0.0, com.unity.modules.imgui

### Community 34 - "Lock: modules.unitywebrequest"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequest@1.0.0, com.unity.modules.unitywebrequest

### Community 35 - "Lock: modules.unitywebrequestassetbundle"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestassetbundle, com.unity.modules.unitywebrequestassetbundle

### Community 36 - "Lock: modules.unitywebrequestaudio"
Cohesion: 0.33
Nodes (6): dependencies, depth, source, version, com.unity.modules.unitywebrequestaudio, com.unity.modules.unitywebrequestaudio

### Community 37 - "Lock: modules.unityanalytics"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unityanalytics

### Community 38 - "Lock: modules.unitywebrequesttexture"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequesttexture

### Community 39 - "Lock: modules.unitywebrequestwww"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.unitywebrequestwww

## Knowledge Gaps
- **18 isolated node(s):** `Size`, `Board`, `SideToMove`, `IsOver`, `Winner` (+13 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 301 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **43 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `dependencies` connect `Lock: modules.ai` to `Lock: searcher`, `Lock: 2d.tilemap`, `Lock: dt.app-ui`, `Lock: settings-manager`, `Lock: modules.jsonserialize`, `Lock: collab-proxy`, `Lock: modules.cloth`, `Lock: burst`, `Lock: ai.assistant`, `Lock: ai.inference`, `Lock: 2d.animation`, `Lock: 2d.common`, `Lock: 2d.sprite`, `Lock: mathematics`, `Lock: ext.nunit`, `Lock: test-framework`, `Lock: modules.ui`, `Lock: modules.vectorgraphics`, `Lock: ugui`, `Lock: inputsystem`, `Lock: modules.subsystems`, `Lock: timeline`, `Lock: modules.terrain`, `Lock: 2d.aseprite`, `Lock: modules.assetbundle`, `Lock: modules.audio`, `Lock: modules.director`, `Lock: modules.imgui`, `Lock: modules.unitywebrequest`, `Lock: modules.unitywebrequestassetbundle`, `Lock: modules.unitywebrequestaudio`, `Lock: modules.unityanalytics`, `Lock: modules.unitywebrequesttexture`, `Lock: modules.unitywebrequestwww`?**
  _High betweenness centrality (0.284) - this node is a cross-community bridge._
- **Are the 35 inferred relationships involving `Board` (e.g. with `BoardMoveTests.BlackPawn_OnFirstRank_BecomeQueen()` and `BoardMoveTests.MakeMove_FromEmptySquare_Throws()`) actually correct?**
  _`Board` has 35 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Size`, `Board`, `SideToMove` to the rest of the system?**
  _18 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Board & Greedy AI` be split into smaller, more focused modules?**
  _Cohesion score 0.12392426850258176 - nodes in this community are weakly interconnected._
- **Why does `dependencies` connect `Package Manifest B` to `Package Manifest A`, `Manifest: 2d.animation`, `Manifest: 2d.sprite`, `Manifest: 2d.spriteshape`, `Manifest: 2d.tilemap`, `Manifest: 2d.tilemap.extras`, `Manifest: 2d.tooling`, `Manifest: ai.assistant`, `Manifest: ai.inference`, `Manifest: ide.rider`, `Manifest: ide.visualstudio`, `Manifest: inputsystem`, `Manifest: learn.iet-framework`, `Manifest: modules.accessibility`, `Manifest: modules.adaptiveperformance`, `Manifest: modules.animation`, `Manifest: modules.assetbundle`, `Manifest: modules.audio`, `Manifest: modules.cloth`, `Manifest: modules.imgui`, `Manifest: modules.jsonserialize`, `Manifest: modules.particlesystem`, `Manifest: modules.physics`, `Manifest: modules.physics2d`, `Manifest: modules.physicscore2d`, `Manifest: modules.terrain`, `Manifest: modules.timelinefoundation`, `Manifest: modules.ui`, `Manifest: modules.uielements`, `Manifest: modules.umbra`, `Manifest: modules.unityanalytics`, `Manifest: modules.unitywebrequest`, `Manifest: modules.unitywebrequestassetbundle`, `Manifest: modules.unitywebrequesttexture`, `Manifest: modules.unitywebrequestwww`, `Manifest: modules.vectorgraphics`, `Manifest: modules.vehicles`, `Manifest: modules.video`, `Manifest: modules.xr`, `Manifest: render-pipelines.universal`, `Manifest: test-framework`, `Manifest: ugui`, `Manifest: visualscripting`?**
  _High betweenness centrality (0.013) - this node is a cross-community bridge._
- **Are the 32 inferred relationships involving `Piece` (e.g. with `Board.CreateStandard()` and `Board.MakeMove()`) actually correct?**
  _`Piece` has 32 INFERRED edges - model-reasoned connections that need verification._
- **Should `Minimax AI & Coordinates` be split into smaller, more focused modules?**
  _Cohesion score 0.06 - nodes in this community are weakly interconnected._