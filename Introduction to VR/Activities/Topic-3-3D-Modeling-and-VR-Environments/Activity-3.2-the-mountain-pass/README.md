# Activity 3.2: The Mountain Pass

Week 5, Thursday · about 60 minutes · laptop

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-3-2.html)

**Why we do this.** Fog, light and surface can change a feeling faster than any model. You use all three to make the second zone feel cold and high.

**It helps with:** *Environment Creation*. It asks for textures on your models, and for a place that people feel.

**You will make:** a cold, foggy mountain pass with a real ground texture.

## Part A. A real ground (15 min)

1. Open [ambientCG](https://ambientcg.com) or [Poly Haven](https://polyhaven.com/textures). Look for *snow*, *rock* or *gravel*.
2. Download the **1K** size. Bigger files make your game slow and look the same.
3. Unzip it and drag these two pictures into *Assets/Textures*: the one with **Color** (or *diff*) in its name, and the one with **NormalGL** (or *nor_gl*).
4. Make a new material and name it `PassGround`.
5. Drag the color picture into the small box next to **Base Map**. Drag the normal picture into the box next to **Normal Map**. If Unity shows *Fix Now*, click it.
6. Drag the material onto the floor of Zone 2. Set **Tiling** to 7 and 7, so the picture repeats.

**Check:** the ground looks like ground, not like one huge stretched photo.

## Part B. Rocks and height (15 min)

1. Add three to five big rocks. Use models, or stretched cubes with your new material.
2. Make the path narrow. A path of 2 meters feels tight but still works for walking.
3. Put the second artifact piece where the player sees it from far away.

## Part C. Fog and light (20 min)

1. Click **Zone 2 Mountain Pass**. Change **Fog Color** and **Fog Amount**. Walk in and look.
2. Try the *Fog explorer* in the lecture notes to see what a number does.
3. Click **Directional Light**. Set Rotation X to 15 for evening, or 60 for noon.
4. Change the color of the light: a little blue is cold, a little orange is warm.
5. Set **Change Seconds** in the zone to 4. A slow change feels natural.

**Check:** ask a classmate for one word about this place. Is it a word from your sketch?

## Part D. Compare (10 min)

1. Take a picture with your best settings.
2. Set Fog Amount to 0 and take the same picture again.

## You are done when

- Both pictures are in the **POST** column.
- You wrote one line: *"We wanted people to feel ..., so we ..."*

## If something goes wrong

| Problem | Try this |
|---|---|
| I see no fog | You must be inside the zone. The fog changes only when the player walks in. |
| Everything is white | Fog Amount is too high. Stay below 0.12. |
| The ground is blurry | Make Tiling bigger. |
| The ground looks like shiny plastic | In the material set **Smoothness** to about 0.1. |

---

Created by Isac Artzi
