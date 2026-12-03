# Pie Thrower

A 3D third-person action game built in **Unity 2021.3** by the indie team **BigPie Games**.

You play as **BagHead**, a cheerful boy who lives on the island of Castle Haven. When the alien **E.T. Buddy** lands his spaceship and tries to claim the island, BagHead has to defend his home. Cross an obstacle-filled island and throw boomerang mushrooms at the alien before he hits you first.

---

## Gameplay

- **Goal:** hit E.T. Buddy with a mushroom before he hits you. The first hit wins the island.
- **AI opponent:** E.T. Buddy chases you, dodges your throws and throws mushrooms back.
- **Hazards:** moving stone blocks and spinning beams can block your path, crush you against walls or knock you into the ocean. Being trapped or falling into the sea ends the game.
- **Fences:** wood and metal fences open only for BagHead, giving you cover the alien can't use.

### Controls

| Input | Action |
| --- | --- |
| `W` `A` `S` `D` | Move |
| `Space` | Jump (over gaps) |
| Left Mouse Button | Throw a mushroom (3-second cooldown) |
| `Esc` | Pause menu (resume / restart / quit) |

### Scenes

| Scene | Description |
| --- | --- |
| `CreditsScene` | Animated intro screen with the team and member names |
| `MainMenu` | Start menu with animated UI and button sounds |
| `BattleScene` | The main arena: BagHead vs. E.T. Buddy on Castle Haven |

---

## Features

- **Third-person player controller:** 3D movement, jumping, throw constraints and a custom camera controller
- **Boomerang mushroom projectiles** with flight mechanics, visual effects and sound for both the player and the AI
- **AI state machine** with four states (Nap → Chase → Attack → Evade), built on `NavMeshAgent` and synced to an Animator Controller
- **Dynamic obstacles:** moving stone walls (fixed or random speed), spinning beams and fences that open only for the player
- **Failure conditions:** getting trapped between a moving block and a wall, or falling into the ocean
- **Custom water shader** for an animated ocean, with ambient wave audio
- **Audio system:** an `AudioManager` with animation-driven footstep and jump sounds
- **UI:** animated credits, main menu, in-game pause menu and win/lose screens

---

## Getting Started

### Requirements
- [Unity Hub](https://unity.com/download) with **Unity 2021.3.42f1** (other 2021.3 LTS versions should also work)

### Run in the Editor
1. Clone the repository:
   ```bash
   git clone https://github.com/kenisqu/Pie-Thrower-Video-Game.git
   ```
2. In Unity Hub, click **Add → Add project from disk** and select the cloned folder.
3. Open `Assets/Scenes/CreditsScene.unity` and press **Play**.

### Build
Go to **File → Build Settings**, check that `CreditsScene`, `MainMenu` and `BattleScene` are in the scene list, pick your platform (macOS or Windows) and click **Build**. Build output is not stored in this repository.

---

## Project Structure

```
Assets/
├── Scripts/
│   ├── Player Control/      # PlayerController, PlayerTrappedDetector
│   ├── AIPlayer Control/    # AIPlayerController (4-state AI)
│   ├── Boomerang/           # Player & AI mushroom projectiles + sound
│   ├── Terrain/             # Moving walls, spinning beams, fences, game over
│   ├── EndGame/             # Menus, restart, quit, fall-into-ocean check
│   ├── EventManager/        # AudioManager, CharacterAudioTrigger
│   ├── CameraController.cs
│   └── StartScene.cs
├── Prefabs/                 # Player-bagHead, AI_Player, BoomerangMushroom, GameEnd
├── Scenes/                  # CreditsScene, MainMenu, BattleScene
├── AnimatorController/      # Player and AI animation controllers
├── Material/Shader/         # WaterShader
├── Audio/                   # Music and sound effects
└── (third-party asset packs: environment, characters, animations, UI)
```

---

## Team (BigPie Games)

| Member | Contributions |
| --- | --- |
| **Shuyun Yuan** | Core gameplay design, third-person camera, player input and movement, mushroom projectile with effects |
| **Xiangyu Qu** | BagHead prefab and animation controller, spinning beams, player-only fences, fall-into-ocean end condition |
| **Qian Li** | AI state machine (Nap/Chase/Attack/Evade), ocean water shader, AudioManager and animation-synced sounds |
| **Zhiguo Li** | Credits scene, main menu, in-game pause menu, win/lose screens, weapon flight design |
| **Jingjing Yan** | Asset sourcing, scene layout and physics setup, moving obstacles with audio, trapped-player detection |

---

## Known Issues

- The player's throw animation isn't perfectly synced with the moment the projectile is released.
- The game is fairly hard and needs quick, precise input to win.
- When the player is pushed against a wall, the camera can partly hide the character.

---

## Credits

All gameplay code is original. Third-party assets were used for the environment, characters, animations, audio and fonts:

- **Environment:** [Forest Ruins Pack Cute Series](https://assetstore.unity.com/packages/3d/environments/fantasy/forest-ruins-pack-cute-series-182412) (island, skybox), [Low Poly Island Pack](https://assetstore.unity.com/packages/3d/environments/low-poly-island-pack-199222) (stones), [Pandazole Nature Environment](https://assetstore.unity.com/packages/3d/environments/pandazole-nature-environment-low-poly-pack-212621) (plants), [Low Poly Islands](https://a3d.artstation.com/projects/dOaxyX) (water texture)
- **Characters:** [Funny Characters Low Poly Pack by ithappy](https://assetstore.unity.com/packages/3d/characters/humanoids/funny-characters-low-poly-asset-pack-by-ithappy-242892)
- **Animations:** [Free 32 RPG Animations](https://assetstore.unity.com/packages/3d/animations/free-32-rpg-animations-215058), [Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/basic-motions-free-154271), [Throwing Animations](https://assetstore.unity.com/packages/3d/animations/throwing-animations-157745)
- **Audio:** [Shooting Sound](https://assetstore.unity.com/packages/audio/sound-fx/shooting-sound-177096), [Ocean Waves](https://freesound.org/people/Profispiesser/sounds/550915/), [UI Button Sounds](https://assetstore.unity.com/packages/audio/sound-fx/ui-sound-effects-collection-pack-2-buttons-27803), [Free Cinematic SFX](https://assetstore.unity.com/packages/audio/sound-fx/free-cinematic-sound-effects-224972), [Regular Impact Sounds](https://assetstore.unity.com/packages/audio/sound-fx/regular-impact-sounds-sound-effects-278024), [Footsteps – Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879), fence sounds from Freesound ([1](https://freesound.org/people/sit_walk/sounds/618083/), [2](https://freesound.org/people/MathewHenry/sounds/700685/)), CasualThemes music
- **Font:** [Matemasie](https://fonts.google.com/specimen/Matemasie)
