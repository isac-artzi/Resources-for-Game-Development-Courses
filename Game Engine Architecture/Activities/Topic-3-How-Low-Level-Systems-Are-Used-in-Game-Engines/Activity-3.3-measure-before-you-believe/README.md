# Activity 3.3: Measure Before You Believe

Week 7 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-3.html)

**Why we do this.** "I think it is faster" is not enough. A professional changes one thing, measures, and writes down the number.

**It helps with:** *Explore Memory Management in Game Engines*, Part 2, step 4: performance tests before and after.

**You will make:** two tables with your own measurements, and three sentences about them.

## Part A. Add a meter (10 min)
1. Open *PoolLab* and add a frame meter.

<details><summary><b>Unity</b></summary>

Put this script on any object in the scene:

→ [`Unity/FrameMeter.cs`](./Unity/FrameMeter.cs)

Open **Window > Analysis > Profiler** too, and look at **GC Allocated In Frame** in the Memory module.

</details>

<details><summary><b>Unreal</b></summary>

Press **Play**, open the console, and type `stat unit`. You see the time of one frame in ms. Type `stat unitgraph` to see the worst frames as peaks. For memory, type `stat memory`.

</details>

<details><summary><b>Godot</b></summary>

Add a **Label** with this script:

→ [`Godot/frame_meter.gd`](./Godot/frame_meter.gd)

Open **Debugger > Monitors** too. There you see the number of nodes and the memory as curves.

</details>

## Part B. Pool against no pool (20 min)
1. Set the spawner to **500** bullets per second. For the pool, use a start size of **1600** (Unreal: 1600 in the loop and in the `%`, and 0.002 seconds for the timer).
2. Measure each way for at least 20 seconds. Use the **second** result, because the start is always slow.

| | Average ms | Worst ms | Objects created |
|---|---|---|---|
| Without pool | | | |
| With pool | | | |

3. Look at the **worst** frame. The player feels the worst frame, not the average.
4. No big difference? Good laptops are fast. Use 2000 bullets per second and a pool of 6500. Write down what you see, also when the result surprises you.
## Part C. One picture, four sizes (20 min)
1. Take your biggest picture. Change its settings, and write down the size in memory.

<details><summary><b>Unity</b></summary>

Select the picture. Change **Max Size**, **Compression** and **Generate Mipmap**, then click **Apply**. The preview at the bottom of the Inspector shows the size in memory.

</details>

<details><summary><b>Unreal</b></summary>

Open the texture. Change **Maximum Texture Size**, **Compression Settings** and **Mip Gen Settings**. Read **Resource Size** in the Details panel.

</details>

<details><summary><b>Godot</b></summary>

Select the picture and open the **Import** tab next to the scene tree. Change **Compress > Mode** (Lossless or VRAM Compressed), **Mipmaps > Generate** and **Process > Size Limit**, then click **Reimport**. Double-click the picture to see its size in memory.

</details>


| Version | Size | Compressed? | Mipmaps? | MB in memory |
|---|---|---|---|---|
| A | full | no | no | |
| B | full | yes | no | |
| C | full | yes | yes | |
| D | half | yes | yes | |

2. Compare your numbers with the calculator in the [lecture notes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/topic-3.html#s3).
## Part D. Write it down (10 min)
1. Finish these three sentences: *The pool helped / did not help, because ... · The cheapest picture that still looks good is version ... · Next time I would measure ...*
## You are done when
- Both tables are full.
- Your **POST** has both tables and the three sentences.
## If something goes wrong
| Problem | Try this |
|---|---|
| All results say 16.7 ms (or 8.3 ms) | V-Sync is on. Unity: open the Game view menu and switch off **VSync**. Unreal: type `r.VSync 0` and `t.MaxFPS 0`. Godot: **Project Settings > Display > Window > V-Sync Mode > Disabled**. |
| The numbers jump up and down | Close other programs. Connect the power cable. Measure again. |
| The pool gives a warning | Make the start size bigger: bullets per second × lifetime. |

---

Created by Isac Artzi
