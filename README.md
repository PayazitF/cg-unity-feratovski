# Safe City Parking

**Live version (WebGL): https://payazitf.github.io/cg-unity-feratovski/**

- Demo video: https://youtu.be/cImjnAJx8j4
- Release v1.0 (Windows build): https://github.com/PayazitF/cg-unity-feratovski/releases/tag/v1.0
- Presentation slides: `Documents/Safe City Parking Slides.pptx`

## Title and team

| | |
|---|---|
| Project | Safe City Parking |
| Author | Payazit Feratovski (student ID 1007325), individual project |
| Course | Computer Graphics, Winter semester 2026/27, International Balkan University |
| Lecturer | Asst. Amra Abazi |
| Repository | https://github.com/PayazitF/cg-unity-feratovski |

## Description

Safe City Parking is a single-level 3D car parking game made in Unity 6 with the Universal Render Pipeline. The theme comes from the Safe City traffic-camera system in Skopje, which is used only as a setting: the glowing parking bay looks like a camera detection zone, and no real data is used. The player drives a sedan through a small city, stops inside the marked bay and presses Space to park. The score is calculated from the distance to the center of the bay and the angle to its direction, minus a penalty for every crash. Up to three stars can be earned, every crash removes a star, and more than three crashes fail the level and restart it. The city is built from CC0 low-poly kits, with a barrier gate that opens when the car approaches and a pedestrian who patrols the sidewalk and runs away when the car gets close. The project demonstrates the topics of the course: transformations, procedural modeling, texture mapping, custom shaders, lighting and rendering, animation and physics, and user interaction. It runs in the browser and as a Windows build.

## Screenshots

| | |
|---|---|
| ![Main menu](Screenshots/01-main-menu.jpg) | ![Controls](Screenshots/02-controls.jpg) |
| ![Driving](Screenshots/03-driving.jpg) | ![Pedestrian runs away](Screenshots/04-pedestrian-runs-away.jpg) |
| ![Top-down parking bay](Screenshots/05-top-down-parking-bay.jpg) | ![Barrier gate](Screenshots/06-barrier-gate.jpg) |
| ![Result screen](Screenshots/07-result-screen.jpg) | |

Gameplay preview (GIF made from frames of the running game):

![Gameplay preview](Screenshots/preview.gif)

## Controls

| Key | Action |
|---|---|
| W / Up Arrow | Accelerate |
| S / Down Arrow | Brake and reverse |
| A / D or Left / Right Arrow | Steer |
| Space or P | Park (stop inside the bay first) |
| C | Switch between the chase camera (perspective) and the top-down camera (orthographic) |
| Enter | Skip the intro camera flight |
| Left mouse click | Pick an object (it is highlighted yellow and its name is logged) |

## Topic mapping

Scene: `Assets/Scenes/Level1`. Scripts: `Assets/Scripts`. Shaders: `Assets/Shaders`.

### 3.1 Transformations

| Requirement | Where | Explanation |
|---|---|---|
| [M] Transform hierarchy, local and world space | `Car` > `sedan` > `Wheel_FL/FR/RL/RR` (Level1); `Environment` groups all city pieces | The wheels are grandchildren of the car. They rotate in local space around their own axle (`Space.Self`) while the car moves in world space with its Rigidbody. |
| [M] Object moved, rotated and scaled from C# each frame with `Time.deltaTime` | `CarController.cs` (move and steer), `WheelSpin.cs` (rotate), `ScalePulse.cs` on `ParkingSpot/Glow` (scale) | All three use `Time.deltaTime` so the speed does not depend on the frame rate. |
| [M] Quaternion rotations | `CameraFollow.cs` (`Quaternion.Slerp`, `Quaternion.LookRotation`), `PedestrianWalker.cs` (`Quaternion.Slerp`) | See "Why quaternions avoid gimbal lock" below. |
| [M] Perspective and orthographic switch | `CameraFollow.cs` on `Main Camera`, key C | The camera also widens its field of view with the car's speed. |
| [M] MVP chain paragraph | "Model, View, Projection in this scene" below | |
| [B] Vertex displacement shader | Not implemented | |
| [B] Manual look-at camera | Not implemented | |

### 3.2 Modeling

| Requirement | Where | Explanation |
|---|---|---|
| [M] Custom Blender model | Not implemented | The course did not cover Blender and this is an individual project. Free CC0 kits are used for the models instead. |
| [M] Procedural mesh with the Mesh API | `ProceduralRamp.cs` on `Ramp` | A wedge made from vertices, triangles, normals and UVs, with flat faces and a `MeshCollider`. |
| [M] Bezier or spline curve | `BezierPath.cs` and `IntroCameraRail.cs` on `CameraPath` and `Main Camera` | A cubic Bezier curve evaluated with De Casteljau's algorithm is the rail of the intro camera. |
| [B] CSG, sculpting, voxels, LOD | Not implemented | |

### 3.3 Texture mapping

| Requirement | Where | Explanation |
|---|---|---|
| [M] Blender model with clean UVs | Not implemented | See the note in 3.2. |
| [M] PBR material with several maps | `Asphalt_Mat` (Assets/Materials) | Albedo, normal and ambient occlusion maps from ambientCG Road012A. Metallic is 0 and smoothness 0.3 set as values. |
| [M] Tiling and animated UV | Tiling 4 x 4 on `Asphalt_Mat`; scrolling chevrons in `ParkingGlow.shader` on `ParkingSpot/Glow` | The chevrons scroll with `_Time` in the shader. |
| [M] Procedural texture | `CheckerboardTexture.cs` on `BarrierGate/BarrierPivot/Arm` | A `Texture2D` filled with a checker pattern in code, point filtered. |
| [M] Skybox and filtering note | Window > Rendering > Lighting > Environment; "Texture filtering" below | |
| [B] Render Texture, decals | Not implemented | |

### 3.4 Shading

| Requirement | Where | Explanation |
|---|---|---|
| [M] Two custom shaders | `BlinnPhongLambert.shader` and `ParkingGlow.shader` | Both are written in HLSL for URP. |
| [M] Own lighting model | `BlinnPhongLambert.shader`, material `CarPaint_Mat` on `Car/sedan/body` | Lambert diffuse with `dot(N, L)`, Blinn-Phong specular with the half vector and a shininess exponent, ambient from spherical harmonics, main-light shadows. |
| [M] Normal mapping | `BlinnPhongLambert.shader` (normal map slot with a tangent-to-world matrix), `Asphalt_Mat` | |
| [M] Transparent or emissive material | `ParkingGlow_Mat` on `ParkingSpot/Glow` | Transparent additive material with a Fresnel glow. |
| [B] Parallax, tessellation, SSS, shading toggle | Not implemented | |

### 3.5 Rendering

| Requirement | Where | Explanation |
|---|---|---|
| [M] Three light types, real-time shadows, bias | `Directional Light`, `Point Light`, `Spot Light` on `Car` | Real-time shadows from the directional light. Shadow bias and normal bias are set on the light to avoid shadow acne and peter panning. |
| [M] Baked or mixed lighting, Light Probes, Reflection Probe | Lighting settings (Mixed, Shadowmask) with baked data in `Assets/Scenes/Level1`; `Light Probe Group`; `Reflection Probe` | |
| [M] Linear color space, post-processing | Project Settings > Player (Linear); `Global Volume`; SMAA on `Main Camera` | Tonemapping (ACES), Bloom and Vignette. |
| [M] Raycasting | `ObjectPicker.cs` on `Main Camera` | A ray from the camera through the mouse position (`Physics.Raycast`) selects and highlights an object. |
| [M] Performance | URP, frustum culling | The WebGL build was tested in the browser. |
| [B] SSAO, custom post-process, debug menu | Not implemented | |

### 3.6 Animation and simulation

| Requirement | Where | Explanation |
|---|---|---|
| [M] Keyframe animation with easing curves | `BarrierLift` clip on `BarrierGate/BarrierPivot` (Assets/Animations) | Two keys in the Animation window with smooth curves. `ProximityBarrier.cs` scrubs the clip with the car's distance. The intro camera also eases with SmoothStep. |
| [M] Rigged character, Animator, blend tree | `Pedestrian` with `PedestrianController` and `PedestrianWalker.cs` | A one-dimensional blend tree on the `Speed` parameter mixes idle, walk and sprint clips. The character is from Kenney's Mini Skate Kit with its own rig. The Animator has a single locomotion state. |
| [M] Physics, colliders, collision events | `Car` (Rigidbody, Box Collider), `CarController.cs`, `CollisionCounter.cs` (`OnCollisionEnter`), `ParkingSpot.cs` and `ProximityBarrier.cs` (triggers) | Buildings and barriers have colliders. |
| [M] Particle system | `Exhaust` on `Car` | |
| [B] IK, cloth, NavMesh, ML-Agents | Not implemented | |

### 3.7 Interaction and application

| Requirement | Where | Explanation |
|---|---|---|
| [M] Input System | `CarController.cs`, `CameraFollow.cs`, `ObjectPicker.cs`, `ParkingSpot.cs` | New Input System package. |
| [M] Menu, controls panel, restart and quit | `MainMenu` scene with `MainMenu.cs`; result panel with `GameManager.cs` | Start, Controls, Back, Quit; Restart and Quit after a run. Quit has no effect in the browser. |
| [M] Audio | `EngineSound.cs`, `MenuMusic.cs`, `CollisionCounter.cs` (crash), `GameManager.cs` (success) | Sounds in `Assets/Audio`, credited below. |

## Technical notes

### Model, View, Projection in this scene

Each vertex goes through three matrices in the vertex shader. The Model matrix places a mesh in the world: it comes from the Transform of the object and of all its parents (for example wheel, sedan, car). The View matrix moves the world so that the camera is at the origin, which is the inverse of the camera's transform. The Projection matrix turns the camera space into clip space with perspective (far objects smaller) or orthographic projection (no size change with distance). The C key switches the projection at runtime, and clip position = P x V x M x vertex.

### Why quaternions avoid gimbal lock

With Euler angles, two rotation axes can line up (for example when pitching by 90 degrees) and one degree of freedom is lost. A quaternion stores a rotation as an axis and an angle in four numbers, so there is no such singular case. `Quaternion.Slerp` also interpolates rotations along the shortest path at a constant speed, and `Quaternion.LookRotation` builds a rotation from a direction. The follow camera and the pedestrian use them.

### Texture filtering

The asphalt uses mipmaps with trilinear filtering and anisotropic level 4, which removes shimmering at grazing angles. The generated checkerboard uses point filtering, so its squares stay sharp. Color textures are imported as sRGB and the normal map as a normal map, because the project uses Linear color space.

### Shadow bias

The directional light has a small depth bias and normal bias. A bias that is too small causes shadow acne (stripes on lit surfaces), and one that is too large detaches shadows from objects (peter panning).

## Known limitations

- No custom Blender model (see 3.2 and 3.3).
- The custom shader reacts only to the main directional light, not to point or spot lights.
- The Animator controllers are simple (one state each).
- Only one level.
- The Quit button does nothing in the browser build.

## How to run

- Unity 6 LTS, version 6000.3.26f1 (Unity 6.3), Universal Render Pipeline.
- Install Git LFS (`git lfs install`) before cloning, because large binaries are stored with LFS.
- Open the project in Unity, open `Assets/Scenes/MainMenu` and press Play. The scene order in Build Settings is MainMenu (0), Level1 (1).
- Windows build: download the zip from the v1.0 release.
- WebGL build: File > Build Profiles > Web, compression Gzip with Decompression Fallback, output to the `docs` folder (served by GitHub Pages).

## Team contribution

Individual project: Payazit Feratovski made the game design, scenes, scripts, shaders, animation setup, builds and documentation. AI tools helped as described below.

## Credits and licenses

| Asset | Source | License |
|---|---|---|
| Car Kit | Kenney, https://kenney.nl/assets/car-kit | CC0 |
| City Kit (Commercial) | Kenney, https://kenney.nl/assets/city-kit-commercial | CC0 |
| City Kit (Roads) | Kenney, https://kenney.nl/assets/city-kit-roads | CC0 |
| Mini Skate Kit (characters, animations, props) | Kenney, https://kenney.nl/assets/mini-skate | CC0 |
| Road012A asphalt textures (1K) | ambientCG, https://ambientcg.com/view?id=Road012A | CC0 |
| Skybox | SKYBOX_SOURCE_AND_LICENSE | |
| Sound effects and menu music | Generated with ElevenLabs, https://elevenlabs.io | Generated under the author's ElevenLabs account |
| Unity packages | Universal Render Pipeline, Input System, TextMeshPro | Unity package licenses |

## AI-tool disclosure

- **Claude (Anthropic):** used as a planning and coding assistant. It helped with the project plan, wrote or reviewed C# scripts and HLSL shaders, and explained Unity workflows. The author built the scenes, tested and adjusted everything, and can explain the code and the shaders.
- **ElevenLabs:** used to generate the sound effects and the menu music.
- No AI-generated 3D models or textures are used. All models and textures come from the CC0 sources above.
