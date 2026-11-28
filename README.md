# Lantern Isle

A stylized isometric Unity game: you play as a girl in a tunic with a ponytail,
collecting drifting lanterns on a floating island full of grass, streets and
picturesque cutaway houses. Talk to the villagers, and walk into any house to
explore its dollhouse-style interior.

## Open it

- Requires **Unity 2022.3 LTS** (any patch, e.g. 2022.3.45f1) — Built-in Render Pipeline, no extra packages needed beyond the default uGUI.
- Open the folder `LanternIsle` in Unity Hub (or `File > Open Project`).
- Open `Assets/Scenes/Island.unity` and press **Play**.

## Controls

| Input | Action |
| --- | --- |
| WASD / Arrow keys | Move (camera-relative, isometric) |
| E | Talk to NPC / enter house / leave house |
| Esc / Enter / Space | Close dialogue |
| Mouse wheel | Zoom camera in / out |
| Click dialogue buttons | Choose a dialogue option |

## What's in the game

- **Floating island**: procedural grass island with a rocky underside, cobble
  streets, a plaza with lampposts, trees, flowers, bushes, drifting clouds,
  distant floating isles and a waterfall off the edge.
- **The girl**: procedurally built character (tunic, ponytail that sways as she
  walks, bobbing animation).
- **5 houses** as open-front "cutaway" dioramas (roof, three walls, furniture,
  glowing windows). Press **E** at a door to transition (with a fade) into the
  `HouseInterior` scene: a furnished room (fireplace, bed, bookshelf, window,
  hanging lantern) with the homeowner NPC inside. Walk to the door mat to go
  back outside.
- **4 NPCs** (Mira, Old Tom, Pippin, Elder Sage) with branching dialogue trees
  and typewriter text.
- **12 lanterns** to collect — they bob, spin, glow (HDR emissive + point
  lights) and chime when picked up.
- **Lighting**: gradient-sun skybox, warm directional sun with soft shadows,
  distance fog, and a custom post-processing pass (HDR bloom + ACES tonemap +
  saturation + vignette) on the camera.

## Project layout

```
LanternIsle/
  Assets/
    Scenes/       Island.unity, HouseInterior.unity
    Scripts/      Bootstrap, WorldBuilder, InteriorBuilder, PlayerController,
                  CameraRig, Interactable/NPC/Dialogue/UI, LanternPickup, ...
    Shaders/      GradientSky (skybox), PostFX (bloom/tonemap)
    Materials/    SkyGradient, PostFX
  Packages/manifest.json
  ProjectSettings/  ProjectVersion.txt, EditorBuildSettings.asset (both scenes)
```

The world is built procedurally at runtime by `WorldBuilder` / `InteriorBuilder`
(see `Kit`, `MeshBuilder`, `Palette`, `CharacterBuilder`), so the two scenes only
contain the sun, the isometric camera and a `Bootstrap` object.
