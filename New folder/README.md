# Mewgi Islands: 3D Game Artist Technical Test

Two stylized, mobile-friendly island zones made in Unity URP by Vedant Gurjar.

![Green Island](Docs/GreenIsland.png)
![Desert Island](Docs/DesertIsland.png)

## The idea

The two islands were once joined by a pair of stone portals.

- **Zone 01, Green Island:** the portal still works. A stream runs from the waterfall, past the camp, to the sea.
- **Zone 02, Desert Island:** the portal is broken and half buried. An oasis and an old ruin are what is left.

Both zones share the same plan (camp in the centre, landmark at the back, boss arena, gate to the next zone), the same shapes and the same palette, so they read as one world. Each island can be seen from the gate of the other.

## Open the project

- **Unity version:** 6000.3.31f1 (Unity 6.3 LTS)
- **Render pipeline:** Universal Render Pipeline 17.3.0
- **Dependencies:** only packages from the Unity registry. They install by themselves.

1. Clone the repository and open the folder with Unity Hub.
2. Open a scene in `Assets/Mewgi/Scenes`:
   - `Zone01_GreenIsland`
   - `Zone02_DesertIsland`

## Folders in `Assets/Mewgi`

| Folder | Contents |
|---|---|
| `Scenes` | The two zones, with their lighting settings |
| `Prefabs` | One prefab for each model (`PF_`) |
| `Models` | FBX files (`SM_`). `Models/Combined` holds the merged small plants and rocks |
| `Materials` | Shared materials (`M_`) |
| `Shaders` | Water, gradient sky and portal swirl |
| `Textures` | (`T_`) Palette, water pattern and particle sprites |
| `Editor` | Tools that save the screenshots and the walkthrough videos |

Small plants, bushes and rocks are merged into a few meshes in the scenes. Their single prefabs are kept as the kit for further level work.

## Mobile optimization

- Almost all props share one material and one 512 x 128 palette texture, so they batch together.
- Static batching, plus merged small plants and rocks.
- Measured in Play mode in the editor, wide camera: Green Island 35 batches and 82k triangles, Desert Island 33 batches and 80k triangles (shadows included).
- One realtime directional light. Lamps and crystals use emission instead of extra lights.
- Water, sky and portal are light shaders that need no depth or opaque texture.
- The scenes contain no gameplay scripts or colliders, because the test covers the environment art only.

## Tools and credits

- Unity 6 and Blender.
- Art direction, review and scene adjustments by Vedant Gurjar.
- Models, shaders and editor tools were made with the help of an AI assistant (Claude).
- No paid, third-party or restricted assets are included.
