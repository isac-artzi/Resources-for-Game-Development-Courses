# Activity 5.2: Walk and Turn

Week 9, Thursday · about 55 minutes · headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-5-2.html)

**Why we do this.** Walking with the stick feels natural, but it can make people sick: the eyes move and the body does not. You find a speed and a turn that most people like.

**It helps with:** *Movement Mechanics*. It asks for smooth movement with little motion sickness.

**You will make:** walking and turning with numbers that you tested.

**Before you start:** stop at the first strange feeling. Warm face, dizzy, stomach: headset off, sit down, look far away. Never test for more than five minutes without a break.

## Part A. Find the parts (10 min)

1. In the Hierarchy open your XR Origin and find **Locomotion**. Under it are **Move**, **Turn** and **Teleportation**.
2. Click **Move** and find **Move Speed**. It is in meters per second.
3. Click **Turn** and find the **Snap Turn Provider** with **Turn Amount**, in degrees.

## Part B. Speed (15 min)

1. Test three speeds: **1**, **2** and **4**. Build once for each, or use the settings board from next week.
2. For each speed, walk from the start to the ruins and back.
3. Fill in:

| Speed | How it felt, 1 to 5 | Seconds to the ruins |
|---|---|---|
| 1 m/s | | |
| 2 m/s | | |
| 4 m/s | | |

**Check:** you can say which speed is the best mix of *comfortable* and *not boring*.

## Part C. Turning (10 min)

1. Set **Turn Amount** to 30, then 45, then 90. Try each one.
2. *Snap turn* jumps in steps. *Smooth turn* slides. Most people feel better with snap turn.
3. Write down your choice and why.

## Part D. Help the player's body (15 min)

Choose two:

- **Something steady:** add big things that do not move, such as mountains or towers. The eyes can hold on to them.
- **Short ways:** make the path a little shorter, so people walk less.
- **Rest place:** add a bench or a quiet spot with a nice view.
- **No surprises:** remove everything that moves the player without a stick.

## You are done when

- Your speed table is in the **POST** column.
- You wrote your final speed and turn, and one thing you added for comfort.

## If something goes wrong

| Problem | Try this |
|---|---|
| I walk through walls | The wall needs a Collider. |
| I cannot find *Move* | Type `Move` in the search box at the top of the Hierarchy. |
| The left stick does nothing | Check that the *Move* object is switched on, and that you did not turn off walking on a settings board. |
| I feel sick | Stop. Do not try again today. Write the notes, and let a teammate test. |

---

Created by Isac Artzi
