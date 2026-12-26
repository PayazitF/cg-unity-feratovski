# Safe City Parking

A single-level 3D car parking game for the Computer Graphics course (IBU, Skopje). Drive into the marked bay, park as precisely as you can and earn up to three stars. The "Safe City" traffic-camera system of Skopje is used only as a theme.

- **Author:** Payazit Feratovski
- **Engine:** Unity 6.3 LTS (6000.3.26f1), Universal Render Pipeline
- **Play online (WebGL):** https://payazitf.github.io/cg-unity-feratovski/
- **Download (Windows):** https://github.com/PayazitF/cg-unity-feratovski/releases/tag/v1.0
- **Demo video:** https://youtu.be/cImjnAJx8j4
- **Slides:** Documents/Safe City Parking Slides.pptx
## How to play

| Key | Action |
|---|---|
| W / S or Up / Down | Accelerate / brake and reverse |
| A / D or Left / Right | Steer |
| Space or P | Park (evaluates your position inside the bay) |
| C | Switch camera between perspective and orthographic |
| Enter | Skip the intro camera flight |
| Left mouse click | Pick an object (it is highlighted and its name is logged) |

Goal: stop inside the glowing bay and press Space.

Score = 100 x (0.5 x distance score + 0.5 x angle score) minus 5 points per crash.
Stars: 85 or more gives 3 stars, 60 or more gives 2 stars, otherwise 1 star. Every crash removes one star (minimum 1). More than 3 crashes fails the level and you restart.

## Topic mapping (assignment requirements)

| Topic | Where it is used | Files / objects |
|---|---|---|
| Transformations | Car and wheel hierarchy (Car > sedan > wheels), wheels spin around their own axle in local space, car moves and steers with translation and rotation, scale-based setup of the environment, perspective and orthographic projection toggle, speed-based field of view | `WheelSpin.cs`, `CarController.cs`, `CameraFollow.cs` |
| Modeling | Procedural ramp built with the Mesh API (vertices, triangles, normals, MeshCollider), low-poly kit models for city, road and car, grouped environment hierarchy | `ProceduralRamp.cs`, `Environment` object |
| Texture mapping | PBR asphalt material (color, normal, ambient occlusion maps, tiling, trilinear filtering, anisotropic filtering), checkerboard texture generated in code on the barrier arm | `Asphalt_Mat`, `CheckerboardTexture.cs` |
| Shading | Custom URP HLSL shader with Lambert diffuse and Blinn-Phong specular plus normal mapping (car paint), custom additive Fresnel shader with scrolling chevrons for the parking bay | `BlinnPhongLambert.shader`, `ParkingGlow.shader` |
| Rendering | Directional light with shadows, point light, reflection probe, post-processing volume, De Casteljau Bezier intro camera rail, follow camera | `BezierPath.cs`, `IntroCameraRail.cs`, `Global Volume`, `Reflection Probe` |
| Animation and simulation | Keyframe animation of the barrier arm driven by a proximity trigger, rigged pedestrian with an Animator blend tree (idle, walk, sprint) that patrols and runs away from the car, Rigidbody car physics, collisions and scoring | `ProximityBarrier.cs`, `PedestrianWalker.cs`, `PedestrianController`, `CollisionCounter.cs` |
| Interaction | Keyboard driving, camera toggle, mouse picking with raycasts, HUD (speed, gear, time), main menu, result panel, restart and quit | `ObjectPicker.cs`, `HudController.cs`, `MainMenu.cs`, `GameManager.cs` |

## Technical notes

- **MVP and transformations:** the model matrix comes from the Transform hierarchy, the view matrix from the camera, and the projection matrix switches between perspective and orthographic with the C key.
- **Rotation:** wheels and the camera use quaternions (`Quaternion.Slerp`, `LookRotation`) so no gimbal lock occurs.
- **Bezier camera:** the intro uses a cubic Bezier evaluated with De Casteljau's algorithm and SmoothStep easing. The race timer only starts after the flight ends.
- **Texture filtering:** mipmaps with trilinear and anisotropic filtering on the asphalt remove shimmering at grazing angles. The checkerboard uses point filtering to keep sharp squares.
- **Shading:** ambient light uses spherical harmonics, the main light and its shadows are sampled in the custom shader, and the shadow caster pass is reused from the URP Lit shader.
- **Animation:** the barrier animation is scrubbed by distance, so it opens when the car approaches and closes when it leaves. The pedestrian Animator uses a 1D blend tree on the `Speed` parameter.

## Known limitations

- The custom Blinn-Phong shader uses only the main directional light, so point and spot lights do not affect the car paint.
- The pedestrian Animator contains a single locomotion blend tree state.
- Only one level is included.
- The Quit button does nothing in the browser build.

## Credits and licenses

- 3D models: Kenney Car Kit, City Kit (Commercial), City Kit (Roads) and Mini Skate Kit (characters and their animations), by Kenney (kenney.nl), CC0.
- Asphalt texture: Road012A (1K), ambientCG.com, CC0.
- Sound effects and menu music: generated with ElevenLabs.
- Unity packages: Universal Render Pipeline, Input System, TextMeshPro.

## AI tools disclosure

- **Claude (Anthropic):** used as a coding and planning assistant. It helped plan the project, wrote or reviewed the C# scripts and the HLSL shaders, and explained Unity workflows. I built the scenes, tested and adjusted all values myself and I can explain every part of the project.
- **ElevenLabs:** used to generate engine, crash, success and menu music audio.
- No AI-generated 3D models or textures are used. All 3D models and textures come from the CC0 sources listed above.

## Build and run

1. Open the project with Unity 6.3 LTS (6000.3.26f1).
2. Open `Assets/Scenes/MainMenu` and press Play.
3. Large binaries are stored with Git LFS. Run `git lfs install` before cloning.
