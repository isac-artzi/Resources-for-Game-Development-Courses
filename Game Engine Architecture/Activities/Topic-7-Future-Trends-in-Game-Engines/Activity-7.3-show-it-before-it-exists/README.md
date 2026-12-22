# Activity 7.3: Show It Before It Exists

Week 15 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-7-3.html)

**Why we do this.** You do not need the finished feature. You need a picture and a small test that make people say: "Now I understand it."

**It helps with:** *New Technology Feature Proposal*, Part 3: the diagram and prototype.

**You will make:** a small prototype or a fake screenshot, and a diagram with inputs and outputs.

## Part A. Real or fake? (5 min)
1. Make two lists: parts that we can **really build** today, and parts that we **pretend**. Both are allowed. But you must say which is which.
## Part B. Build the real part (30 min)
1. Build the smallest version that shows the idea. These tricks help:

<details><summary><b>Unity</b></summary>

- A slider in the Inspector can play the role of a sensor: write `[Range(0, 1)] public float stress;`
- Your `GameManager` from Topic 2 can already show different states.
- Use **OnGUI** text for things that do not exist yet.

</details>

<details><summary><b>Unreal</b></summary>

- An **Instance Editable** variable can play the role of a sensor.
- **Print String** and a simple widget can show what the feature would do.
- A **Material Instance** changes the look of the world with one number.

</details>

<details><summary><b>Godot</b></summary>

- `@export_range(0, 1) var stress := 0.0` can play the role of a sensor.
- A **Label** can show what the feature would do.
- A small tool panel is possible, too: in Godot the editor itself is made of nodes.

</details>


2. Take three screenshots: before, during and after.
3. Draw arrows and short texts on the screenshots. Mark the pretended parts with the word **CONCEPT**.
## Part C. The diagram (20 min)
1. Draw: **what goes in** → **what the feature does** → **what comes out**.
2. Show which engine parts it talks to, and what changes in the game.
3. Add one arrow for the case that something goes wrong. What happens without internet, or without a microphone?
## Part D. Test it (5 min)
1. Show the picture for ten seconds. Then ask: "What does the feature do?" The answer tells you what to fix.
## You are done when
- Your **POST** has the diagram, and one annotated screenshot.
- Every pretended part has the word CONCEPT on it.
## If something goes wrong
| Problem | Try this |
|---|---|
| The prototype does not work | Then show it as a fake, with the word CONCEPT, and explain the plan. That is allowed. |
| The diagram has 20 boxes | Keep five. Put the details into the text. |

---

Created by Isac Artzi
