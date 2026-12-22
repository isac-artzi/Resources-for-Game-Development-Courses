# Activity 5.1: The Messy Game

Week 10 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-5-1.html)

**Why we do this.** A game with 4,000 lines in one file still works, until somebody wants to change it. Patterns are names for good solutions that others found before you.

**It helps with:** *Design Pattern Implementation Project*, Part 1: the game concept and at least two patterns.

**You will make:** a small game idea, and a map that shows where two patterns help.

## Part A. Four problems (15 min)
You are new in a small studio. The last programmer left. You have two weeks to add three enemies. This is what you find:

1. *The shooting code also changes the ammo text, the ammo bar, the reload sign and the sound.*
2. *Every enemy type is built with eight copied lines. In one copy somebody forgot a line, so this enemy stands still.*
3. *The player moves only `if not dead and not paused and not in menu and not in cutscene`.*
4. *Everything is in one file. Two people cannot work at the same time.*

1. For each problem, talk about it for two minutes: What will go wrong next month?
2. Match each problem with a pattern from the [lecture notes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/topic-5.html#s1): **Observer**, **Factory**, **State**, **Component**.
## Part B. Three small ideas (15 min)
1. Write down three very small game ideas. Think of *Pong with power-ups*, not of an open world.
2. Give points from 1 to 5, and take the winner.

| | Can we build it in two weeks? | Does it need two patterns? | Will people see the patterns in a video? |
|---|---|---|---|
| Idea 1 | | | |
| Idea 2 | | | |
| Idea 3 | | | |
## Part C. The pattern map (25 min)
1. Draw your game with boxes: player, enemies or things, score, sound, game manager.
2. Choose **two** patterns. Color the boxes that belong to each pattern.
3. For each pattern, finish this sentence: *We use ... for ..., because without it we would have to ...*
## Part D. A second opinion (5 min)
1. Show your map to another team. Can they find the two patterns? Is the idea small enough?
## You are done when
- You have one idea, two patterns, and a reason for each.
- Your **POST** has the map and the two sentences.
## If something goes wrong
| Problem | Try this |
|---|---|
| We cannot find a second pattern | Every game has states: menu, playing, game over. Start with **State**. |
| Our idea is too big | Remove things until you can explain the game in one sentence. |
| We want to use all five patterns | Two that work are better than five that do not. |

---

Created by Isac Artzi
