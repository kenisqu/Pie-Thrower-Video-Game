Shuyun Yuan   
syuan91@gatech.edu
Syuan91

Xiangyu Qu
xqu48@gatech.edu
Xqu48

Qian Li               
qli499@gatech.edu
Qli499

Zhiguo Li           
zli3281@gatech.edu
Zli3281

Jingjing Yan     
jyan380@gatech.edu
Jyan380

-----------------------


i. 

1) CreditsScene: This is the welcome or introductory screen that displays our team’s name and the names of each team member. 

2) BattleScene: This is the main gameplay area where the battle between the player character, BagHead, and the AI character, E.T. Buddy, takes place. 

3) MainMenu Scene: This scene appears when the player pauses the game, offering options to resume, restart, or quit. 

ii. 

1) In the far ocean lies a small island called Castle Haven, home to a joyful boy named BagHead. One day, a spaceship lands on the island, and an alien named E.T. Buddy intended to claim Castle Haven for himself. Now, an unavoidable battle between BagHead and E.T. Buddy is about to begin... You, the player, will control BagHead to defeat E.T. Buddy and defend his home. 

*Use the WASD keys to move BagHead horizontally;
*Press SPACE to jump over gaps. 
*Press the Left Mouse Button to fire your weapon—mushrooms—at E.T. Buddy. (you can fire once every 3 second).
*Press ESC to pause the game.

Meanwhile, E.T. Buddy will chase you and fire mushrooms back at you. The first one to hit their opponent with mushrooms wins and claims the island. Be cautious of the moving obstacles—they can block your path or even lead to your defeat. But remember, the fence opens only for you, offering protection along the way.

2) Where to Find:
a. Our team created prefabs and original C# scrips located in:
Assets/Prefabs/
Assets/Scripts/

b. Basic movement and attack animation and its animation controller located in: 
Assets/Blink/Art/Animations/Movement
Assets/Kevin/Iglesias/ThrowingAnimations/
Assets/AnimationController/

c. All referenced audio files located in
Assets/Audio/

d. Referenced character located in
Assets/Characters_7

e. All referenced environmental objects located in 
Assets/Forest Ruins Pack Cute Series
Assets/LowPolyIsland
Assets/RG-PolyIslandPack


iii. Known Problem Areas
1) The player’s throw animation is currently not synchronized with the exact moment the weapon is fired, causing a mismatch between the animation and projectile release. 
2) The game’s difficulty level is somewhat high, requiring very precise and quick control inputs, which may make it challenging for players to win. 
3) When the player collides with a wall, there will be a potential issue with visual occlusion, causing parts of the player to be improperly masked or hidden from view. 


i.v. Team Member Contribution

1) Jingjing Yan(Jy380): 
- Found suitable Unity asset resources; 
- Set up game scene layout and configured environmental objects for accurate physics responses; 
- Completed obstacle moving mechanism and implemented audio effects for stone moving and stone collision; 
- Completed failure check when player gets trapped by a moving block and walls.

Asset:
PieThrower\Assets\Forest Ruins Pack Cute Series
PieThrower\Assets\Low Poly Islands
PieThrower\Assets\RG-PolyIslandPack

Script:
PieThrower/Assets/Scripts/Terrain/MovingSetting.cs (uniform speed version)
PieThrower/Assets/Scripts/Terrain/MovingSettingRandom.cs (random speed version)
PieThrower/Assets/Scripts/Terrain/PlaySoundOnMovingWallCollision.cs
PieThrower/Assets/Scripts/Player Control/PlayerTrappedDetector.cs

2) Shuyun Yuan (syuan91):
- Defined core gameplay mechanics and features. 
- Developed a third-person camera controller.
- Implemented the player BagHead's input control, including 3D movement, shooting constraints and mechanisms.
- Implemented the mushroom projectile features along with its visual and sound effects.

Asset:
PieThrower/Assets/Prefabs/BoomerangMushroom.prefab
PieThrower/Assets/ShootingSound

Script:
PieThrower/Assets/Scripts/Player Controller/PlayerController.cs
PieThrower/Assets/Scripts/Boomerang/Boomerang.cs
PieThrower/Assets/Scripts/Boomerang/BoomerangSound.cs

3) Xiangyu Qu(xqu48):
- Created player BagHead prefab, set up an animation controller to manage, jump, attack, win animation etc. 
- Added spinning beams as obstacles, implemented audio effects.
- Set up wood and metal fences that trigger open only when the player approaches.
- Set up an end-game mechanism that triggers when the player fall into the ocean. 

Asset: 
PieThrower/Assets/Prefabs/Player-bagHead.prefab
PieThrower/Assets/AnimationController/PlayerAnimationCtrl

Script:
PieThrower/Assets/Scripts/Terrain/MetalFence.cs
PieThrower/Assets/Scripts/Terrain/WoodFence.cs
PieThrower/Assets/Scripts/Terrain/SpinningBeam1.cs
PieThrower/Assets/Scripts/Terrain/SpinningBeam2.cs
PieThrower/Assets/Scripts/EndGame/FallOffOceanRestart.cs

4) Qian Li (qli499):
- Created a 4-state AI state machine with Nap, Chase, Attack, and Evade, using NavMeshAgent and scripts to mirror a typical player behavior. Set up an Animator Controller to align animations with active state and movements.
- Created a waving ocean with a simple shader and a third party water ripple texture, adding auditory immersion to the game world.
- Implemented an AudioManager for handling character sound effects like footsteps and jumps, with a CharacterAudioTrigger to sync sounds with animations. 

Asset:
PieThrower/Assets/Prefabs/AI_Player.prefab (Customized by third party asset)
PieThrower/Assets/Material/Shader/WaterShader.shader
PieThrower/Assets/Audio/OceanWaves.wav
PieThrower/Assets/Characters_7
PieThrower/Assets/Footsteps - Essentials
PieThrower/Assets/Blink
PieThrower/Assets/Kevin Iglesias/Basic Motions

Script:
PieThrower/Assets/Scripts/AIPlayer Control/AIPlayerController.cs
PieThrower/Assets/Scripts/EventManager/AudioManager.cs
PieThrower/Assets/Scripts/EventManager/CharacterAudioTrigger.cs

5) Zhiguo Li(zli3281):
- Create an Credits Scene with animated UI/Text/Sound including Team/members
- Create Main Menu Scene with animated UI/Text and add buttons with the click sound 
- Create In-Game menu with buttons, and toggle on/off with the Escape key.
- Involve  gameplay design, and create pass/fail canvas with buttons
- Designs of the weapon flying mechanics for both the player and AIPlayer.

Asset:
PieThrower/Assets/Scenes/CreditsScene
PieThrower/Assets/Scenes/MainMenu
PieThrower/Assets/Images/
PieThrower/Assets/Audio/CaualThemes.mp3
PieThrower/Assets/UI_Buttons_Pack2
PieThrower/Assets/Prefabs/GameEnd
PieThrower/Assets/Animation/MainMenu
PieThrower/Assets/Animation/StartScene
PieThrower/Assets/Animation/Panel

Script:
PieThrower/Assets/Scripts/EndGame/GameQuitter.cs
PieThrower/Assets/Scripts/EndGame/GameStarter.cs
PieThrower/Assets/Scripts/EndGame/InGameToggle.cs
PieThrower/Assets/Scripts/EndGame/RestartGameToggle.cs
PieThrower/Assets/Scripts/StartScene.cs
PieThrower/Assets/Scripts/Boomerang/AiBoomerang.cs


V. Reference:

Our team used only basic third-party assets, including elements like castles, stones, trees, characters, audio, and simple animations. We then developed our own original code to bring the game to life.

1) Environmental Objects:
a. Island:
Forest Ruins Pack Cute Series https://assetstore.unity.com/packages/3d/environments/fantasy/forest-ruins-pack-cute-series-182412

b.Stone:
RG-PolyIslandPack
https://assetstore.unity.com/packages/3d/environments/low-poly-island-pack-199222

c.Plant:
https://assetstore.unity.com/packages/3d/environments/pandazole-nature-environment-low-poly-pack-212621

d.Water Texture:
Low Poly Islands
https://a3d.artstation.com/projects/dOaxyX

e.Skybox:
Forest Ruins Pack Cute Series https://assetstore.unity.com/packages/3d/environments/fantasy/forest-ruins-pack-cute-series-182412

f. Fence:
https://freesound.org/people/sit_walk/sounds/618083/
https://freesound.org/people/MathewHenry/sounds/700685/

2) Player & AI Player:
a.Characters
https://assetstore.unity.com/packages/3d/characters/humanoids/funny-characters-low-poly-asset-pack-by-ithappy-242892#content

b.Animations - Movements
https://assetstore.unity.com/packages/3d/animations/free-32-rpg-animations-215058
https://assetstore.unity.com/packages/3d/animations/basic-motions-free-154271

c.Animations - Throwing(Attack)
https://assetstore.unity.com/packages/3d/animations/throwing-animations-157745


3) Audio Resource: 
a.Player shooting sound: https://assetstore.unity.com/packages/audio/sound-fx/shooting-sound-177096

b.Ocean Waves:
https://freesound.org/people/Profispiesser/sounds/550915/

c.Button sound:
https://assetstore.unity.com/packages/audio/sound-fx/ui-sound-effects-collection-pack-2-buttons-27803

d.CasualThemes sound
https://unity-assetstorev2-prd.storage.googleapis.com/20230807/e22d9ea4-1702-4be3-8ab7-b5f9233bcdc4/CasualThemes.wav

e.Stone block moving sound:
https://assetstore.unity.com/packages/audio/sound-fx/free-cinematic-sound-effects-224972 (Gregor Quendel - Designed Rocks - Sequences 02)

f.Stone block collision sound:
https://assetstore.unity.com/packages/audio/sound-fx/regular-impact-sounds-sound-effects-278024 (ImpactSounds - Impact_Big_Heavy_01 - SFX-impact-big-heavy-02_wav.wav)

g.Footstep & Jump Sounds
https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879#content


4)Others
Font:
https://fonts.google.com/specimen/Matemasie








