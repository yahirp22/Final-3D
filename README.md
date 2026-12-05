# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
ONe Problem that I encountered during the project was having the movement be all funky. Whenever I would move the player would bounce up and down in frustrasting fashion. I was orignally planning on leaving it but I went back to the code to Identify where the problem was. The Rigidbody had originally been able to keep uncontrolled movement and vertical velocity. So i chaned it to making the horizanotal velocity being reset every frame to moveSpeed * Movedirection. Now the vertical velocity is zero when grounded so that the player only moves upward if they are jumping.

### Milestone 2
One Problem I had was working out bugs like the objects inside my katamari ball growing with my katamari. I had to go back in my code where the katamari ball would grow when objects entered the list and had it so that the ball grew sepereatly from the objects inside it.

## Playtesting Reports
### Milestone 1
#### Report 1
TODO.

#### Report 2
TODO.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
