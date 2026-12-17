# Last Light

## Team Members

[Joshua Antonio-Rodriguez](https://github.com/JoshR011), [Jacob Krinsky](https://github.com/krin-j), [Qingzhe Song](https://github.com/Qingzhe-Song)

## Game Summary

*Last Light* is a first-person survival-horror shooter set across a dark outdoor zone and an abandoned warehouse. The player must explore the map, fight enemies, and complete three puzzles to collect the objects needed to unlock the warehouse. Limited visibility and scarce supplies make every encounter dangerous, while fast movement gives the player the tools to survive.

The warehouse contains the final boss and an optional generator. Restoring power makes the battle easier by illuminating the arena, but a player who reaches the warehouse without activating the generator can still attempt the fight in darkness. Defeating the boss completes the game's main objective and permanently unlocks the warehouse as a safe point.

## Backstory

The protagonist is a reporter investigating a scientist's attempts to reanimate the dead and the disappearance of other reporters who followed the same story. Their investigation leads to the warehouse, where they are captured and confined in a small room on the property. They wake up surrounded by zombies, and a voice over the intercom warns that they should have stopped investigating. The voice claims to be watching from inside the warehouse.

The warehouse is the center of the reanimation operation and contains the research, evidence of the missing reporters, and the source of the threat. Reaching it gives the protagonist a chance to confront the operation and stop the experiments. Newspaper clippings around the map reveal the scientist's work, missing reporters, and monster sightings at the rural testing ground.

## Genres

* First-person shooter
* Survival horror
* Puzzle

## Inspiration

### Left 4 Dead

*Left 4 Dead* is a major influence on the game's survival-horror atmosphere and objective-based exploration. Its dark environments, constant enemy pressure, and emphasis on moving through dangerous spaces inspire the tension we want to create in *Last Light*. Our game will build on these ideas by asking the player to explore hostile areas, locate resources, and search for puzzle components while remaining vulnerable to nearby enemies.

<img src="https://www.co-optimus.com/images/upload/image/l4d_horde_hallway.jpg" alt="Left 4 Dead gameplay inspiration" width="500"/>

[Left 4 Dead Steam Page](https://store.steampowered.com/app/500/Left_4_Dead/)

### Lethal Company

*Lethal Company* is the main inspiration for the flashlight system and the tension created by limited visibility. Its handheld flashlight makes light feel like a valuable tool while the player explores dark, unfamiliar environments. *Last Light* will adapt this idea by giving the flashlight limited battery power and placing replacement batteries throughout the map. The player must decide when light is worth consuming, making the flashlight an important resource rather than only a visual effect.

<img src="https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/1966720/ss_08fa3ef83b6eb70313119096f82285fa411f02e5.1920x1080.jpg?t=1775380053" alt="Lethal Company flashlight inspiration" width="500"/>

[Lethal Company Steam Page](https://store.steampowered.com/app/1966720/Lethal_Company/)

### Quake III Arena

*Quake III Arena* is the main inspiration for the game's fast movement, hip-fire combat, and map design. Its arenas use vertical spaces, open combat areas, and interconnected paths to keep players moving and create multiple ways to approach an encounter. *Last Light* will adapt these ideas to the outdoor zone and warehouse, giving the player room to walk, slide, and dash while repositioning during combat. Most weapons will be designed for hip-fire instead of aiming down sights, while movement-based crosshair bloom will provide an accuracy tradeoff at high speeds. The screenshot below represents the visual direction for the map's industrial, arena-like spaces.

<img src="https://shared.fastly.steamstatic.com/store_item_assets/steam/apps/2200/0000000283.1920x1080.jpg?t=1782164859" alt="Quake III Arena map design inspiration" width="500"/>

[Quake III Arena Steam Page](https://store.steampowered.com/app/2200/Quake_III_Arena/)

## Gameplay

* The player starts in an outdoor clearing with a tutorial note. The four dock houses, farmhouse, and barn contain readable notes about a missing reporter and the warehouse experiments.
* Collect both gems, then hold E at the warehouse entrance to enter the arena. The world map marks four search areas for the keypad clues.
  * **Red gem.** Find the four paper clues and use them to open the keypad-locked building.
  * **Blue gem.** Cross the lake on the parkour route, using fixed landings, narrow beams, and moving platforms to reach the smaller island.
* Break crates to find weapons, ammo, flashlight batteries, and healing potions. One crate contains the fuse for the optional warehouse generator. Until you find it, breaking other crates briefly shows the direction of the fuse crate. Powering the generator lights the arena for the final fight.
* Walking and shooting can attract zombies. Crouch-walking lets the player move quietly. Combat starts with a pistol, and the player can collect an automatic rifle and a burst-fire SMG. Each weapon has separate magazine and reserve ammo, and the crosshair expands when firing.
* The flashlight drains its battery while on. Use batteries to recharge it and healing potions to restore health. The HUD tracks health, remaining lives, ammo, flashlight charge, and quest items. The compass and world map help with navigation.
* The player starts with three lives. Each death costs a life and clears the hotbar and backpack. Respawning restores health and returns the player to dry ground inside the main island's walls with the pistol, 12 rounds loaded, and 36 in reserve. Defeat the warehouse boss to win.

**Controls**

* Use WASD to move, the mouse to look, Space to jump, C to toggle crouch, Left Ctrl to slide or change stance, and Left Shift to dash.
* Left-click to shoot, press R to reload, and press F to toggle the flashlight. Use 1–6 to select a hotbar slot.
* Press E to collect loot or read a nearby note. Walk over the fuse to pick it up. Hold E to use doors or start the generator once you have the fuse.
* Press Tab to open the inventory, M to open the world map, or P to open the pause menu. Each pauses gameplay.

**Graphics**

* First-person perspective with low-poly visuals inspired by classic shooters.
* A dark, low-visibility environment in which the flashlight and weapon fire provide important sources of light.
* Strong lighting contrast between the unpowered warehouse and the illuminated arena after the generator is activated.

## Development Plan

### Project Checkpoint 1-2: Basic Mechanics and Scripting (Ch 5-9)

* ~~Implement one weapon (think of list of others; three total).~~
* ~~One item: e.g., health buff (think of list of others; three total).~~
* ~~Puzzle solving framework + one puzzle (think of others; three total).~~
* ~~Start with fixed distance chasing of enemies (save sound-based chase mechanic for later).~~
* ~~Focus on jumping mechanic for next deliverable (think about other movement types for later deliverables).~~
* ~~Design a basic layout of the map (doesn't need to be implemented yet).~~
* ~~Postpone flashlight smoke/visibility aspects until later.~~
* ~~Flesh out back story: why is the protagonist here? Why is the warehouse important?~~

### Additions

* We connected the enemy's health event to a method that removes the enemy when its health reaches zero, allowing the weapon and health systems to work together.
* We added collision layers so projectiles can hit enemies and scenery while ignoring the player and held weapon.

### Project Part 2: 3D Scenes and Models (Ch 3+4, 10)

* ~~Integrate enemy AI into the new enemy model (test sight-based chasing, obstacle navigation, and stopping distance).~~
* ~~Add a player character model.~~
* ~~Refine walking and jumping (improve ground detection and consistent jumps and landings).~~
* ~~Add dashing.~~
* ~~Implement AR and Burst SMG.~~
* ~~Build the overall outside terrain.~~
* ~~Create and texture a crate model (connect to the existing crate puzzle and hints).~~
* ~~Implement the keypad puzzle with code entry and a warehouse.~~
* ~~Create a health-pickup model (connect to the existing healing trigger).~~
* ~~Add a gun inventory (track guns and allow weapon switching).~~

### Project Part 3: Visual Effects

* ~~Add fog effects (reduce visibility and build the horror atmosphere).~~
* ~~Reduce player visiblity.~~
* ~~Improve crate effects (add visual feedback when crates break).~~
* ~~Add more houses around the map.~~
* ~~Spread clues around the map for the keypad puzzle.~~
* ~~Make weapons drop from crates (allow the player to collect them).~~
* ~~Add a flashlight (help the player explore dark areas).~~
* ~~Make zombie damage the player when close.~~
* ~~Add hit effect when shooting enemies.~~
* ~~Add bullet effect when shooting.~~
* ~~Make the keypad bigger so its colliders are easy to hit.~~
* ~~Add crouch and slide.~~
* ~~Add healing effect.~~
* ~~Add effect when taking damage.~~

### Project Checkpoint 3-4: Sound, UI, and Animation

* ~~Implement an inventory UI that displays collected weapons and highlights the equipped weapon.~~
* ~~Add a health UI that clearly shows the player's current health and updates when taking damage or healing.~~
* ~~Add cooldown indicators so the player can see when movement abilities are ready to use again.~~
* ~~Add an ammunition UI to display the remaining bullet count for the equipped weapon.~~
* ~~Add footstep sounds that match the player's walking pace.~~
* ~~Add crate-breaking sounds to reinforce the impact of destroying crates.~~
* ~~Add zombie sounds to make nearby enemies easier to hear and build tension during encounters.~~
* ~~Add shooting sounds for each weapon to give combat clear, distinct audio feedback.~~
* ~~Add a healing sound that plays when a health pickup successfully restores health.~~
* ~~Add zombie animations for movement and attacks to make enemy encounters feel more lifelike.~~
* ~~Add a player walking animation that matches movement speed for smoother, more natural motion.~~
* ~~Change fog setting so sky is visible.~~
* ~~Update flashlight README to be more detailed on implementation.~~
* ~~Document the crouch and slide input fix and the standing-clearance layer mask.~~
* ~~Add a minimap or compass for player to better navigate.~~
* ~~Place zombies throughout the map and periodically spawn more near the player.~~
* ~~Add battery and battery UI.~~
* ~~Add flashlight sound.~~
* ~~Add door sounds and UI.~~
* ~~Finish adding interiors to buildings.~~
* ~~Added background music.~~
* ~~Add a dynamic crosshair that spreads when firing.~~

### Project Part 4: Finishing Touches

* ~~Add a dashing animation that emphasizes the burst of speed and gives clear feedback when dashing along with sfx.~~
* ~~Add weapon reload sound.~~
* ~~Decorate the map with crates and zombies.~~
* ~~Add a death screen for when the player dies.~~
* ~~Create a tutorial scene.~~
* ~~Add a menu.~~
* ~~Add a generator that powers the warehouse lights.~~
* ~~Add the final boss encounter.~~
* ~~Add reload animation.~~
* ~~Change crate puzzle to complement generator.~~
* ~~Add parkour puzzle.~~
* ~~Add sound based detection for zombie.~~

### Final Project Submission

* ~~Added the map.~~
* ~~Refined the story.~~
* ~~Added an ammo system.~~
* ~~Made the game pause while the inventory is open.~~
* ~~Polished the main menu.~~

## Development

### Project Checkpoint 1-2:

Our work for this deliverable consists of these main components:

* Basic Combat and Puzzle Function (pistol shooting, damage, enemy removal, crate search, and puzzle hints)
* First Person Movement and World Interaction (free look, walking, jumping, health pickups, enemy chasing, map layout, and backstory)

#### Basic Combat and Puzzle Function

**Weapon: Pistol**

The pistol is held under the player's first-person camera so it follows the player's view. Pressing the left mouse button creates a bullet at the assigned Bullet Spawn transform. `PistolWeapon.cs` launches the bullet forward using its Rigidbody and removes it after its lifetime expires if it has not already hit something.

`ContactDamager.cs` handles projectile hits. Each bullet removes 25 health from an object with a `Life` component, then destroys itself. Enemies start with 100 health, so four successful hits reduce their health to zero. The enemy's `On Break` event calls `Life.DestroyObject()` to remove the enemy and its children. The PlayerBullet and Weapon layers prevent bullets from hitting the held pistol or player.

The pistol is the first implemented weapon. An automatic rifle (AR) and a burst-fire SMG are the two additional weapons, bringing the weapon lineup to three.

<a href="https://imgur.com/a/UeTCRna"><img src="https://i.imgur.com/UHfacnR.png" alt="Pistol in the player's view, shooting, and enemy removal" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>


**Puzzle Framework: Crate Search**

The puzzle framework uses a shared manager, breakable objects, and health-based events. `CrateManager.cs` gathers the active crates and selects the correct crate when one has not already been assigned. Each crate connects its `Life.On Break` event to the puzzle response in `Crate.cs`.

Breaking an incorrect crate creates a temporary hint line pointing from that crate toward the correct one. The incorrect crate disappears, and the hint remains for four seconds. Breaking the correct crate reports that the player has found the right crate. This provides the first puzzle's search, feedback, and success behavior, which can support the later warehouse-access objective.

The crate search is the first implemented puzzle. The two additional puzzles are a keypad whose access code is assembled from clues around the map and a parkour course that requires jumping between platforms without falling, for three total.

<a href="https://imgur.com/a/F435G1l"><img src="https://i.imgur.com/KIsWkVE.png" alt="Crate puzzle, hint pointing toward the correct crate, and success message" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

<a href="https://imgur.com/a/6fqxAd6"><img src="https://i.imgur.com/W74xaq8.png" alt="Crate puzzle, hint pointing toward the correct crate, and success message" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>


#### First Person Movement and World Interaction

**Movement: Walking and Jumping**

`PlayerMovement.cs` handles movement, mouse look, and jumping through Unity's Input System. Movement applies force relative to the player's orientation, horizontal mouse input turns the body, and vertical input rotates the camera. The camera's vertical angle is limited to prevent it from turning completely upside down.

The player uses a non-kinematic Rigidbody with gravity enabled. Pressing Space applies an upward impulse while the collision-based grounded flag is set. Walking, looking, and jumping establish the movement foundation for this checkpoint; sprinting, sliding, and dashing are planned for later deliverables.

**Item: Full-Health Pickup**

The player has a `Life` component with 100 starting health. Health pickups use a trigger collider and `HealCollision.cs` to detect an object tagged `Player`. When the player is below full health, touching the pickup restores health to 100 and consumes the pickup. At full health, the pickup remains available. Full restoration is the intended behavior for this item. A temporary weapon-damage buff and a life-steal perk that restores health through combat are planned as the two additional items, for three total.

<a href="https://imgur.com/a/rrU8V1P"><img src="https://i.imgur.com/1mPRkdR.png" alt="Player health before and after collecting a health pickup" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>


**Enemies: Fixed-Distance Chasing**

Enemies use `Sight.cs` to search for the player within a fixed range and viewing angle. An obstacle check prevents detection through objects on the obstacle layers. `EnemyFSM.cs` switches between stopping and moving toward the detected player using a NavMeshAgent. The current settings use a detection distance of 10 units, a viewing angle of 60 degrees from forward, and a stopping distance of 1.5 units. Enemies stop when they lose sight of the player or get close enough. Sound-based chasing, including a larger noise radius while sprinting, is planned for a later deliverable.

<a href="https://imgur.com/a/VaYWcuT"><img src="https://i.imgur.com/G41b7C4.png" alt="Enemy detection, chasing, and stopping behavior" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>


**Map: Basic Layout Design**

The map design centers on an outdoor exploration zone leading to the locked warehouse. The outdoor zone provides routes between enemy encounters, health pickups, and the three planned puzzle areas. The warehouse contains the generator and final boss arena, making it both the destination of the outdoor objectives and the center of the story.

For this checkpoint, the layout is a design deliverable; the complete environment does not need to be implemented yet. The current prototype provides a space for testing the core mechanics before they are placed into the finished map.

<a href="https://imgur.com/a/Yo69G7V"><img src="https://i.imgur.com/Hq10rMr.png" alt="Map layout showing the starting area, routes, puzzles, warehouse entrance, generator, and boss arena" width="650" /></a>

**Story: Protagonist and Warehouse Backstory**

See the [Backstory](#backstory) above for the protagonist's background and the warehouse's importance.

**Deferred Features: Flashlight, Smoke, and Visibility**

The flashlight, battery pickups, smoke, and limited-visibility effects are postponed until later deliverables. The generator, final boss encounter, warehouse safe-point behavior, player damage and death behavior, and health, crosshair, and flashlight-battery interface are also planned for later development.

#### Running Instructions

Open the project in Unity, load `Assets/Scenes/Main.unity`, enter Play mode, and click the Game view to give it input focus.

Use WASD to move, the mouse to look, Space to jump, and the left mouse button to fire. Shoot crates to test the puzzle hints and shoot enemies to test damage and removal.

To demonstrate healing, lower the player's `Life` amount below 100 in the Inspector during Play mode, then touch a health pickup.

### Project Part 2: 3D Scenes and Models

**Enemy AI: Sight-Based Chasing**

The enemy AI was already implemented in the previous iteration. For this iteration, we transferred the existing detection and chasing behavior to a 3D enemy model using the `Zombie` prefab.

The map now includes multiple instances of the `Zombie` prefab. Each zombie has an AI child containing `Sight.cs` and `EnemyFSM.cs`, while a NavMeshAgent on the parent controls movement across the baked navigation mesh.

`Sight.cs` checks for the player within 10 units and a viewing cone extending 60 degrees to either side of the enemy's forward direction. It searches the Player layer and checks for obstacles on the Default layer between the sensor and the player's collider center. The player must be within range, inside the viewing cone, and unobstructed for the enemy to detect them.

`EnemyFSM.cs` switches between `Stop` and `MoveToPlayer`. When the player is visible and more than 1.5 units away, the enemy updates its navigation destination to follow the player's current position. The NavMeshAgent handles pathfinding along walkable routes at a configured speed of 3.5 units per second. The enemy stops when the player is close enough or leaves its line of sight, and resumes chasing when the player is visible and outside the stopping distance again.

<a href="https://ibb.co/39GQPgVR"><img src="https://i.ibb.co/fzBLTjZD/image.png" alt="Zombies detecting and chasing the player in the map" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [3D Characters Zombie City Streets Lowpoly Pack - Lite](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-characters-zombie-city-streets-lowpoly-pack-lite-277409) by CatBorg Studio, used for the zombie enemy model.

**Player Model: Character and Current Pose**

For this iteration, we added a 3D player character model from the Low Poly Character Pack and are using it as the player's body in the game.

Player animations have not been set up yet, so the character's arms and hands currently remain in a T-pose. For now, the gun is positioned in front of the player at the center of the first-person view. This is a temporary setup while animations and the weapon-holding pose are unfinished.

<a href="https://ibb.co/DH9pFt19"><img src="https://i.ibb.co/0RCtLcnC/image.png" alt="Player model showing the T-posed arms and hands and the gun centered in the first-person view" width="650" /></a>

Asset credit: [Low Poly Character Pack](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-pack-357288) by Floreswa, used for the player character model.

**Movement: Refined Walking and Jumping**

For this iteration, we refined `PlayerMovement.cs` so walking, turning, jumping, and landing work more consistently with the player's Rigidbody. WASD movement follows the player's facing direction, while mouse input turns the body horizontally and tilts the first-person camera vertically. Physics movement and body rotation run in `FixedUpdate`, and jump presses are retained until the next physics step so an input is not lost between frames. The Rigidbody's rotation is constrained so collisions cannot tip the player over.

Ground detection now tracks collision contacts beneath the player's collider and requires an upward-facing surface. Trigger pickups do not generate these contacts, and steep walls fail the surface-normal check, preventing either from being treated as ground. Jump buffering retains a press briefly before landing, while coyote time allows a jump briefly after walking off an edge. Each jump consumes both timing windows, and lingering launch contacts cannot immediately enable another jump. Before applying the upward impulse, the script resets vertical velocity so falling or moving along a slope does not weaken the jump.

We also reduced the jump impulse from 10 to 5 and removed vertical Rigidbody drag to reduce the floating feeling. Gravity remains at 9.81 units per second squared, while separate horizontal drag slows walking and dash momentum without slowing the fall. This gives the player a shorter jump with a more natural descent and landing.

**Movement: Dash**

For this iteration, we added `PlayerDash.cs` and a `Dash` action bound to Left Shift. Pressing the dash button requests a single impulse during the next physics step. The dash follows the direction of the player's movement input relative to the player's orientation. If no movement key is held, the player dashes straight forward. Diagonal input is normalized so a diagonal dash is not stronger than a forward or sideways dash.

The dash does not require the player to be grounded, allowing it to be used during a jump to cross gaps or reposition in combat. The current settings use an impulse of 15 and a one-second cooldown. The impulse adds to the player's existing momentum, while its horizontal direction allows gravity to continue controlling the jump and fall. Another dash becomes available after the cooldown, including while the player is still airborne.

<a href="Recordings/Dashing.mp4">Watch the dash demonstration (video)</a>

**Additional Weapons: Automatic Rifle and Burst SMG**

For this iteration, we added an automatic rifle (AR) and a burst-fire SMG alongside the existing pistol, completing the three-weapon lineup. Each weapon has a first-person model and its own Bullet Spawn transform, allowing the projectile to originate from the weapon's muzzle. These additions provide three firing patterns for the gun inventory.

The rifle uses `AutomaticWeapon.cs` to fire continuously while the left mouse button is held. Its current fire rate is 10 shots per second, with the time of the next allowed shot tracked so firing does not depend on how many frames are rendered. The SMG uses `BurstWeapon.cs` to fire three projectiles per mouse press, with 0.08 seconds between shots and a 0.3-second cooldown after the burst. A new burst cannot begin while the current burst is firing or cooling down.

Both weapons reuse the bullet prefab, Rigidbody launch, and `ContactDamager.cs` damage system from the pistol. Each projectile currently deals 25 damage and is removed on contact or after its three-second lifetime. The weapon models and firing scripts are connected to the inventory so switching weapons changes both the visible gun and its firing behavior.

<a href="https://ibb.co/GvTF54zX"><img src="https://i.ibb.co/SXrJ34F2/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>
<a href="https://ibb.co/zVKhLNqB"><img src="https://i.ibb.co/YBv7KbH1/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>
<a href="https://ibb.co/Y42XzVYb"><img src="https://i.ibb.co/dsBtdH17/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [Low Poly Character Series 1 SWAT](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-series-1-swat-404966) by CASTLE BRAVO, used for the pistol, AR, and SMG models.

**Map: Outdoor Terrain and Environment**

For this iteration, we developed the outdoor environment in `Assets/Scenes/Map.unity`, expanding the earlier layout design into a 3D scene. The environment includes forest ground, dirt paths and clearings, mountain surfaces, trees, and a perimeter boundary wall. Earth, moss, and exposed-stone surfaces give the terrain visual variety, while vegetation and other scenery establish the outdoor setting around the warehouse.

The map also includes the warehouse and its loading and storage areas, providing a destination for exploration. Ground and scenery collision support movement through the environment, and baked navigation data provides walkable routes for the enemies. Crates, health pickups, and zombies are placed in the scene so the existing mechanics can be used within the larger environment. Further houses, keypad clues, and visibility effects remain part of the later development plan.

<a href="https://ibb.co/r2pghrG0"><img src="https://i.ibb.co/QvHZVwFQ/image.png" alt="Outdoor map overview and player-level view showing the terrain, paths, forest, and warehouse approach" width="650" /></a>

Asset credits for the environment models and their accompanying textures:

* [Low-Poly Simple Nature Pack](https://assetstore.unity.com/packages/3d/environments/landscapes/low-poly-simple-nature-pack-162153) by JustCreate, used for trees, bushes, grass, stumps, and rocks.
* [Low Poly Nature - FREE Vegetation](https://assetstore.unity.com/packages/3d/vegetation/low-poly-nature-free-vegetation-134006) by Elcanetay, used for additional vegetation.
* [Poly_Low_Trees_Pack_FREE](https://assetstore.unity.com/packages/3d/vegetation/trees/poly-low-trees-pack-free-204089) by DinV Studio, used for fir trees, dead trees, and their color texture.
* [Low Poly Storage Pack](https://assetstore.unity.com/packages/3d/environments/urban/low-poly-storage-pack-101732) by Broken Vector, used for storage crates, barrels, pallets, and racks.
* [Low-poly Industrial Pack](https://assetstore.unity.com/packages/3d/props/low-poly-industrial-pack-397642) by Donthrukat, used for industrial scenery and its texture atlas.
* [Wooden House - Free - Low Poly](https://assetstore.unity.com/packages/3d/environments/wooden-house-free-low-poly-270889) by Acronym, used for the wooden house model and texture.

**Crate Model: Wooden Crates**

The crate-search puzzle was already implemented in the previous iteration. For this iteration, we connected the existing puzzle behavior to the imported `Wooden Crate` prefab from the Low Poly Wooden Crate asset pack. Multiple instances of the textured wooden model are placed in the map, giving the puzzle objects a recognizable appearance in the environment.

The prefab uses a wood-textured material and two levels of detail, allowing Unity to display a simpler mesh when the crate appears smaller on screen. A convex MeshCollider provides collision for the crate's shape, while a Rigidbody with gravity enabled lets it respond to physics. The `Life` and `Crate` components are attached to the same root object so projectile hits can damage the crate and trigger its puzzle response.

Each crate starts with 50 health. When its health reaches zero, `Crate.cs` checks whether it is the winning crate selected by `CrateManager.cs`. Breaking an incorrect crate creates a hint pointing toward the winning crate for four seconds, while breaking the winning crate prints a success message. The broken crate is then removed from the scene.

<a href="https://ibb.co/xqQ47MdR"><img src="https://i.ibb.co/LdfGZCH2/image.png" alt="Wooden crate model in the map and its directional hint when broken" width="650" /></a>
<a href="https://ibb.co/hFfzqh6k"><img src="https://i.ibb.co/s9HYBkfh/image.png" alt="Wooden crate model in the map and its directional hint when broken" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [Low Poly Wooden Crate](https://assetstore.unity.com/packages/3d/props/industrial/low-poly-wooden-crate-308305) by Aegis, used for the wooden crate model and textures.

**Puzzle: Keypad and Warehouse Access**

For this iteration, we added an interactive keypad to the `Warehouse` prefab and connected it to the entrance door. The keypad uses the imported Keypad FREE asset, giving the player a physical panel for entering the access code.

`KeypadInteractionFPV.cs` detects left-clicks on the keypad's buttons, while `KeypadButton.cs` animates each press and sends its value to `Keypad.cs`. The entered digits appear on the display, and pressing the keypad's Enter button checks the combination. An incorrect code produces a red display, a denied message, and a sound before clearing the input for another attempt. A correct code produces a green display, a granted message, and a confirmation sound.

The keypad's access-granted event calls `CabinDoor.OpenDoor()` on the warehouse door. The script rotates the door and its collider together through 90 degrees, opening the entrance and keeping it open after access is granted.

At this stage, the clues for the keypad code had not been spread across the map yet. We planned to place them once the map was more fleshed out so we could choose better hiding spots and make finding the clues part of exploring the environment. Their placement is covered in Project Part 3 below.

Clicking the keypad buttons can be difficult right now because we have not added a crosshair yet. We have not covered the UI portion of the course, so the crosshair is planned for a later iteration.

<a href="https://ibb.co/bjYPrBsK"><img src="https://i.ibb.co/LDB8CtxZ/image.png" alt="Keypad beside the warehouse entrance and the door opening after the correct code is entered" width="650" /></a>
<a href="https://ibb.co/93YLnfCj"><img src="https://i.ibb.co/x850hcRQ/image.png" alt="Keypad beside the warehouse entrance and the door opening after the correct code is entered" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credits: [Cabin Environment](https://assetstore.unity.com/packages/3d/environments/cabin-environment-98014) by Gregory Seguru, used for the warehouse building and entrance door; [Keypad FREE](https://assetstore.unity.com/packages/3d/props/electronics/keypad-free-262151) by Navarone, used for the interactive keypad puzzle.

**Health-Pickup Model: Pill Bottle**

For this iteration, we connected the existing healing behavior to a recognizable 3D pickup using the imported `PillBottle` model from the HouseholdItems asset pack. The `Heal` prefab reuses the model and its material, adjusts its scale, and adds a BoxCollider configured as a trigger. This lets the player collect the item by touching it without the pickup acting as a solid obstacle.

`HealCollision.cs` checks that the entering object is tagged `Player` and has a `Life` component. The current prefab restores 20 health, capped at 100. For example, a player at 90 health receives only the remaining 10 health. The pickup is consumed after a successful heal, but remains available when the player is already at full health. This connects the new model to the healing trigger while keeping the health amount configurable in the Inspector.

<a href="https://ibb.co/bjX7Ystb"><img src="https://i.ibb.co/p6dnNfqh/image.png" alt="Pill-bottle health pickup in the map and Inspector views showing the player's health before and after collecting it" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [Low Poly Basic Items Pack - Household Items](https://assetstore.unity.com/packages/3d/props/low-poly-basic-items-pack-household-items-249507) by Kabungus, used for the pill-bottle health-pickup model and its color-palette texture.

**Gun Inventory: Weapon Switching**

For this iteration, we added a slot-based gun inventory using `InventoryManager.cs`. The script builds its inventory from the direct children of the Inventory Manager object, including inactive weapons. Their order in the Hierarchy determines their slot order. At startup, it disables all inventory items and activates the selected starting weapon, which defaults to the first slot.

The slot order is deliberately dynamic: weapons are assigned by their position in the inventory rather than permanently tied to a specific slot number. This design allows us to add a UI in a future iteration where the player can move weapons between slots and rearrange their inventory. For now, the starting order is set through the Hierarchy; rearranging weapons through a UI is planned for later.

The player can press 1, 2, or 3 to select a weapon slot through the `Slot1`, `Slot2`, and `Slot3` input actions. When switching to an available slot, the inventory disables the previous weapon and activates the new one. This keeps one weapon equipped at a time. Selecting an empty slot or pressing the number for the currently equipped weapon leaves the selection unchanged.

At the Part 2 checkpoint, the inventory used weapons assigned in the Hierarchy at the start of the scene. Part 3 extends this system with crate drops and collection: the current player starts with only the pistol and adds the other weapons to slots in collection order.

<a href="Recordings/Switching%20Guns.mp4">Watch the gun inventory demonstration (video)</a>

**Instructions for Testing the Project**

All Part 2 features can be tested in `Assets/Scenes/Map.unity`. Open the scene in Unity, enter Play mode, and click the Game view to give it input focus. Use WASD to move, the mouse to look, Space to jump, and the left mouse button to shoot.

* **Keypad and warehouse door:** From the spawn area, the warehouse with the keypad is behind and to the right of the main warehouse. Click the keypad buttons to enter the access code `5567`, then press the keypad's Enter button to open the door.
* **Guns and inventory:** In the current project, the player starts with only the pistol. Shoot crates and press E near dropped weapons to collect the AR and Burst SMG. Use the numbered hotbar keys to switch between weapons and test their firing behavior.
* **Healing:** During Play mode, lower Current Health on the player's `Life` component to 50 in the Inspector. Break crates to find a healing potion, then press E near the drop. Open the inventory with Tab and click the potion in the hotbar, or drag it into the inventory grid and double-click it. Health should rise to 70.
* **Crate puzzle:** Shoot the crate in front of the player to break it and test the puzzle. Breaking an incorrect crate creates a temporary hint pointing toward the correct crate. Breaking the correct crate prints `You found the right crate!` in Unity's Console.
* **Dashing:** Press Left Shift to dash. Try it while moving and while jumping to test both ground and midair dashes.

### Project Part 3: Visual Effects

For this iteration, we expanded the map with farm buildings and dock houses with separate interiors, added environmental and combat effects, and updated weapon collection and movement. We also added shared damage and healing feedback to make changes in health easier to see. The completed features below follow the order of the crossed-out items in the Part 3 development plan.

**Environment: Fog Effects**

For this iteration, we enabled dense, blue-gray fog in `Assets/Scenes/Map.unity` to reduce visibility across the outdoor environment. The scene uses exponential-squared fog with a density of 0.1, causing distant objects to disappear into the mist more quickly than nearby objects. This makes it harder to see enemies and landmarks from far away and supports the game's horror atmosphere.

We also added `FlashlightFogRendererFeature.cs` and `Flashlight Fog.shader` to make the fog respond to the player's flashlight. The renderer uses scene depth to calculate distance fog and reduces its density within the flashlight's cone. Distant scenery blends into the sky background, helping prevent tree and building silhouettes from remaining visible through the fog.

<!-- Replace the src below with a screenshot showing nearby scenery and distant objects fading into fog. -->
<img src="https://i.ibb.co/ZzJc50sN/image.png" alt="Image placeholder: outdoor scenery and distant objects fading into the blue-gray fog" width="650" />

**Environment: Reduced Player Visibility**

For this iteration, we changed the environment's visual presentation so the player cannot clearly see the entire map at once. The scene uses the `Horror Moonless Sky` material, with a reduced exposure of 0.4 and a dark, cool tint. Combined with the fog, this gives the outdoor area a darker appearance and makes distant routes and threats harder to identify.

The flashlight provides a clearer view in the direction the player is looking, while the surrounding environment remains obscured. This encourages the player to explore nearby areas and aim the light toward possible paths or enemies instead of relying on a clear view across the map.

<!-- Replace the src below with a screenshot showing the dark environment outside the flashlight beam. -->
<img src="https://i.ibb.co/NnNm8gDr/image.png" alt="Image placeholder: dark outdoor environment showing the player's limited visibility beyond the flashlight beam" width="650" />

<img src="https://i.ibb.co/ZzNBFZfR/image.png" alt="Image placeholder: outdoor scenery and distant objects fading into the blue-gray fog" width="650" />

Asset credit: [Fantasy Skybox FREE](https://assetstore.unity.com/packages/2d/textures-materials/sky/fantasy-skybox-free-18353) by Render Knight, used for the moonless night sky texture in the customized `Horror Moonless Sky` material.

**Crates: Break Effects**

For this iteration, we added a break effect so destroying a crate produces visible feedback instead of only removing the model. `Crate.cs` listens to the crate's `Life.onBreak` event and creates the assigned `Crate Explosion` effect at the crate's collider center. The effect is separate from the crate, allowing its particles and rubble to remain visible after the broken crate disappears.

The crate prefab scales the effect to fit the model and allows it to remain for 20 seconds before cleanup. The same break response also handles weapon drops and the existing puzzle result: an incorrect crate produces a four-second directional hint, while the winning crate completes the search. A guard prevents repeated health events from creating multiple break effects or drops for one crate.

<a href="Recordings/Crate%20Breaking.mp4">Watch the crate breaking demonstration (video)</a>

Asset credits: [Simple FX - Cartoon Particles](https://assetstore.unity.com/packages/vfx/particles/simple-fx-cartoon-particles-67834) by Synty Studios, used for the explosion and rubble effect adapted into `Crate Explosion`; [Low Poly Wooden Crate](https://assetstore.unity.com/packages/3d/props/industrial/low-poly-wooden-crate-308305) by Aegis, used for the breakable crate model and textures.

**Environment: More Houses Around the Map**

For this iteration, we added a farmhouse and surrounding farm buildings to `Assets/Scenes/Map.unity`, expanding the outdoor environment with another recognizable area to explore. We also added four waterfront dock houses to give the map more buildings and destinations along the water.

Each dock house connects to a separate interior scene: `HouseOne.unity`, `HouseTwo.unity`, `HouseThree.unity`, and `HouseFour.unity`. `HoldDoorInteraction.cs` lets the player enter by holding E for two seconds within two units of the entrance. Inside, the player releases E and holds it again near the door to return outside. The farmhouse and other farm buildings are part of the outdoor scene; the hold-E scene transitions are connected to the dock houses.

`DockHouseTravel.cs` loads the selected interior additively, temporarily disables the outdoor scene's active world objects, and moves the existing player to the interior's `EntranceSpawn`. This preserves the player's health and inventory along with the outdoor scene's state. Leaving restores the outdoor objects, returns the player to their previous position and rotation, and unloads the interior.

<!-- Replace the src below with a screenshot showing the added farmhouse and surrounding farm buildings. -->
<img src="https://i.ibb.co/MxNPNwwJ/image.png" alt="Image placeholder: added farmhouse and surrounding farm buildings in the outdoor map" width="650" />

<a href="Recordings/Room%20Changing.mp4">Watch the dock-house room changing demonstration (video)</a>

Asset credit: [Low-Poly Farm Pack](https://assetstore.unity.com/packages/3d/props/low-poly-farm-pack-395940) by Aletheia, used for the farmhouse and surrounding farm buildings added to the outdoor map.

**Puzzle: Keypad Clues Around the Map**

For this iteration, we spread four paper clues around `Assets/Scenes/Map.unity` to make finding the warehouse's keypad code part of exploring the environment. Each clue uses the `PosterNote` prefab, with a paper surface and TextMesh Pro text that the player can read in the world. The notes are placed at different locations around the map so the player must search for the information before returning to the keypad.

Each note reveals one digit in its position within the four-digit code: `5 0 0 0`, `0 5 0 0`, `0 0 6 0`, and `0 0 0 7`. Combining the revealed digits gives `5567`. The player reads the notes directly and enters the completed code using the existing keypad buttons, connecting exploration to opening the warehouse door.

<!-- Replace the src below with a screenshot showing a paper clue and its code fragment in the map. -->
<img src="https://i.ibb.co/twmZT52T/image.png" alt="Image placeholder: paper clue placed around the map showing one digit of the warehouse keypad code" width="650" />
<img src="https://i.ibb.co/KCdJw3K/image.png" alt="Image placeholder: paper clue placed around the map showing one digit of the warehouse keypad code" width="650" />
<img src="https://i.ibb.co/qYs3nW1z/image.png" alt="Image placeholder: paper clue placed around the map showing one digit of the warehouse keypad code" width="650" />
<img src="https://i.ibb.co/xKbGfgv7/image.png" alt="Image placeholder: paper clue placed around the map showing one digit of the warehouse keypad code" width="650" />

**Weapons: Crate Drops and Collection**

For this iteration, we connected the crate system to collectible weapons. When a configured crate breaks, `Crate.cs` randomly selects one of its assigned weapon pickups. The current crate prefab includes AR and Burst SMG pickups. A downward raycast finds a suitable surface beneath the crate so the dropped weapon appears just above the floor with a randomized horizontal rotation.

`WeaponPickup.cs` uses a trigger to detect the player and passes the weapon type to `InventoryManager.TryCollectWeapon()`. The player now starts with only the pistol, and collected weapons are added to the inventory in collection order. Pressing 1, 2, or 3 switches between available slots. Collecting a duplicate consumes the pickup without adding another slot or changing the equipped weapon; a successful pickup disappears from the ground.

<a href="Recordings/Weapon%20Drop.mp4">Watch the weapon drop and collection demonstration (video)</a>

Asset credit: [Low Poly Character Series 1 SWAT](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-series-1-swat-404966) by CASTLE BRAVO, used for the AR and SMG models reused as collectible weapon pickups.

**Exploration: Flashlight**

For this iteration, we added the `Player Flashlight` prefab under the first-person camera so the held model follows the player's view. `FlashlightController.cs` starts the light in its enabled state and uses the Flashlight input action, bound to F, to toggle it. Switching the flashlight also changes the bulb's emission so its visible glow matches whether the light is on.

The beam comes from a spotlight at the flashlight head and aims toward a point 12 units ahead of the camera. The current prefab uses a 35-unit range, a 48-degree outer cone, and a 32-degree inner cone. The custom fog renderer adds a visible glow and reduces fog density inside the beam to 20 percent of its normal value, helping the player inspect nearby scenery. Battery consumption and replacement batteries remain future work.

<!-- Replace the src below with a comparison showing the same area with the flashlight on and off. -->
<img src="https://i.ibb.co/qMhLCcs0/image.png" alt="Image placeholder: first-person flashlight model and a comparison of the beam switched on and off" width="650" />

<img src="https://i.ibb.co/Y7GcT8KN/image.png" alt="Image placeholder: first-person flashlight model and a comparison of the beam switched on and off" width="650" />

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [Flashlight](https://assetstore.unity.com/packages/3d/props/electronics/flashlight-18972) by RRFreelance, used for the held flashlight model and textures adapted into the `Player Flashlight` prefab.

**Enemies: Close-Range Player Damage**

For this iteration, we extended `EnemyFSM.cs` with an `Attack` state so zombies can damage the player after approaching them. The zombie still uses sight-based detection and NavMesh navigation, but now stops and attacks when a visible player is within its stopping distance, with a small tolerance for the agent's final position. The current zombie prefab uses a stopping distance of 1.7 units.

Each attack deals 10 damage through the player's `Life` component, with a one-second interval between attacks. The script checks for obstacles again at the moment of impact to prevent damage through walls, and leaving and reentering attack range does not reset the cooldown. Dead enemies and players cannot continue fighting. When the player's health reaches zero, the configured `Life.PlayerDied()` response logs `you died` and removes the player object.

<!-- Replace the src below with a screenshot showing a nearby zombie and the player's reduced health in the Inspector. -->
<img src="https://i.ibb.co/RGjDmbLq/image.png" alt="Image placeholder: zombie attacking at close range and the player's health decreasing in the Inspector" width="650" />

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [3D Characters Zombie City Streets Lowpoly Pack - Lite](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-characters-zombie-city-streets-lowpoly-pack-lite-277409) by CatBorg Studio, used for the zombie enemy model with the updated attack behavior.

**Combat: Enemy Hit Effects**

For this iteration, we added `ZombieDamageEffects.cs` to give successful shots a visible impact response. `ContactDamager.cs` checks the projectile's traveled path and reports the hit point and surface normal through `Life.TakeProjectileDamage()`. The zombie's effect script listens for this projectile-hit event and creates a blood spray just outside the struck surface, facing outward from the impact.

When a zombie's health reaches zero, its depletion event calls `ZombieDamageEffects.Explode()`. This creates a burst of chunks around the visible body's center and removes the zombie. Both effects are independent of the enemy object, so they can finish after it disappears, and they are removed after four seconds. The death effect is protected against repeated calls.

<a href="Recordings/Enemy%20Hit%20Effect.mp4">Watch the enemy hit effect demonstration (video)</a>

Asset credit: [Blood Gush](https://assetstore.unity.com/packages/vfx/particles/blood-gush-73426) by RRFreelance, used for the blood-spray and chunk particle effects adapted into `Zombie Blood Spray` and `Zombie Death Chunks`, with materials adjusted for URP.

**Combat: Bullet and Muzzle Effects**

For this iteration, we added muzzle flashes to the pistol, automatic rifle, and Burst SMG. Each firing script calls the shared `WeaponMuzzleFlash.Play()` helper when it launches a projectile. The helper creates the assigned effect at the weapon's Bullet Spawn transform and parents it to the muzzle so it follows the barrel while the player moves or aims.

The effect uses the weapon's layer and is removed after half a second, including when switching weapons hides its parent. The shared bullet prefab also has a TrailRenderer that leaves a short trail behind each projectile, making its direction of travel easier to see. Together, the muzzle flash and projectile trail provide visual feedback for single shots, automatic fire, and each shot in a burst.

<a href="Recordings/Muzzle%20Flash.mp4">Watch the muzzle flash demonstration (video)</a>

Asset credit: [War FX](https://assetstore.unity.com/packages/vfx/particles/war-fx-5669) by Jean Moreno, used for the muzzle-flash prefab and textures adapted into `Weapon Muzzle Flash`, with a custom shader and materials for URP.

**Puzzle: Larger Keypad and Button Colliders**

For this iteration, we enlarged the keypad attached to the warehouse entrance to make its buttons easier to click. The keypad instance in `Warehouse.prefab` uses a uniform local scale of 1.822. Scaling the panel also enlarges the child button colliders, giving the player's interaction ray larger targets.

The keypad keeps its existing code-entry behavior. `KeypadInteractionFPV.cs` casts a ray from the camera through the mouse position when the player clicks, and a hit on a `KeypadButton` presses that button. The larger panel improves access to the digits and Enter button while preserving the code check and warehouse-door opening response.

<!-- Replace the src below with a screenshot showing the enlarged keypad beside the warehouse door. -->
<img src="https://i.ibb.co/ymMDhDXt/image.png" alt="Image placeholder: enlarged keypad beside the warehouse entrance with its larger clickable buttons" width="650" />

Asset credits: [Keypad FREE](https://assetstore.unity.com/packages/3d/props/electronics/keypad-free-262151) by Navarone, used for the keypad model, buttons, and interaction scripts; [Cabin Environment](https://assetstore.unity.com/packages/3d/environments/cabin-environment-98014) by Gregory Seguru, used for the warehouse building and entrance door beside the enlarged keypad.

**Movement: Crouch and Slide**

For this iteration, we added `PlayerCrouchSlide.cs` to let the player crouch and slide. Pressing C toggles crouching, which halves the player's capsule collider height, keeps the feet at ground level, and smoothly lowers the camera. Crouched movement is limited to 3 units per second. Before standing, the script checks for headroom so the player stays low beneath an obstacle and stands once there is enough space.

Pressing Left Ctrl while standing on the ground and holding a movement direction starts a slide. The player immediately crouches and slides in the current direction of travel, using the input direction when starting from rest. The current player prefab uses a starting speed of at least 25 units per second and reduces it over time until it reaches 10 units per second. The slide then ends and returns the player to their selected crouch or standing state, subject to available headroom. A one-second cooldown prevents consecutive slides. While standing on the ground, pressing Left Ctrl without directional input crouches instead. While crouched, pressing Left Ctrl requests standing, even with a movement direction held, and does not start a slide. C still toggles crouching, and both controls respect the headroom check.

<a href="Recordings/Crouch%20And%20Slide.mp4">Watch the crouch and slide demonstration (video)</a>

**Player Feedback: Healing Effect**

For this iteration, we added a green screen-edge flash when the player collects a health pickup. `HealCollision.cs` restores the configured health amount, capped at 100, and calls `PlayerDamageFeedback.ShowHealFlash()` after a successful heal. The current health-pickup prefab restores 20 health. A pickup is consumed only when it restores health, so it remains available when the player is already at full health.

We also enlarged the healing bottle to give it a larger pickup collider, making it easier for the player to collect by walking over it.

The healing effect is saved in `Assets/Post Processing/Player Healing Profile.asset`, a URP Volume Profile containing a green Vignette override with intensity 0.8 and smoothness 0.22. Both player prefabs reference this asset through the `Heal Profile` field on `PlayerDamageFeedback`. A successful heal switches the feedback volume to this profile, enables it, and fades its blend weight over 0.7 seconds using unscaled time before disabling it. A new heal restarts the fade; taking damage switches to the red damage profile. Changing `Life.currentHealth` directly in the Inspector changes health without triggering either flash.

<a href="Recordings/Healing%20Effect.mp4">Watch the healing effect demonstration (video)</a>

Asset credit: [Low Poly Basic Items Pack - Household Items](https://assetstore.unity.com/packages/3d/props/low-poly-basic-items-pack-household-items-249507) by Kabungus, used for the enlarged pill-bottle health-pickup model and its color-palette texture.

**Player Feedback: Taking Damage**

For this iteration, we added `PlayerDamageFeedback.cs` to show when the player takes damage. The script listens to the `Life.Damaged` event and flashes a red URP post-processing vignette. The effect is strongest at the edges, keeping the player's central view clear during combat.

The red effect is saved in `Assets/Post Processing/Player Damage Profile.asset`, with Vignette intensity 0.8 and smoothness 0.22. Both player prefabs reference it through the `Damage Profile` field. Taking a hit switches to this profile, enables the feedback volume at full blend weight, and restarts the smooth 0.7-second fade. The fade uses unscaled time so it can finish even if gameplay time is paused or slowed. Only positive damage accepted by `Life.TakeDamage()` triggers the red flash. A successful health pickup switches the same volume to the green healing profile.

`PlayerDamageFeedback.cs` enables post-processing on the player's child camera and includes the player's layer in its volume mask. It creates a temporary `Player Feedback Volume` under the player and toggles between the two saved profiles without creating, changing, or destroying profile assets at runtime. Color, intensity, and smoothness can be edited directly in each profile's Vignette override; `fadeDuration` remains configurable on the player component. Disabling the component clears the effect, and destroying it removes the temporary volume.

<a href="Recordings/Taking%20Damage.mp4">Watch the taking damage demonstration (video)</a>

**Instructions for Testing the Project**

Open `Assets/Scenes/Map.unity` in Unity with the house interior scenes closed, enter Play mode, and click the Game view to give it input focus. Start house-travel tests from Map rather than opening an interior directly. Use WASD to move, the mouse to look, Space to jump, Left Shift to dash, C to toggle crouching, Left Ctrl to crouch, stand, or slide depending on stance and movement input, F to toggle the flashlight, 1, 2, or 3 to select collected weapons, and the left mouse button to shoot. Hold E near a dock-house door to enter or leave.

* **Fog and reduced visibility:** Look across the outdoor area and compare nearby scenery with distant trees and buildings. Turn the flashlight off with F to inspect visibility outside its beam.
* **Crate effects:** Shoot a crate until it breaks. Observe the explosion and rubble continuing after the crate disappears. An incorrect crate shows a temporary hint toward the winning crate; breaking the winning crate logs `You found the right crate!` in the Console.
* **Added houses and dock-house interiors:** Explore the farmhouse and surrounding farm buildings, then approach one of the four waterfront dock-house entrances. Hold E for two seconds within two units of the entrance to enter its separate interior. Holding E for less than two seconds or moving out of range should cancel progress. Release E after entering, then hold it again for two seconds near the interior door to return to the previous outdoor position and rotation. Check that health, collected weapons, and changes such as broken crates remain preserved. Repeat with the other dock houses and confirm that continuing to hold E through a transition does not immediately send the player back.
* **Keypad clues around the map:** Find the four paper notes and combine their code fragments, `5 0 0 0`, `0 5 0 0`, `0 0 6 0`, and `0 0 0 7`, to obtain `5567` for the warehouse keypad.
* **Weapon drops and collection:** The player starts with only the pistol. Break crates and press E near dropped AR or Burst SMG pickups to collect them. Use the numbered hotbar keys to equip the collected weapons.
* **Flashlight:** Press F to toggle the light and look around to check that the beam follows the camera. Compare the same scenery with the flashlight on and off.
* **Zombie attacks:** Let a zombie detect and approach the player, and inspect the player's `Life.currentHealth` to confirm each attack removes 10 health at one-second intervals. Move out of reach or behind an obstacle to stop attacks. Leaving and reentering range should not bypass the attack cooldown.
* **Enemy hit effects:** Shoot a zombie and check that blood sprays from the impact point. Defeat it to see the death-chunk effect continue after the zombie disappears, then clear after about four seconds.
* **Bullet and muzzle effects:** Fire the pistol and collected weapons to inspect their muzzle flashes and projectile trails. Move or aim while firing to check that the flash follows the barrel, and switch weapons to check that flashes do not remain stuck on screen.
* **Larger keypad:** Approach the warehouse keypad, click its buttons to enter `5567`, and press the keypad's Enter button to open the door.
* **Crouch and slide:** Press C to crouch and stand, checking the camera height and slower movement. While standing on the ground with no directional input, press Left Ctrl to crouch, then press it again to stand. Repeat while holding a direction after crouching and confirm Left Ctrl stands the player up without starting a slide. Try standing beneath a low obstacle with either control to check the headroom protection. While standing on the ground, hold a movement direction and press Left Ctrl to slide, then observe the slowdown and return to the selected stance. Check that another slide requires the one-second cooldown.
* **Healing effect:** Set the player's `Life.currentHealth` to 50 in the Inspector during Play mode. Collect and use a crate's healing potion. Health should rise to 70 and a green vignette should fade over about 0.7 seconds. Repeat at 90 health to confirm healing stops at 100. At full health, using the potion leaves it in its slot.
* **Taking damage:** Let a zombie hit the player and check that each health loss produces a red vignette fading over about 0.7 seconds. The saved damage and healing profiles both use intensity 0.8 and smoothness 0.22. To check that a fresh hit restarts an active fade, temporarily increase the player's `PlayerDamageFeedback.fadeDuration` above the zombie's one-second attack interval during Play mode. Use a healing potion while the red flash is visible to check that green replaces it. Another hit should replace green with red. The shared effect should restart its fade each time and clear completely afterward. Stop Play mode to discard temporary component settings.
* **Saved feedback profiles:** In the Project window, open `Assets/Post Processing/Player Damage Profile.asset` and `Player Healing Profile.asset` to inspect their red and green Vignette overrides. Check that both player prefabs have their `Damage Profile` and `Heal Profile` references assigned. During Play mode, select the player's `Player Feedback Volume` child and observe its profile switching on damage and healing, its weight fading to zero, and the Volume component disabling after the flash. Check that the saved profiles' intensity remains 0.8 throughout the fade.


### Project Checkpoint 3-4: Sound, UI, and Animation

**Inventory and Equipped Weapon**

`InventoryManager.cs` registers the three weapons, starts the player with the pistol, and adds collected weapons to the hotbar or inventory as space permits. The selection frame marks the equipped hotbar slot. Players can open the inventory with Tab and drag weapons between slots. The pistol, AR, and SMG sprites were made from the same models used in play, so each weapon has a matching icon in both views.

The HUD uses the [Fantastic UI Starter Pack](https://assetstore.unity.com/packages/2d/gui/icons/fantastic-ui-starter-pack-123733) by MyIndie.Games. The weapon icons come from models in [Low Poly Character Series 1 SWAT](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-series-1-swat-404966) by CASTLE BRAVO.

**Health Bar**

The health bar reads `Life.currentHealth` and updates as the player takes damage or heals.

**Dash Cooldown Indicator**

After a dash, the countdown displays the remaining cooldown in tenths of a second and disappears when another dash is available.

<img src="https://i.ibb.co/XBKqSfG/image.png" alt="Checkpoint 3–4 HUD screenshot" width="650" />

**Ammunition Display**

The HUD displays the equipped gun's magazine and reserve ammo. `AmmoCountUI.cs` reads those values from `WeaponAmmo` and refreshes the display when the player fires or switches weapons. Pressing R starts a reload when the magazine has room and reserve ammo is available. The HUD shows `Reloading...` until the reload finishes, then displays the updated counts.

<img src="https://i.ibb.co/RkxJkdb4/image.png" alt="HUD showing the equipped weapon's magazine and reserve ammunition" width="650" />

**Audio**

- **Footsteps**

  `PlayerMovement.cs` plays footsteps at walking cadence while the player is grounded and moving. The player hears grass footsteps outdoors and wood footsteps inside buildings. Jumping and landing have separate clips.

  The movement clips come from [Footsteps - Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879).

- **Crate Break Sound**

  When `Life` signals that a crate broke, `Crate.cs` plays `BoxFall.wav` from the center of the crate's collider. The temporary 3D audio source lets the sound finish after the crate is destroyed. The clip comes from ArionDigital's Crash Crate pack and is assigned on the [crate prefab](Assets/Prefabs/Crate.prefab).

- **Zombie Vocals**

  Zombies play randomized idle, chase, and attack vocals from their positions in the world. Chase calls become more frequent when a zombie spots the player, and the attack vocal can interrupt its other sounds when a hit lands.

  The vocals come from [Zombie Voice Audio Pack Free](https://assetstore.unity.com/packages/audio/sound-fx/creatures/zombie-voice-audio-pack-free-196645) by Tybug Studios.

- **Weapon Firing Sounds**

  The pistol, AR, and Burst SMG use distinct shot sounds, and each shot in an automatic sequence or burst plays its weapon's sound.

  Gunfire uses [Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474) by SoundLab_1.

- **Healing and Health Sounds**

  `PlayerHealthAudio.cs` plays the heal cue after a pickup restores health. The same component plays damage feedback, runs a heartbeat loop at low health, and lets the death cue finish after the player object is removed.

  The health cues come from [Health & Damage System Sound Effects Pack](https://assetstore.unity.com/packages/audio/sound-fx/health-damage-system-sound-effects-pack-332120).

- **Flashlight Switch Sound**

  Pressing F to turn the flashlight on or off plays the switch click. The sound cues the same state change that toggles the spotlight and bulb emission in `FlashlightController.cs`.

  The switch uses a clip from [Free UI Click Sound Pack](https://assetstore.unity.com/packages/audio/sound-fx/free-ui-click-sound-pack-244644).

- **Background Music**

  `AdaptiveMusic.cs` fades between outdoor exploration, interior exploration, and combat tracks. Combat takes priority while its timer is active. When it expires, the music returns to the exploration track for the player's current location.

  The outdoor and interior tracks come from [PSX Horror Music Pack Vol 1 — Exploration (Free)](https://assetstore.unity.com/packages/audio/music/psx-horror-music-pack-vol-1-exploration-free-393854). The combat track comes from [Horror Survival - Music Pack](https://assetstore.unity.com/packages/audio/music/horror-survival-music-pack-374322) by ThiSound.

Play the game to hear these sounds and music.

**Zombie Animations**

The existing zombie prefab now plays idle, walk, attack, hit, and death animations on its Humanoid rig. Its NavMeshAgent controls movement and feeds its speed into the walk playback. `EnemyFSM.cs` begins an attack windup when a visible player is within reach and checks that the attack can still land before applying damage. Nonlethal hits can trigger a flinch, and the death animation plays before the existing chunk effect removes the body.

<a href="Recordings/Zombie%20Animation.mp4">Watch the zombie animation (video)</a>

We applied the clips from [Zombie Monster Animations FREE](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/zombie-monster-animations-free-259680) by Kevin Iglesias to a model from [3D Characters Zombie City Streets Lowpoly Pack - Lite](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-characters-zombie-city-streets-lowpoly-pack-lite-277409) by CatBorg Studio.

**Player Locomotion and Weapon Handling**

The Humanoid controller blends idle and directional walking clips by local movement velocity. Walking uses the player's movement force and horizontal drag settings. `PlayerBodyAnimation.cs` uses the actual crouch state to lower the body and keep the feet aligned with the locomotion pose, including under low ceilings.

A masked upper-body layer blends between a lowered carry and the Soldier pistol or rifle aim pose. Each weapon sits near the player's centerline, with wrist targets fitted to its grips and a slight outward bend at the elbows. The barrel points slightly left while walking or standing at rest. Firing raises it immediately and aligns the muzzle and projectile to the crosshair while checking for close cover.

The first-person camera shows the animated hands and closed sleeves. The sleeves follow the camera to keep the V shape through steep look angles. Other cameras see the character's full animation, including the head, body, and flashlight housing.

<a href="Recordings/Player%20Shooting%20Animation.mp4">Watch the player shooting animation (video)</a>

The movement clips come from [Human Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271), and the carry and aim poses come from [Human Soldier Animations FREE](https://assetstore.unity.com/packages/3d/animations/human-soldier-animations-free-340690). Both animation packs are by Kevin Iglesias. The player model is from [Low Poly Character Pack](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-pack-357288) by Floreswa.

**Outdoor Fog and Night Sky**

`FlashlightFogRendererFeature.cs` uses camera depth to distinguish scenery from open air. The fog shader applies distance fog to trees, buildings, and terrain, and samples the night panorama where there is no surface. Haze softens the horizon, so the sky is visible when looking straight ahead and buildings and trees keep their silhouettes when looking up. The panorama uses the moonless night texture from [Fantasy Skybox FREE](https://assetstore.unity.com/packages/2d/textures-materials/sky/fantasy-skybox-free-18353).

<img src="https://i.ibb.co/v4KDd8Ph/image.png" alt="Night sky visible above the fog with opaque tree and building silhouettes" width="650" />

**Flashlight Mount and Beam**

The flashlight housing sits beside the player's neck and is mounted to the player root, away from the animated shoulder. `PlayerBodyAnimation.cs` saves the mount's standing position and lowers it using the same crouch blend as the body. This keeps the flashlight at the right height through crouching and standing, even as the arms move to aim the weapon.

In `LateUpdate`, `FlashlightController.cs` finds a point 12 Unity units straight ahead of the first-person camera. It rotates the spotlight at the lens toward that point while the housing follows the mount's orientation. The spotlight reaches 35 units and uses a 32-degree inner cone and a 48-degree outer cone, which give the beam a bright center and a soft edge.

Pressing F toggles `IsOn` when the battery has charge. The controller enables or disables the spotlight and uses a `MaterialPropertyBlock` to set `_EmissionColor` on the bulb's material slot. Each flashlight instance controls its own bulb glow.

`FlashlightFogRendererFeature.cs` reads the scene's fog settings and gives the fog shader the spotlight's world position, direction, angles, and range. For each pixel showing a surface, the shader uses camera depth to find where that surface is. Inside the fully lit part of the cone, it uses 20% of the surface distance in the fog calculation, making the scenery easier to see. The effect tapers back to normal fog toward the edge and end of the beam.

The visible beam comes from a second calculation in the same shader. It finds the stretch of each camera ray that passes through the cone before hitting opaque scenery, then accumulates scattered light across 24 samples along that stretch. Both calculations use the same spotlight geometry, so the glow in the mist lines up with the light on surfaces as the player looks around.

<img src="https://i.ibb.co/C5BCX5t4/image.png" alt="Side view of the neck-mounted flashlight with both hands on the weapon" width="650" />

The housing and textures come from [Flashlight](https://assetstore.unity.com/packages/3d/props/electronics/flashlight-18972) by RRFreelance.

**Crouch and Slide Input Fix**

C toggles the requested stance. `PlayerCrouchSlide.cs` handles Left Ctrl on the next physics step. If the player is crouched, Left Ctrl requests standing even while a movement key is held. If the player is standing on the ground, Left Ctrl crouches with no movement input or starts a slide with movement input once the cooldown has expired. Left Ctrl presses during an active slide are ignored.

The logical OR condition `crouchToggled || isSliding` keeps the capsule low while crouch is selected or a slide is active. When a slide ends, the selected stance takes effect again. If standing is requested under a low obstacle, the player stays crouched and stands automatically once there is room.

The upward sphere cast uses `headroomLayers` to choose which layers can block standing. The default `~0` flips all 32 bits of `0` to `1`, giving the C# integer `-1`. Each set bit includes one Unity layer, so every layer can block standing by default without configuring the mask. The player prefabs override the mask to exclude the `Player` layer so the cast can skip the player's own collider. The cast also ignores trigger colliders.

**Compass and Navigation**

A compass in the top-left corner shows the player's heading. `PlayerHud.cs` reads the player's horizontal facing direction and rotates the dial under a fixed marker, using world +Z as north. The compass material draws a clean circular dial using the artwork in [`Assets/Icons/compass.png`](Assets/Icons/compass.png).

<img src="https://i.ibb.co/2YnwP4Vd/image.png" alt="Top-left compass showing the player's heading" width="650" />

**Placed and Spawned Zombies**

Some zombies are placed directly in `Map.unity` and are present when the scene starts. The [SpawningManager prefab](Assets/Prefabs/SpawningManager.prefab) adds more zombies near the player over time. `SpawningManager.cs` picks random walkable positions on the baked NavMesh within the configured radius and skips positions that are too close to the player or overlap another character. Each newly spawned zombie starts upright and faces the player. Both groups use the same sight-based behavior.

Select `SpawningManager` in the Hierarchy to tune **Spawn Radius**, **Spawn Interval**, and **Max Alive** in the Inspector. The defaults are 10 world units, one attempt every 5 seconds, and up to 6 zombies spawned by the manager at a time. Spawning pauses while the player is inside a building.

<a href="Recordings/Zombie%20Spawn.mp4">Watch the zombie spawn demonstration (video)</a>

**Flashlight Battery and Charge Meter**

`FlashlightController.cs` stores charge as a value from 0 to 1 and starts at full charge. While the light is on, it subtracts each frame's elapsed game time divided by `fullChargeSeconds`, which defaults to 180 seconds. At zero, the light switches off. Use a battery to recharge it, then press F to turn it back on. `PlayerHud.cs` rounds the remaining charge up to a whole percentage and uses that value for the bottom-right fill bar and text.

Using a battery calls `TryRecharge()` and restores the flashlight to 100%. The battery stays in its slot when the flashlight is full. The [Battery Pickup prefab variant](Assets/Prefabs/Battery%20Pickup.prefab) uses the battery model and textures from [Survival Game Tools](https://assetstore.unity.com/packages/3d/props/tools/survival-game-tools-139872) by cookiepopworks.com.

**Crate Loot and Consumables**

Each breakable crate drops a gun and either a battery or a healing potion. Walk close enough to see the pickup prompt and press E once for each item. Pickups enter the hotbar first and go to the inventory grid when the hotbar has no space. Walking over a drop leaves it on the ground.

Press Tab to open the inventory. Double-click a consumable in the inventory grid or left-click its hotbar slot to use one item. During play, you can also select its numbered hotbar slot and left-click. A healing potion restores up to 20 health and stays in your inventory if your health is already full.

<a href="Recordings/Flashlight%20Charging.mp4">Watch the flashlight charging demonstration (video)</a>

**Door Sounds and UI**

`DoorInteractionPrompt.cs` displays a UI Toolkit prompt and progress bar near a usable door. Holding E fills the bar and opens or exits the building. Releasing E early or moving out of range resets the hold. Successful travel plays the door sounds.

<img src="https://i.ibb.co/HTxw89Wn/image.png" alt="Door interaction progress prompt and the farmhouse or barn interior" width="650" />

The doors use the [Doors Small Sound Pack](https://assetstore.unity.com/packages/audio/sound-fx/doors-small-sound-pack-262071).

**Finished Building Interiors**

The farmhouse and barn join the four dock houses as enterable buildings on `Map.unity`. `DockHouseTravel.cs` loads the matching interior as a separate scene, moves the player to its spawn, and returns them to the outdoor doorway on exit. Health, collected weapons, and changes to the outdoor map persist on the trip.

<img src="https://i.ibb.co/8gNgNqQ8/image.png" alt="Door interaction progress prompt and the farmhouse or barn interior" width="650" />

The farmhouse and barn use [Low-Poly Farm Pack](https://assetstore.unity.com/packages/3d/props/low-poly-farm-pack-395940) by Aletheia.

**Dynamic Crosshair**

Each round fired raises the `WeaponAmmo.Fired` event. `PlayerHud.cs` uses that event to move the four crosshair arms outward. Rapid shots can build up the spread to a cap, and the arms ease back toward their resting gap when firing stops. The crosshair hides while the inventory is open.

<img src="https://i.ibb.co/5XqcxRsG/image.png" alt="Crosshair arms spread apart during automatic fire" width="650" />

**Instructions for Testing Checkpoint 3-4**

Open `Assets/Scenes/Map.unity` and enter Play Mode. Use Tab to inspect the inventory, Left Shift to dash, C to toggle crouch, and F to toggle the flashlight. Tap and hold W to check that the gun stays lowered and angled left. Fire while moving to check that shots follow the crosshair and that the weapon lowers again afterward. Hold E by the farmhouse or barn doors to check the prompt, travel, and music. Listen for footsteps and door cues, then let a zombie approach to check the chase vocals, attack windup, health feedback, and combat music.

* Turn in place and watch the compass rotate. Look straight ahead and then up to compare the horizon haze and scenery silhouettes.
* While standing still, press Left Ctrl to crouch. Hold W and press Left Ctrl again to verify that the player returns to standing. While standing and holding W, press Left Ctrl to slide. Press it again during the slide and immediately after it ends to check that a new slide is only available after the one-second cooldown.
* Crouch beneath a low obstacle and press Left Ctrl to request standing. Move into the open and verify that the player stands automatically without another press.
* For the battery test, break crates until a battery drops. Walk across it and check that it stays on the ground, then press E to store it. Drain some flashlight charge, select the battery's hotbar slot, and left-click to check that the meter returns to 100%.
* Break a crate and listen for the BoxFall sound as the crate disappears.

### Project Part 4: Finishing Touches

**Dash Animation and Sound**

Press Left Shift to dash. When `PlayerDash.cs` applies the burst of movement, it raises the `Dashed` event. `PlayerDashFeedback.cs` briefly widens the camera's field of view and blends in the dash profile, which adds lens distortion, chromatic aberration, and a vignette. The camera eases back to its resting view as the effect fades.

The same event plays the dash sound with a small pitch variation on each dash. The visual and audio cues play when the dash starts successfully, so pressing the key during cooldown produces neither cue.

You should be able to see the screen zoom out when dashing.

Asset credit: [Simple Whoosh](https://pixabay.com/sound-effects/film-special-effects-simple-whoosh-382724/) by DRAGON-STUDIO on Pixabay, used for the dash sound.

**Weapon Reload Sound**

The pistol, AR, and Burst SMG play four cues during a reload for removing the old magazine, drawing a fresh one, inserting it, and charging the weapon. Each weapon prefab assigns the clips and the point in the reload when each should play through the **Reload Audio** fields on `WeaponAmmo.cs`.

`WeaponAmmo.cs` calculates the time of each cue from the start and duration of the reload to keep it aligned with the animation. Switching away from the weapon cancels the reload and stops its audio.

Try reloading in game and you will hear the reload sound.

Asset credit: [Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474) by SoundLab_1, used for the pistol and rifle reload clips. The Burst SMG reuses the rifle clips.

**Map Crate and Zombie Placement**

The outdoor map has 375 scattered breakable crates in addition to the six original crates. Placement uses a 20-metre grid and leaves room around entrances, the player spawn, and the parkour course. Zombies placed in `Map.unity` populate the outdoor routes, and `SpawningManager.cs` adds more on walkable ground near the player during play.

The dry lake bed has no placed crates or zombies. `SpawningManager.cs` checks the ground material under each candidate spawn point so it also skips the lake bed when placing new zombies.

<img src="https://i.ibb.co/0yssbBDR/image.png" alt="Placeholder for an outdoor map overview showing crate and zombie placement around the clear dry lake bed" width="650" />

Asset credits for map placement

* [Low Poly Wooden Crate](https://assetstore.unity.com/packages/3d/props/industrial/low-poly-wooden-crate-308305) by Aegis, used for the breakable crates scattered around the map.
* [3D Characters Zombie City Streets Lowpoly Pack - Lite](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-characters-zombie-city-streets-lowpoly-pack-lite-277409) by CatBorg Studio, used for both placed and spawned zombie models.

**Death Screen and Respawning**

When the player's `Life` reaches zero, `GameSession.cs` deducts a life, plays the death cue, and pauses gameplay on the **You Died** screen. The player starts with three lives. The screen offers **Respawn** while a life remains and shows **Restart** and **Quit** after every death.

Respawning restores full health and returns the player to a walkable spot on the outdoor map. The respawn search checks for room to stand and avoids nearby enemies and the location of the last death. If the search finds no suitable spot, the player returns to the original spawn. **Restart** reloads the map for a fresh run.

<img src="https://i.ibb.co/DPNhbfVT/image.png" alt="You Died screen with Respawn, Restart, and Quit buttons" width="650" />

Asset credit: [Health & Damage System Sound Effects Pack](https://assetstore.unity.com/packages/audio/sound-fx/health-damage-system-sound-effects-pack-332120) by HoveAudio, used for the player death cue.

**Opening Tutorial Paper**

Choosing **Play** on a fresh run starts the tutorial in `Map.unity`. `OpeningNote.cs` chooses a clear outdoor starting spot and places a paper in front of the player. Press E when the prompt appears to lift the paper into view and read the story and controls for movement, combat, interaction, and inventory.

`GameSession.cs` holds gameplay while the paper is open. Press Enter or Numpad Enter to close it, restore the HUD and equipped weapon, and begin exploring.

<img src="https://i.ibb.co/mpTwMkJ/image.png" alt="Placeholder for the opened tutorial paper showing the controls and Enter prompt" width="650" />

The tutorial note reuses the [paper texture from the keypad clues](Assets/Texture/c4d1b03e-b587-469c-b31c-fc1638e5ce95_scaled.jpg).

**Main Menu and Pause Menu**

`SessionScreen.cs` builds the menu screens on a shared Unity UI canvas. `Map.unity` opens on the **Last Light** title screen with **Play** and **Quit**. Choosing **Play** enables the player, starts the run, and locks the cursor for mouse look.

Pressing P during play pauses gameplay and audio and releases the cursor. The pause menu offers **Resume**, **Restart**, and **Quit**. Pressing P again resumes the run. **Quit** closes the Windows and macOS builds. WebGL hides **Quit** on every screen.

<img src="https://i.ibb.co/LDYgnDKK/image.png" alt="Last Light title screen with Play and Quit buttons" width="650" />
<img src="https://i.ibb.co/0j5csWf6/image.png" alt="Last Light title screen with Play and Quit buttons" width="650" />

**Warehouse Generator**

The generator outside the warehouse starts unpowered. `DoorInteractionPrompt.cs` tells the player when the fuse is missing and shows the hold progress once they have it. Hold E within range to start the generator. Releasing E or stepping away resets the progress.

`WarehouseGenerator.cs` records the powered state, plays the startup sound, and begins a looping engine hum. `PowerLight.cs` uses that state to switch on the warehouse lights, including when the arena scene loads after the generator is already running.

<img src="https://i.ibb.co/Ymq6B7w/image.png" alt="Placeholder for the generator interaction prompt and the powered warehouse lights" width="650" />

Asset credits for the generator

* [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913) by karboosx, used for the generator model.
* [Car start engine, start diesel engine, car start](https://pixabay.com/sound-effects/city-car-start-engine-start-diesel-engine-car-start-490819/) by 54789481 on Pixabay, trimmed for the startup cue.
* [Running Generator](https://pixabay.com/sound-effects/technology-running-generator-163754/) by l3hrja on Pixabay, used for the looping engine sound.

**Final Boss Encounter**

Press E near the blue and red gems to collect them. The HUD tracks progress from `0/2` to `2/2`. The warehouse entrance shows how many gems are required while it is locked. Once both gems are collected, hold E to enter `Boss_Fight.unity` with the player's current health, weapons, and ammunition.

The arena door stays locked during the fight. If the player dies with lives remaining, Respawn returns them to the arena entrance. The boss has 300 health and follows the arena's baked NavMesh. `EnemyFSM.cs` triggers a battle cry on sight, then switches to a chase and a telegraphed melee attack that deals 25 damage. Defeating the boss opens **You Win** with **Restart** and **Quit**. Restart begins a new run with both gems back in the map.

<img src="https://i.ibb.co/fGzDkrCH/image.png" alt="Boss facing the player inside the warehouse arena" width="650" />

Asset credits for the boss encounter

* [Retro PSX Horror Puzzle Item Pack (Icon+LowPoly)](https://assetstore.unity.com/packages/3d/props/retro-psx-horror-puzzle-item-pack-icon-lowpoly-250188) by RetroGig, used for the blue and red quest gems.
* [Adobe Mixamo](https://www.mixamo.com/), used for the Skeletonzombie T Avelange boss model and its run, battle cry, melee attack, and death animations.
* [Zombie Monster Animations FREE](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/zombie-monster-animations-free-259680) by Kevin Iglesias, used for the boss idle animation.
* [Low-poly Industrial Pack](https://assetstore.unity.com/packages/3d/props/low-poly-industrial-pack-397642) by Donthrukat, used for the warehouse arena scenery and its texture atlas.
* [Blood Gush](https://assetstore.unity.com/packages/vfx/particles/blood-gush-73426) by RRFreelance, used for the boss hit effect.

**Reload Animation**

Pressing R with room in the magazine and ammunition in reserve starts a reload. `WeaponAmmo.cs` tracks the reload's progress, and `PlayerBodyAnimation.cs` uses it to play and blend the upper-body reload animation. `FirstPersonArms.cs` and `FirstPersonWeapon.cs` keep the hands and weapon aligned in the first-person view as the pose changes.

The pistol, AR, and Burst SMG each use a 4.2-second reload. The HUD displays `Reloading...` during the animation, and the magazine and reserve counts update when the reload finishes.

Please load into the game to view the animation.

Asset credit: [Adobe Mixamo](https://www.mixamo.com/), used for the reload animation retargeted to the player's rig.

**Crate Puzzle and Generator Fuse**

At the start of each run, `CrateManager.cs` selects one winning crate from the outdoor map. Before the puzzle is solved, breaking any other crate shows a directional hint toward that same crate for four seconds. Breaking the winning crate drops the generator fuse alongside its usual loot and stops future hints.

Walk over the fuse to collect it. `GeneratorPartPickup.cs` records the pickup so `PlayerHud.cs` updates **Fuse collected** from `0/1` to `1/1` above the gem counter. The fuse lets the player start the warehouse generator.

Go into the game and keep breaking crates and it will lead you to the correct one. You will see a fuse drop.

Asset credits for the crate puzzle

* [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913) by karboosx, used for the capacitor model adapted into the fuse pickup.
* [Metal Clink](https://pixabay.com/sound-effects/film-special-effects-metal-clink-415813/) by photos_ on Pixabay, trimmed for the fuse pickup sound.
* [Crash Crate](https://assetstore.unity.com/packages/3d/props/industrial/crash-crate-161268) by Arion Digital, used for the `BoxFall` crate-breaking sound.
* [Simple FX - Cartoon Particles](https://assetstore.unity.com/packages/vfx/particles/simple-fx-cartoon-particles-67834) by Synty Studios, used for the crate break particles and rubble.

**Parkour Puzzle**

The parkour course in `Map.unity` combines fixed landings, narrow balance beams, and moving platforms. Players time jumps between platforms, ride sections that move sideways or vertically, and cross the final beam before descending to the shore.

`MovingParkourPlatform.cs` moves each platform back and forth on a repeating cycle. `PlayerMovement.cs` uses the platform's horizontal velocity to carry the player while grounded. The jump input also has a brief buffer before landing and a short grace period after leaving an edge, which makes jumps across platform edges more forgiving.

<img src="https://i.ibb.co/TM2CpFXm/image.png" alt="Parkour course showing its moving platforms and narrow balance beams" width="650" />

Asset credits for the parkour course

* [Wooden House - Free - Low Poly](https://assetstore.unity.com/packages/3d/environments/wooden-house-free-low-poly-270889) by Acronym, used for the worn floorboard texture on the decks and beams.
* [War FX](https://assetstore.unity.com/packages/vfx/particles/war-fx-5669) by Jean Moreno, used for the wood texture on the painted platform edges.

**Sound-Based Zombie Detection**

`EnemyFSM.cs` listens for footsteps from `PlayerMovement.cs` while the player walks upright, and for gunshots from `WeaponAmmo.cs`. A zombie that hears either sound within twice its sight range uses its NavMeshAgent to investigate where the sound came from. If it sees the player along the way, it switches to a chase. Crouch-walking stays quiet, so the player can move near zombies without alerting them with footsteps.

A zombie that survives a bullet hit also investigates the shot's recorded origin. That location takes priority over other sounds until the zombie finishes investigating or sees the player.

Try moving running around and you will soon find a lot of zombie chasing you because moving sound attract them a lot.

Asset credits for the sounds tied to detection

* [Footsteps - Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879) by Nox_Sound, used for the player's walking sounds.
* [Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474) by SoundLab_1, used for the gunshot sounds.

**Instructions for Testing Part 4**

Open `Assets/Scenes/Map.unity`, enter Play Mode, and select **Play** on the title screen. Press E to read the tutorial paper and Enter to close it.

* Press P to pause, then press P again or select **Resume**. Let zombies deplete the player's health and check that **Respawn** restores full health. Use all three lives to check that the death screen offers **Restart**. Verify that **Quit** is available in the desktop builds and hidden in WebGL.
* Hold E near the warehouse entrance. Let the boss spot you to see its battle cry and chase, then defeat it to check the death animation.
* Fire a few rounds and press R. Listen for the magazine and charging sounds during the reload, then check the magazine and reserve counts.
* Find **Parkour Course** in the map Hierarchy. Jump onto a moving platform, ride it, and time the next jump toward a landing or balance beam.
* Stay outside a zombie's line of sight and compare its response to walking, crouch-walking, and firing nearby.

### Final Project Submission

**In-Game World Map**

Press M to open a top-down map of the outdoor area. The map shows landmarks such as the warehouse, farm, docks, and parkour route. Four marked search areas guide the player toward the paper clues for the warehouse keypad. `GameSession.cs` pauses gameplay while the map is open. Press M again to close it and resume.

<img src="https://i.ibb.co/WWwPpzgS/image.png" alt="Placeholder for the in-game map showing the four clue search areas" width="650" />

**Story Notes**

We added a paper note to each of the four dock houses, the farmhouse, and the barn. The notes follow missing reporter Lena Mercer through her investigation and include accounts from a dockhand and a captive. Together, they connect the disappearances to the warehouse experiments.

Look at a nearby note and press E to lift it into view. Gameplay pauses while the note is open. Press Enter or Esc to close it. The paper material limits how brightly the flashlight can illuminate the page so the words stay readable in the world.

<img src="https://i.ibb.co/1GV01hd4/image.png" alt="Placeholder for a story note opened in one of the house interiors" width="650" />

**Ammunition System**

`WeaponAmmo.cs` tracks the loaded magazine and reserve ammunition separately for the pistol, AR, and Burst SMG. Firing uses a loaded round, and reloading transfers rounds from the reserve into the magazine. The HUD shows both counts and displays **Reloading...** while a reload is in progress.

When a crate rolls a weapon the player already owns, it drops the matching ammunition. Press E near the pickup to add those rounds to that weapon's reserve. The three ammo pickup models use Unity primitives. After respawning, the player starts with the pistol and its default loadout of 12 rounds loaded and 36 in reserve.

<img src="https://i.ibb.co/PZ3pxP0h/image.png" alt="Placeholder for an ammo pickup and the magazine and reserve counts on the HUD" width="650" />

**Inventory Pause**

Press Tab to open the inventory. `InventoryManager.cs` pauses gameplay and audio, disables the player's controls, and releases the cursor so the player can move items between the backpack and hotbar. Press Tab again or use the inventory's close button to return to play.

You can test this in game by pressing Tab and everything will freeze.

**Polished Main Menu**

The game now opens in `Menu.unity` with the **Last Light** title and **Play** and **Quit** buttons. `MenuCamera.cs` cycles through three moving views of the outdoor environment and fades between them. A dark overlay keeps the title and buttons readable over the scenery.

**Play** loads `Map.unity` and begins the opening tutorial. The **Quit** button closes desktop builds and is hidden in the WebGL build.

<img src="https://i.ibb.co/fV2vRP5N/image.png" alt="Placeholder for the Last Light title screen and its moving scenery background" width="650" />

**Instructions for Testing the Final Project Submission**

Open `Assets/Scenes/Menu.unity` in Unity and enter Play Mode. Watch the camera fade between views of the outdoor environment, then select **Play**. Press E to open the tutorial paper and Enter to close it.

* Press M to open the world map. Check that the four clue search areas are visible and gameplay pauses. Press M again to resume.
* Hold E near a dock house, farmhouse, or barn door to enter. Shine the flashlight on the note and check that the lettering stays readable. Press E at the prompt to read the close-up, then press Enter or Esc to close it.
* Fire a few rounds and press R. Check that the HUD shows **Reloading...** and that rounds move from reserve into the magazine. Break crates until one drops ammo for a weapon you own, then press E near the pickup and check that its reserve count increases.
* Press Tab while a zombie is moving. Check that gameplay and audio pause and the cursor is available to move an item between the backpack and hotbar. Close the inventory and verify that movement and audio resume.
* Let the player die with a life remaining and select **Respawn**. Check that the pistol is equipped with 12 rounds loaded and 36 in reserve.

## Demo

[Watch the Last Light gameplay demo on SharePoint][gameplay-demo]

[gameplay-demo]: https://livejohnshopkins-my.sharepoint.com/:v:/g/personal/qsong12_jh_edu/IQBpKCIGaS65S6INZ7KMMZHlAb5TdeTNk_x0m9pXwd5tbMk?nav=eyJyZWZlcnJhbEluZm8iOnsicmVmZXJyYWxBcHAiOiJPbmVEcml2ZUZvckJ1c2luZXNzIiwicmVmZXJyYWxBcHBQbGF0Zm9ybSI6IldlYiIsInJlZmVycmFsTW9kZSI6InZpZXciLCJyZWZlcnJhbFZpZXciOiJNeUZpbGVzTGlua0NvcHkifX0&e=xryiaT

## Download

[https://qingzhesong.itch.io/lastlight](https://qingzhesong.itch.io/lastlight)

## Future Work

* Add more explorable buildings and connect them with alternate routes across the island.
* Introduce zombie variants with distinct movement, detection, and attack patterns.
* Vary keypad codes and clue locations between runs.
* Add a journal that keeps track of discovered notes and keypad clues.
* Add save points so players can resume longer runs.
* Add difficulty and accessibility options for combat, controls, and note readability.

## Member Contributions

### Jacob Krinsky

* Designed the original outdoor map layout, including the starting area, exploration routes, puzzle locations, and the warehouse approach.
* Built and decorated the outdoor environment with terrain, forest paths, clearings, perimeter walls, and warehouse loading and storage areas.
* Built and furnished the four dock house interiors, farmhouse, and barn, and set up their entrances on the outdoor map.
* Added the lake and set up the opening tutorial paper in an outdoor clearing.
* Expanded the story with readable notes in the houses and tuned the paper material to keep the text readable under the flashlight.

### Joshua Antonio-Rodriguez

* Developed the pistol, automatic rifle, and burst-fire SMG, including their firing behavior, projectiles, and weapon pickups.
* Implemented magazine capacity, reload behavior, the ammunition display, and the crosshair that expands when firing.
* Developed collectible items and crate loot, including healing and battery pickups.
* Implemented the generator fuse pickup and the interaction that starts the generator, with audio feedback and lights for the warehouse arena.
* Created the four paper clues for the keypad code and placed them around the map.

### Qingzhe Song

* Wrote the crate-selection and directional hint logic, refined the keypad interaction, and programmed the moving platforms for the parkour puzzle.
* Set up player walking, crouching, aiming, and reloading animations, along with zombie and boss animations.
* Developed the outdoor fog and night-sky rendering and the post-processing effects for dashing and taking damage.
* Implemented the flashlight mount, camera-aligned spotlight, visible beam through the fog, and battery drain and recharge behavior.
* Added the in-game map and its clue search areas, polished the main menu, and made gameplay pause while the inventory is open.

## Challenging Parts

### Prototype foundations

**Puzzle Framework: Crate Search - Qingzhe**

The puzzle framework uses a shared manager, breakable objects, and health-based events. `CrateManager.cs` gathers the active crates and selects the correct crate when one has not already been assigned. Each crate connects its `Life.On Break` event to the puzzle response in `Crate.cs`.

Breaking an incorrect crate creates a temporary hint line pointing from that crate toward the correct one. The incorrect crate disappears, and the hint remains for four seconds. Breaking the correct crate reports that the player has found the right crate. This provides the first puzzle's search, feedback, and success behavior, which can support the later warehouse-access objective.

The crate search is the first implemented puzzle. The two additional puzzles are a keypad whose access code is assembled from clues around the map and a parkour course that requires jumping between platforms without falling, for three total.

<a href="https://imgur.com/a/F435G1l"><img src="https://i.imgur.com/KIsWkVE.png" alt="Crate puzzle, hint pointing toward the correct crate, and success message" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

<a href="https://imgur.com/a/6fqxAd6"><img src="https://i.imgur.com/W74xaq8.png" alt="Crate puzzle, hint pointing toward the correct crate, and success message" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>


#### First Person Movement and World Interaction

### Building the 3D world

**Enemy AI: Sight-Based Chasing - Qingzhe**

The enemy AI was already implemented in the previous iteration. For this iteration, we transferred the existing detection and chasing behavior to a 3D enemy model using the `Zombie` prefab.

The map now includes multiple instances of the `Zombie` prefab. Each zombie has an AI child containing `Sight.cs` and `EnemyFSM.cs`, while a NavMeshAgent on the parent controls movement across the baked navigation mesh.

`Sight.cs` checks for the player within 10 units and a viewing cone extending 60 degrees to either side of the enemy's forward direction. It searches the Player layer and checks for obstacles on the Default layer between the sensor and the player's collider center. The player must be within range, inside the viewing cone, and unobstructed for the enemy to detect them.

`EnemyFSM.cs` switches between `Stop` and `MoveToPlayer`. When the player is visible and more than 1.5 units away, the enemy updates its navigation destination to follow the player's current position. The NavMeshAgent handles pathfinding along walkable routes at a configured speed of 3.5 units per second. The enemy stops when the player is close enough or leaves its line of sight, and resumes chasing when the player is visible and outside the stopping distance again.

<a href="https://ibb.co/39GQPgVR"><img src="https://i.ibb.co/fzBLTjZD/image.png" alt="Zombies detecting and chasing the player in the map" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [3D Characters Zombie City Streets Lowpoly Pack - Lite](https://assetstore.unity.com/packages/3d/characters/humanoids/3d-characters-zombie-city-streets-lowpoly-pack-lite-277409) by CatBorg Studio, used for the zombie enemy model.

**Additional Weapons: Automatic Rifle and Burst SMG - Joshua**

For this iteration, we added an automatic rifle (AR) and a burst-fire SMG alongside the existing pistol, completing the three-weapon lineup. Each weapon has a first-person model and its own Bullet Spawn transform, allowing the projectile to originate from the weapon's muzzle. These additions provide three firing patterns for the gun inventory.

The rifle uses `AutomaticWeapon.cs` to fire continuously while the left mouse button is held. Its current fire rate is 10 shots per second, with the time of the next allowed shot tracked so firing does not depend on how many frames are rendered. The SMG uses `BurstWeapon.cs` to fire three projectiles per mouse press, with 0.08 seconds between shots and a 0.3-second cooldown after the burst. A new burst cannot begin while the current burst is firing or cooling down.

Both weapons reuse the bullet prefab, Rigidbody launch, and `ContactDamager.cs` damage system from the pistol. Each projectile currently deals 25 damage and is removed on contact or after its three-second lifetime. The weapon models and firing scripts are connected to the inventory so switching weapons changes both the visible gun and its firing behavior.

<a href="https://ibb.co/GvTF54zX"><img src="https://i.ibb.co/SXrJ34F2/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>
<a href="https://ibb.co/zVKhLNqB"><img src="https://i.ibb.co/YBv7KbH1/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>
<a href="https://ibb.co/Y42XzVYb"><img src="https://i.ibb.co/dsBtdH17/image.png" alt="Automatic rifle and burst SMG in the player's first-person view, including their projectile trails" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credit: [Low Poly Character Series 1 SWAT](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-series-1-swat-404966) by CASTLE BRAVO, used for the pistol, AR, and SMG models.

**Map: Outdoor Terrain and Environment - Jacob**

For this iteration, we developed the outdoor environment in `Assets/Scenes/Map.unity`, expanding the earlier layout design into a 3D scene. The environment includes forest ground, dirt paths and clearings, mountain surfaces, trees, and a perimeter boundary wall. Earth, moss, and exposed-stone surfaces give the terrain visual variety, while vegetation and other scenery establish the outdoor setting around the warehouse.

The map also includes the warehouse and its loading and storage areas, providing a destination for exploration. Ground and scenery collision support movement through the environment, and baked navigation data provides walkable routes for the enemies. Crates, health pickups, and zombies are placed in the scene so the existing mechanics can be used within the larger environment. Further houses, keypad clues, and visibility effects remain part of the later development plan.

<a href="https://ibb.co/r2pghrG0"><img src="https://i.ibb.co/QvHZVwFQ/image.png" alt="Outdoor map overview and player-level view showing the terrain, paths, forest, and warehouse approach" width="650" /></a>

Asset credits for the environment models and their accompanying textures:

* [Low-Poly Simple Nature Pack](https://assetstore.unity.com/packages/3d/environments/landscapes/low-poly-simple-nature-pack-162153) by JustCreate, used for trees, bushes, grass, stumps, and rocks.
* [Low Poly Nature - FREE Vegetation](https://assetstore.unity.com/packages/3d/vegetation/low-poly-nature-free-vegetation-134006) by Elcanetay, used for additional vegetation.
* [Poly_Low_Trees_Pack_FREE](https://assetstore.unity.com/packages/3d/vegetation/trees/poly-low-trees-pack-free-204089) by DinV Studio, used for fir trees, dead trees, and their color texture.
* [Low Poly Storage Pack](https://assetstore.unity.com/packages/3d/environments/urban/low-poly-storage-pack-101732) by Broken Vector, used for storage crates, barrels, pallets, and racks.
* [Low-poly Industrial Pack](https://assetstore.unity.com/packages/3d/props/low-poly-industrial-pack-397642) by Donthrukat, used for industrial scenery and its texture atlas.
* [Wooden House - Free - Low Poly](https://assetstore.unity.com/packages/3d/environments/wooden-house-free-low-poly-270889) by Acronym, used for the wooden house model and texture.

**Puzzle: Keypad and Warehouse Access - Joshua**

For this iteration, we added an interactive keypad to the `Warehouse` prefab and connected it to the entrance door. The keypad uses the imported Keypad FREE asset, giving the player a physical panel for entering the access code.

`KeypadInteractionFPV.cs` detects left-clicks on the keypad's buttons, while `KeypadButton.cs` animates each press and sends its value to `Keypad.cs`. The entered digits appear on the display, and pressing the keypad's Enter button checks the combination. An incorrect code produces a red display, a denied message, and a sound before clearing the input for another attempt. A correct code produces a green display, a granted message, and a confirmation sound.

The keypad's access-granted event calls `CabinDoor.OpenDoor()` on the warehouse door. The script rotates the door and its collider together through 90 degrees, opening the entrance and keeping it open after access is granted.

At this stage, the clues for the keypad code had not been spread across the map yet. We planned to place them once the map was more fleshed out so we could choose better hiding spots and make finding the clues part of exploring the environment. Their placement is covered in Project Part 3 below.

Clicking the keypad buttons can be difficult right now because we have not added a crosshair yet. We have not covered the UI portion of the course, so the crosshair is planned for a later iteration.

<a href="https://ibb.co/bjYPrBsK"><img src="https://i.ibb.co/LDB8CtxZ/image.png" alt="Keypad beside the warehouse entrance and the door opening after the correct code is entered" width="650" /></a>
<a href="https://ibb.co/93YLnfCj"><img src="https://i.ibb.co/x850hcRQ/image.png" alt="Keypad beside the warehouse entrance and the door opening after the correct code is entered" width="650" /></a>

<sub>This screenshot cannot show the full motion and behavior of the feature. Please test it in-game.</sub>

Asset credits: [Cabin Environment](https://assetstore.unity.com/packages/3d/environments/cabin-environment-98014) by Gregory Seguru, used for the warehouse building and entrance door; [Keypad FREE](https://assetstore.unity.com/packages/3d/props/electronics/keypad-free-262151) by Navarone, used for the interactive keypad puzzle.

### Connecting exploration, combat, and movement

**Environment: More Houses Around the Map - Jacob**

For this iteration, we added a farmhouse and surrounding farm buildings to `Assets/Scenes/Map.unity`, expanding the outdoor environment with another recognizable area to explore. We also added four waterfront dock houses to give the map more buildings and destinations along the water.

Each dock house connects to a separate interior scene: `HouseOne.unity`, `HouseTwo.unity`, `HouseThree.unity`, and `HouseFour.unity`. `HoldDoorInteraction.cs` lets the player enter by holding E for two seconds within two units of the entrance. Inside, the player releases E and holds it again near the door to return outside. The farmhouse and other farm buildings are part of the outdoor scene; the hold-E scene transitions are connected to the dock houses.

`DockHouseTravel.cs` loads the selected interior additively, temporarily disables the outdoor scene's active world objects, and moves the existing player to the interior's `EntranceSpawn`. This preserves the player's health and inventory along with the outdoor scene's state. Leaving restores the outdoor objects, returns the player to their previous position and rotation, and unloads the interior.

<!-- Replace the src below with a screenshot showing the added farmhouse and surrounding farm buildings. -->
<img src="https://i.ibb.co/MxNPNwwJ/image.png" alt="Image placeholder: added farmhouse and surrounding farm buildings in the outdoor map" width="650" />

<a href="Recordings/Room%20Changing.mp4">Watch the dock-house room changing demonstration (video)</a>

Asset credit: [Low-Poly Farm Pack](https://assetstore.unity.com/packages/3d/props/low-poly-farm-pack-395940) by Aletheia, used for the farmhouse and surrounding farm buildings added to the outdoor map.

**Combat: Enemy Hit Effects - Qingzhe**

For this iteration, we added `ZombieDamageEffects.cs` to give successful shots a visible impact response. `ContactDamager.cs` checks the projectile's traveled path and reports the hit point and surface normal through `Life.TakeProjectileDamage()`. The zombie's effect script listens for this projectile-hit event and creates a blood spray just outside the struck surface, facing outward from the impact.

When a zombie's health reaches zero, its depletion event calls `ZombieDamageEffects.Explode()`. This creates a burst of chunks around the visible body's center and removes the zombie. Both effects are independent of the enemy object, so they can finish after it disappears, and they are removed after four seconds. The death effect is protected against repeated calls.

<a href="Recordings/Enemy%20Hit%20Effect.mp4">Watch the enemy hit effect demonstration (video)</a>

Asset credit: [Blood Gush](https://assetstore.unity.com/packages/vfx/particles/blood-gush-73426) by RRFreelance, used for the blood-spray and chunk particle effects adapted into `Zombie Blood Spray` and `Zombie Death Chunks`, with materials adjusted for URP.

**Movement: Crouch and Slide - Joshua**

For this iteration, we added `PlayerCrouchSlide.cs` to let the player crouch and slide. Pressing C toggles crouching, which halves the player's capsule collider height, keeps the feet at ground level, and smoothly lowers the camera. Crouched movement is limited to 3 units per second. Before standing, the script checks for headroom so the player stays low beneath an obstacle and stands once there is enough space.

Pressing Left Ctrl while standing on the ground and holding a movement direction starts a slide. The player immediately crouches and slides in the current direction of travel, using the input direction when starting from rest. The current player prefab uses a starting speed of at least 25 units per second and reduces it over time until it reaches 10 units per second. The slide then ends and returns the player to their selected crouch or standing state, subject to available headroom. A one-second cooldown prevents consecutive slides. While standing on the ground, pressing Left Ctrl without directional input crouches instead. While crouched, pressing Left Ctrl requests standing, even with a movement direction held, and does not start a slide. C still toggles crouching, and both controls respect the headroom check.

<a href="Recordings/Crouch%20And%20Slide.mp4">Watch the crouch and slide demonstration (video)</a>

### Animation and atmosphere

**Player Locomotion and Weapon Handling - Qingzhe**

The Humanoid controller blends idle and directional walking clips by local movement velocity. Walking uses the player's movement force and horizontal drag settings. `PlayerBodyAnimation.cs` uses the actual crouch state to lower the body and keep the feet aligned with the locomotion pose, including under low ceilings.

A masked upper-body layer blends between a lowered carry and the Soldier pistol or rifle aim pose. Each weapon sits near the player's centerline, with wrist targets fitted to its grips and a slight outward bend at the elbows. The barrel points slightly left while walking or standing at rest. Firing raises it immediately and aligns the muzzle and projectile to the crosshair while checking for close cover.

The first-person camera shows the animated hands and closed sleeves. The sleeves follow the camera to keep the V shape through steep look angles. Other cameras see the character's full animation, including the head, body, and flashlight housing.

<a href="Recordings/Player%20Shooting%20Animation.mp4">Watch the player shooting animation (video)</a>

The movement clips come from [Human Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/human-basic-motions-free-154271), and the carry and aim poses come from [Human Soldier Animations FREE](https://assetstore.unity.com/packages/3d/animations/human-soldier-animations-free-340690). Both animation packs are by Kevin Iglesias. The player model is from [Low Poly Character Pack](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-pack-357288) by Floreswa.

**Outdoor Fog and Night Sky - Jacob**

`FlashlightFogRendererFeature.cs` uses camera depth to distinguish scenery from open air. The fog shader applies distance fog to trees, buildings, and terrain, and samples the night panorama where there is no surface. Haze softens the horizon, so the sky is visible when looking straight ahead and buildings and trees keep their silhouettes when looking up. The panorama uses the moonless night texture from [Fantasy Skybox FREE](https://assetstore.unity.com/packages/2d/textures-materials/sky/fantasy-skybox-free-18353).

<img src="https://i.ibb.co/v4KDd8Ph/image.png" alt="Night sky visible above the fog with opaque tree and building silhouettes" width="650" />

**Flashlight Mount and Beam - Qingzhe**

The flashlight housing sits beside the player's neck and is mounted to the player root, away from the animated shoulder. `PlayerBodyAnimation.cs` saves the mount's standing position and lowers it using the same crouch blend as the body. This keeps the flashlight at the right height through crouching and standing, even as the arms move to aim the weapon.

In `LateUpdate`, `FlashlightController.cs` finds a point 12 Unity units straight ahead of the first-person camera. It rotates the spotlight at the lens toward that point while the housing follows the mount's orientation. The spotlight reaches 35 units and uses a 32-degree inner cone and a 48-degree outer cone, which give the beam a bright center and a soft edge.

Pressing F toggles `IsOn` when the battery has charge. The controller enables or disables the spotlight and uses a `MaterialPropertyBlock` to set `_EmissionColor` on the bulb's material slot. Each flashlight instance controls its own bulb glow.

`FlashlightFogRendererFeature.cs` reads the scene's fog settings and gives the fog shader the spotlight's world position, direction, angles, and range. For each pixel showing a surface, the shader uses camera depth to find where that surface is. Inside the fully lit part of the cone, it uses 20% of the surface distance in the fog calculation, making the scenery easier to see. The effect tapers back to normal fog toward the edge and end of the beam.

The visible beam comes from a second calculation in the same shader. It finds the stretch of each camera ray that passes through the cone before hitting opaque scenery, then accumulates scattered light across 24 samples along that stretch. Both calculations use the same spotlight geometry, so the glow in the mist lines up with the light on surfaces as the player looks around.

<img src="https://i.ibb.co/C5BCX5t4/image.png" alt="Side view of the neck-mounted flashlight with both hands on the weapon" width="650" />

The housing and textures come from [Flashlight](https://assetstore.unity.com/packages/3d/props/electronics/flashlight-18972) by RRFreelance.

### Connecting the puzzles and final encounter

**Death Screen and Respawning - Joshua**

When the player's `Life` reaches zero, `GameSession.cs` deducts a life, plays the death cue, and pauses gameplay on the **You Died** screen. The player starts with three lives. The screen offers **Respawn** while a life remains and shows **Restart** and **Quit** after every death.

Respawning restores full health and returns the player to a walkable spot on the outdoor map. The respawn search checks for room to stand and avoids nearby enemies and the location of the last death. If the search finds no suitable spot, the player returns to the original spawn. **Restart** reloads the map for a fresh run.

<img src="https://i.ibb.co/DPNhbfVT/image.png" alt="You Died screen with Respawn, Restart, and Quit buttons" width="650" />

Asset credit: [Health & Damage System Sound Effects Pack](https://assetstore.unity.com/packages/audio/sound-fx/health-damage-system-sound-effects-pack-332120) by HoveAudio, used for the player death cue.

**Crate Puzzle and Generator Fuse - Joshua**

At the start of each run, `CrateManager.cs` selects one winning crate from the outdoor map. Before the puzzle is solved, breaking any other crate shows a directional hint toward that same crate for four seconds. Breaking the winning crate drops the generator fuse alongside its usual loot and stops future hints.

Walk over the fuse to collect it. `GeneratorPartPickup.cs` records the pickup so `PlayerHud.cs` updates **Fuse collected** from `0/1` to `1/1` above the gem counter. The fuse lets the player start the warehouse generator.

Go into the game and keep breaking crates and it will lead you to the correct one. You will see a fuse drop.

Asset credits for the crate puzzle

* [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913) by karboosx, used for the capacitor model adapted into the fuse pickup.
* [Metal Clink](https://pixabay.com/sound-effects/film-special-effects-metal-clink-415813/) by photos_ on Pixabay, trimmed for the fuse pickup sound.
* [Crash Crate](https://assetstore.unity.com/packages/3d/props/industrial/crash-crate-161268) by Arion Digital, used for the `BoxFall` crate-breaking sound.
* [Simple FX - Cartoon Particles](https://assetstore.unity.com/packages/vfx/particles/simple-fx-cartoon-particles-67834) by Synty Studios, used for the crate break particles and rubble.

**Parkour Puzzle - Jacob**

The parkour course in `Map.unity` combines fixed landings, narrow balance beams, and moving platforms. Players time jumps between platforms, ride sections that move sideways or vertically, and cross the final beam before descending to the shore.

`MovingParkourPlatform.cs` moves each platform back and forth on a repeating cycle. `PlayerMovement.cs` uses the platform's horizontal velocity to carry the player while grounded. The jump input also has a brief buffer before landing and a short grace period after leaving an edge, which makes jumps across platform edges more forgiving.

<img src="https://i.ibb.co/TM2CpFXm/image.png" alt="Parkour course showing its moving platforms and narrow balance beams" width="650" />

Asset credits for the parkour course

* [Wooden House - Free - Low Poly](https://assetstore.unity.com/packages/3d/environments/wooden-house-free-low-poly-270889) by Acronym, used for the worn floorboard texture on the decks and beams.
* [War FX](https://assetstore.unity.com/packages/vfx/particles/war-fx-5669) by Jean Moreno, used for the wood texture on the painted platform edges.

**Sound-Based Zombie Detection - Qingzhe**

`EnemyFSM.cs` listens for footsteps from `PlayerMovement.cs` while the player walks upright, and for gunshots from `WeaponAmmo.cs`. A zombie that hears either sound within twice its sight range uses its NavMeshAgent to investigate where the sound came from. If it sees the player along the way, it switches to a chase. Crouch-walking stays quiet, so the player can move near zombies without alerting them with footsteps.

A zombie that survives a bullet hit also investigates the shot's recorded origin. That location takes priority over other sounds until the zombie finishes investigating or sees the player.

Try moving running around and you will soon find a lot of zombie chasing you because moving sound attract them a lot.

Asset credits for the sounds tied to detection

* [Footsteps - Essentials](https://assetstore.unity.com/packages/audio/sound-fx/foley/footsteps-essentials-189879) by Nox_Sound, used for the player's walking sounds.
* [Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474) by SoundLab_1, used for the gunshot sounds.

**Warehouse Generator - Joshua**

The generator outside the warehouse starts unpowered. `DoorInteractionPrompt.cs` tells the player when the fuse is missing and shows the hold progress once they have it. Hold E within range to start the generator. Releasing E or stepping away resets the progress.

`WarehouseGenerator.cs` records the powered state, plays the startup sound, and begins a looping engine hum. `PowerLight.cs` uses that state to switch on the warehouse lights, including when the arena scene loads after the generator is already running.

<img src="https://i.ibb.co/Ymq6B7w/image.png" alt="Placeholder for the generator interaction prompt and the powered warehouse lights" width="650" />

Asset credits for the generator

* [Sci-Fi Styled Modular Pack](https://assetstore.unity.com/packages/3d/environments/sci-fi/sci-fi-styled-modular-pack-82913) by karboosx, used for the generator model.
* [Car start engine, start diesel engine, car start](https://pixabay.com/sound-effects/city-car-start-engine-start-diesel-engine-car-start-490819/) by 54789481 on Pixabay, trimmed for the startup cue.
* [Running Generator](https://pixabay.com/sound-effects/technology-running-generator-163754/) by l3hrja on Pixabay, used for the looping engine sound.

**Final Boss Encounter - Qingzhe**

Press E near the blue and red gems to collect them. The HUD tracks progress from `0/2` to `2/2`. The warehouse entrance shows how many gems are required while it is locked. Once both gems are collected, hold E to enter `Boss_Fight.unity` with the player's current health, weapons, and ammunition.

The arena door stays locked during the fight. If the player dies with lives remaining, Respawn returns them to the arena entrance. The boss has 300 health and follows the arena's baked NavMesh. `EnemyFSM.cs` triggers a battle cry on sight, then switches to a chase and a telegraphed melee attack that deals 25 damage. Defeating the boss opens **You Win** with **Restart** and **Quit**. Restart begins a new run with both gems back in the map.

<img src="https://i.ibb.co/fGzDkrCH/image.png" alt="Boss facing the player inside the warehouse arena" width="650" />

Asset credits for the boss encounter

* [Retro PSX Horror Puzzle Item Pack (Icon+LowPoly)](https://assetstore.unity.com/packages/3d/props/retro-psx-horror-puzzle-item-pack-icon-lowpoly-250188) by RetroGig, used for the blue and red quest gems.
* [Adobe Mixamo](https://www.mixamo.com/), used for the Skeletonzombie T Avelange boss model and its run, battle cry, melee attack, and death animations.
* [Zombie Monster Animations FREE](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/zombie-monster-animations-free-259680) by Kevin Iglesias, used for the boss idle animation.
* [Low-poly Industrial Pack](https://assetstore.unity.com/packages/3d/props/low-poly-industrial-pack-397642) by Donthrukat, used for the warehouse arena scenery and its texture atlas.
* [Blood Gush](https://assetstore.unity.com/packages/vfx/particles/blood-gush-73426) by RRFreelance, used for the boss hit effect.

**Reload Animation - Qingzhe**

Pressing R with room in the magazine and ammunition in reserve starts a reload. `WeaponAmmo.cs` tracks the reload's progress, and `PlayerBodyAnimation.cs` uses it to play and blend the upper-body reload animation. `FirstPersonArms.cs` and `FirstPersonWeapon.cs` keep the hands and weapon aligned in the first-person view as the pose changes.

The pistol, AR, and Burst SMG each use a 4.2-second reload. The HUD displays `Reloading...` during the animation, and the magazine and reserve counts update when the reload finishes.

Please load into the game to view the animation.

Asset credit: [Adobe Mixamo](https://www.mixamo.com/), used for the reload animation retargeted to the player's rig.

### Final submission

**In-Game World Map - Jacob**

Press M to open a top-down map of the outdoor area. The map shows landmarks such as the warehouse, farm, docks, and parkour route. Four marked search areas guide the player toward the paper clues for the warehouse keypad. `GameSession.cs` pauses gameplay while the map is open. Press M again to close it and resume.

<img src="https://i.ibb.co/WWwPpzgS/image.png" alt="Placeholder for the in-game map showing the four clue search areas" width="650" />

**Story Notes - Jacob**

We added a paper note to each of the four dock houses, the farmhouse, and the barn. The notes follow missing reporter Lena Mercer through her investigation and include accounts from a dockhand and a captive. Together, they connect the disappearances to the warehouse experiments.

Look at a nearby note and press E to lift it into view. Gameplay pauses while the note is open. Press Enter or Esc to close it. The paper material limits how brightly the flashlight can illuminate the page so the words stay readable in the world.

<img src="https://i.ibb.co/1GV01hd4/image.png" alt="Placeholder for a story note opened in one of the house interiors" width="650" />

**Ammunition System - Joshua**

`WeaponAmmo.cs` tracks the loaded magazine and reserve ammunition separately for the pistol, AR, and Burst SMG. Firing uses a loaded round, and reloading transfers rounds from the reserve into the magazine. The HUD shows both counts and displays **Reloading...** while a reload is in progress.

When a crate rolls a weapon the player already owns, it drops the matching ammunition. Press E near the pickup to add those rounds to that weapon's reserve. The three ammo pickup models use Unity primitives. After respawning, the player starts with the pistol and its default loadout of 12 rounds loaded and 36 in reserve.

<img src="https://i.ibb.co/PZ3pxP0h/image.png" alt="Placeholder for an ammo pickup and the magazine and reserve counts on the HUD" width="650" />

**Inventory Pause - Jacob**

Press Tab to open the inventory. `InventoryManager.cs` pauses gameplay and audio, disables the player's controls, and releases the cursor so the player can move items between the backpack and hotbar. Press Tab again or use the inventory's close button to return to play.

You can test this in game by pressing Tab and everything will freeze.

**Polished Main Menu - Qingzhe**

The game now opens in `Menu.unity` with the **Last Light** title and **Play** and **Quit** buttons. `MenuCamera.cs` cycles through three moving views of the outdoor environment and fades between them. A dark overlay keeps the title and buttons readable over the scenery.

**Play** loads `Map.unity` and begins the opening tutorial. The **Quit** button closes desktop builds and is hidden in the WebGL build.

<img src="https://i.ibb.co/fV2vRP5N/image.png" alt="Placeholder for the Last Light title screen and its moving scenery background" width="650" />
