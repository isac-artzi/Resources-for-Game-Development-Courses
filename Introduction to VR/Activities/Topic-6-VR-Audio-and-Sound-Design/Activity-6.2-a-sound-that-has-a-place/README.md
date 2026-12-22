# Activity 6.2: A Sound That Has a Place

Week 11, Thursday · about 55 minutes · headset with headphones

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-6-2.html)

**Why we do this.** Some sounds come from one point: a fire, a river, a voice. In VR you can use them to pull the player in the right direction, without an arrow.

**It helps with:** *Sound Design*. It asks for **spatial audio**: sound with a direction and a distance.

**You will make:** at least three sounds that come from exact places.

## Part A. One sound, one place (15 min)

1. Choose **Elaria Kit > Topic 6 > Add Sound Source**. Move the blue ball into the forest, next to the first artifact piece.
2. Press Play. Walk around it. Turn your head. The sound moves from ear to ear.
3. Look at the **Audio Source** in the Inspector:

| Setting | What it means |
|---|---|
| Spatial Blend | 0 = from everywhere, 1 = from this place |
| Min Distance | closer than this, it does not get louder |
| Max Distance | farther than this, you do not hear it |

4. Set **Spatial Blend** to 0. Play. What is lost? Set it back to 1.

## Part B. How far should it reach? (10 min)

1. Set **Max Distance** to 5. When do you start to hear it?
2. Set it to 14. Better? A sound that leads the player should reach the path.

**Check:** a person on the path hears the sound and turns to it.

## Part C. Give your world three voices (20 min)

1. Think of three things in your world that make a sound: a fire, water, the guide who hums, the artifact.
2. Find or choose a sound for each one. Put the sound source inside that object.
3. For sounds that play again and again, check **Loop**.
4. Click the **Mesh Renderer** of the blue balls and switch it off. Players should not see them.

## Part D. Close your eyes (10 min)

1. Build and run. Stand at the start and close your eyes.
2. Point at a sound. Open your eyes. Were you right?
3. Test with two more people. Write down how many were right.

## You are done when

- A video with sound is in the **POST** column.
- You wrote: *"... of 3 people pointed in the right direction."*

## If something goes wrong

| Problem | Try this |
|---|---|
| I hear it equally everywhere | Spatial Blend is 0. Set it to 1. |
| I cannot tell where it comes from | Use a sound with many high tones, like a bell or a bird. Deep sounds are hard to find. |
| It sounds the same on the left and on the right | Use headphones, and put them on the right way around. |
| The tone jumps when I walk fast | Set **Doppler Level** to 0. |

---

Created by Isac Artzi
