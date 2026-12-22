# Activity 6.2: Draw the Game From Outside

Week 12 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-6-2.html)

**Why we do this.** You cannot see the code of the game. But you can watch it, and think about which parts it must have. This is called reverse engineering.

**It helps with:** *Game Engine Survey*, Part 2: the original architecture diagram and three core features.

**You will make:** an architecture diagram of your game.

## Part A. Watch like a detective (15 min)
1. Watch five minutes of gameplay without sound. Write down everything that moves, changes or counts.
2. Watch two minutes **with** sound. What do you hear, and what starts each sound?
3. For each thing, write which part of the engine does the work: rendering, physics, animation, audio, input, AI, UI, network, saving.
## Part B. One second of the game (10 min)
1. Choose one moment, for example "the player hits an enemy".
2. Write down everything that happens, in the correct order. You will be surprised how long the list is.
## Part C. Draw it (25 min)
1. Draw three layers: **this game**, **the engine**, **the platform**.
2. Put the three core features into the top layer. Connect each one with the engine parts that it uses.
3. Mark where you think that a **pattern** is used: State for the enemy, Observer for the health bar, Factory for the monsters, Pool for the bullets.
4. Use two colors: one for "we know this, we have a source", and one for "we think this".
## Part D. Questions (10 min)
1. Another team asks three questions about your drawing. Where you cannot answer, you have found your next research question.
## You are done when
- The diagram has three layers, three features, and two colors.
- Your **POST** has the diagram and one sentence that starts with *We think ..., because ...*
## If something goes wrong
| Problem | Try this |
|---|---|
| It looks like the diagram in the textbook | Then it shows an engine, and not **your game**. Add the features of your game with their real names. |
| We are not sure if it is correct | That is why we have the second color. An honest "we think" is good science. |

---

Created by Isac Artzi
