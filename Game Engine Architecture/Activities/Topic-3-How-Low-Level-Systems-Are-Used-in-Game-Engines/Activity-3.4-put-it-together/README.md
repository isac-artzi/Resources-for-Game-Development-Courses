# Activity 3.4: Put It Together

Week 7 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-4.html)

**Why we do this.** Today is a workshop. You connect the pool, the cache and the measurements, and you leave with most of your assignment done.

**It helps with:** *Explore Memory Management in Game Engines*. It is due this Sunday.

**You will make:** one project with a pool and a cache, a README, and an outline of your report.

## Part A. One project (20 min)
1. Put the pool and the cache into **one** project.
2. Use a texture from your cache on something that you can see, for example the floor.
3. Add short comments in your **own** words: where does the game take memory, and where does it give memory back?
## Part B. README (15 min)
1. Create a file `README.md` in your project. Copy these headings, and fill them in:

```
# Memory Lab
## Team
## Engine and version
## How to run it (step by step)
## What to press
## Results (our two tables)
## What we learned
```

2. Ask another team to follow your steps. Where do they stop? Fix this line.
3. Push everything to GitHub.
## Part C. Outline of the report (20 min)
1. Write three bullet points for each question. Full sentences come later.

<details><summary><b>Unity</b></summary>

- How does Unity clean up memory? Search for *garbage collection* in the Unity Manual.
- What does `Resources.UnloadAsset` do, and what does `Destroy` do?
- What is fragmentation, and why does a pool help?

</details>

<details><summary><b>Unreal</b></summary>

- Unreal has a garbage collector for its own objects (UObjects), and normal C++ memory for everything else. Search for *Unreal object handling*.
- What is the difference between a hard reference and a soft reference?
- What is fragmentation, and why does a pool help?

</details>

<details><summary><b>Godot</b></summary>

- Godot counts references for resources and other *RefCounted* objects. Nodes are different: you must free them. Search for *RefCounted* and *queue_free* in the Godot documentation.
- What are orphan nodes? Look at **Debugger > Monitors**.
- What is fragmentation, and why does a pool help?

</details>

## Part D. Check (5 min)
1. Compare your work with the assignment and its rubric. Write down what is still missing, and who does it.
## You are done when
- Another team can run your project with only the README.
- Your **POST** has the GitHub link and your list "still missing".
## If something goes wrong
| Problem | Try this |
|---|---|
| We have two projects with different engines | Choose one. The other one is still good material for your report. |
| GitHub says that a file is too big | You pushed files that the engine creates. Add a `.gitignore`. See the [guide](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/tools/github-guide.html). |

---

Created by Isac Artzi
