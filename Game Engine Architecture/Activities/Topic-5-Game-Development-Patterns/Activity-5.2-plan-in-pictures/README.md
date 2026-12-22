# Activity 5.2: Plan in Pictures

Week 10 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-5-2.html)

**Why we do this.** Changing a drawing takes ten seconds. Changing code takes an hour. So we make our mistakes on paper.

**It helps with:** *Design Pattern Implementation Project*, Part 2: the pseudocode.

**You will make:** two diagrams, pseudocode, and a GitHub project that is ready for the code.

## Part A. A diagram for each pattern (20 min)
1. Draw one box for every class or script. Write the name on top, then the data, then the actions.
2. Connect the boxes with arrows, and write a word on each arrow: *creates*, *tells*, *has*.
3. An example for Observer:

```
+----------------+   tells    +-------------+
| Enemy          | ---------> | ScoreBoard  |
| health         |            | score       |
| TakeDamage()   | ---------> | Sound       |
| event Died     |   tells    +-------------+
+----------------+
```

4. Check: does *Enemy* know the word "ScoreBoard"? With Observer it should **not**. It only says "I died".
## Part B. A state diagram (10 min)
1. Draw the states of your game, like in [Activity 2.2](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-2-2.html). Every arrow gets a word.
## Part C. Pseudocode (20 min)
1. Write the most important action of your game in plain steps. Use no engine words.

```
WHEN the timer rings:
    ask the FACTORY for an enemy of type "runner"
    put it at a random place

WHEN an enemy has 0 health:
    the enemy says "I died"                (OBSERVER)
    the score board adds the points
    the sound player plays a sound
```

2. Read it to a person from another team. Do they understand it?
## Part D. The project on GitHub (10 min)
1. Make a new project in your engine, and put it on GitHub with the correct `.gitignore`. See the [guide](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/tools/github-guide.html).
2. Make a folder `docs`. Put your diagrams and the pseudocode there.
3. Every team member makes one small change and pushes it. Now you know that it works for everybody.
## You are done when
- The diagrams, the pseudocode and the project are on GitHub, and everyone pushed once.
- Your **POST** has the link and one picture.
## If something goes wrong
| Problem | Try this |
|---|---|
| Our boxes all point to each other | Then something knows too much. Can it send a message instead? |
| We start to write real code | Stop! Write what happens, not how you type it. |
| Git shows a *conflict* | Read the page about conflicts in the guide. Then decide who works on which file. |

---

Created by Isac Artzi
