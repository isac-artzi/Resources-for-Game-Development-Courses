# Activity 5.3: Two Patterns That Run

Week 11 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-5-3.html)

**Why we do this.** First we build the skeleton and test it. The beautiful game comes later. So we find mistakes when they are still small.

**It helps with:** *Design Pattern Implementation Project*, Part 2: the code.

**You will make:** a test scene with a working Factory and a working Observer, and the start of your own game.

## Part A. The example (25 min)
1. Build this small test. Keys **1**, **2**, **3** create enemies. **Space** hits all of them.

<details><summary><b>Unity</b></summary>

1. Make a Square with the script `Enemy`, turn it into a prefab, and delete it from the scene.

→ [`Unity/Enemy.cs`](./Unity/Enemy.cs)

2. Make an empty object *Factory* with this script. Drag the prefab into the slot.

→ [`Unity/EnemyFactory.cs`](./Unity/EnemyFactory.cs)

3. Make an empty object *Score* with this script:

→ [`Unity/ScoreBoard.cs`](./Unity/ScoreBoard.cs)

4. Make an empty object *Test* with this script. Drag *Factory* into the slot.

→ [`Unity/PatternTest.cs`](./Unity/PatternTest.cs)

</details>

<details><summary><b>Unreal</b></summary>

1. Make an Actor Blueprint `BP_Enemy` with a Cube, and the variables `Health` and `Points` (Integer). For both, check **Instance Editable** and **Expose on Spawn**.
2. In `BP_Enemy`, click **+** next to **Event Dispatchers** and name it `Died`. This is the **Observer** pattern. Add an input `Points` (Integer).
3. Add a function `TakeHit`: `Health` − 10 → **Branch** (`Health` <= 0) → **Call Died** (with `Points`) → **Destroy Actor**.
4. Make an Enumeration `E_Enemy`: Grunt, Runner, Boss.
5. Make an Actor Blueprint `BP_Factory` with a function `CreateEnemy` (input `Type`, output an enemy). Use **Switch on E_Enemy**, and **Spawn Actor** `BP_Enemy` with other numbers for each type. This is the **Factory** pattern.
6. Put `BP_Factory` into the level. In the Level Blueprint, for the key **1**: `CreateEnemy` (Grunt) → **Bind Event to Died** → a custom event that adds the points to `Score` and prints it.
7. For the **Space Bar**: **Get All Actors of Class** (`BP_Enemy`) → **For Each Loop** → `TakeHit`.

</details>

<details><summary><b>Godot</b></summary>

1. Make a scene with a **Node2D** as the root and a **Sprite2D** (`icon.svg`, scale 0.4). Put this script on the root, and save it as `enemy.tscn`.

→ [`Godot/enemy.gd`](./Godot/enemy.gd)

2. Make a new 2D scene. Add a **Node** called *Factory* with this script. Drag `enemy.tscn` into the slot.

→ [`Godot/enemy_factory.gd`](./Godot/enemy_factory.gd)

3. Add a **Label** with this script. Choose *Factory* in the slot.

→ [`Godot/pattern_test.gd`](./Godot/pattern_test.gd)

</details>


2. Test: press 1, 2, 3 and then Space. The score is 3, and the boss is still there. Why?
3. Do the **TODO**: add your own enemy type. How many files did you change? That is the point of a Factory.
4. Add a second listener, for example a sound or a message. Did you have to change *Enemy*? That is the point of an Observer.
## Part B. Your own game (30 min)
1. Now write the skeleton for **your** two patterns. Use `Debug.Log`, `Print String` or `print` as a test, before you add pictures.
2. Then add the most important action of your game. Pictures and sounds come last.
3. Write a comment at the top of each file: which pattern is it, and why do we use it?
## Part C. Push (5 min)
1. Push your work to GitHub with a message that says what you did: `Add factory for three enemies`.
## You are done when
- The example works, with your own enemy type.
- In your own game, at least one pattern works.
- Your **POST** has a screenshot of the running patterns and the GitHub link.
## If something goes wrong
| Problem | Try this |
|---|---|
| The score does not change | Nobody listens. Unity: is `ScoreBoard` in the scene? Unreal: did you bind the event? Godot: look for the line with `connect`. |
| Unity: an error after I change the scene | Always unsubscribe in `OnDisable`, like in the example. |
| Unity: *NullReference* in PatternTest | The slot **Factory** is empty. |
| Godot: *Could not find type Enemy* | Save all scripts. The line `class_name Enemy` must be there. |

---

Created by Isac Artzi
