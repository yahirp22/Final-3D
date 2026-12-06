# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
ONe Problem that I encountered during the project was having the movement be all funky. Whenever I would move the player would bounce up and down in frustrasting fashion. I was orignally planning on leaving it but I went back to the code to Identify where the problem was. The Rigidbody had originally been able to keep uncontrolled movement and vertical velocity. So i chaned it to making the horizanotal velocity being reset every frame to moveSpeed * Movedirection. Now the vertical velocity is zero when grounded so that the player only moves upward if they are jumping.

### Milestone 2
One Problem I had was working out bugs like the objects inside my katamari ball growing with my katamari. I had to go back in my code where the katamari ball would grow when objects entered the list and had it so that the ball grew sepereatly from the objects inside it.

## Playtesting Reports
### Milestone 1
#### Report 1
Hello! Your build is fine but there's some things I noticed with the build. The Katamari ball is gets too big when it collects even small objects. The music in the background cuts out occasionally so I think you need to set your Audio generator with loop. Also, the mass amounts of grass objects make it hard to see any of the geckos.

#### Report 2
TODO.

### Milestone 2
#### Report 1
Hello, I playtested your build! I think everything seems to be working for the most part except for these few elements:
- NPCs do not delete when colliding with something after being ejected from the Katamari.
- The background music appears to consistently cut out shortly after starting, and does not reactivate until you restart the game.
- The explosion SFX does not play when the NPC collides with something after being ejected from the Katamari.

Also, I think the way you add the explosion VFX is by creating a Particle System GameObject and applying the "Mat_ExplosionParticles" material to the GameObject by clicking and dragging it from the Project window to the Inspector (when selecting the Particle System GameObject.) Anything past that point is dependent on how you choose to have the particle effect render/play, which should be manipulated from the Particle System menu.
#### Report 2
Hi! Your build seems to be working fine, except for some issues. 
 I get a little note on the top of the screen "ReferenceError: unityProfiler is not defined", but I don't know if that's relevant on your side or my side. 
Your music cuts out after a while. (I would assume this is because it isn't looped)
The NPC gameobject is not deleted after it hits something and is supposed to explode. 
Additionally, you need to add more obstacles. In Milestone 1, it says to have "multiple different obstacles". 

In regards on how to add an explosion vfx, you should create a ParticleSystem, and add the provided explosion material in the assets (or you could make your own). Then, you should tweak the particlesystem settings to your liking, and add an audiesource to play an explosion sound (that is also provided, or you can make your own). Then you make it a prefab, and attach it to your script componenets on the NPCS.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)
