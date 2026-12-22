# Activity 2.3: Build a Player From Parts

Week 5 · Wednesday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-2-3.html)

**Why we do this.** Engines do not have one giant "player". A player is a thing with small parts: a picture, a shape, a movement, a health value. You can use every part again.

**It helps with:** *GamePlay Feature Mechanic Implementation*, step 4, and the Component pattern in Topic 5.

**You will make:** a player in your *CoinGame* that is built from at least four parts.

## Part A. Add the player (25 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. In *CoinGame*, add a Square. Name it *Player*. Scale (0.5, 0.5, 1).
2. Add a **Box Collider 2D** and a **Rigidbody 2D** (Gravity Scale 0).
3. Add the scripts `Mover2D` from [Activity 1.3](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-3.html) and `PlayerHealth` from [Activity 1.4](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-4.html).
4. In `PlayerHealth`, change `20, 20` in the function `OnGUI` to `20, 110`. Now the text is below the score.
5. Play. Press **Space**, then move.

</details>

<details><summary><b>Unreal</b></summary>

1. Use `BP_Player` from [Activity 1.3](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-3.html), or copy it into this project.
2. Click **Add** in the Components panel, and look at the long list. Every entry is a part.
3. Add the variable `Health` from [Activity 1.4](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-4.html) if you do not have it.
4. Add a **Rotating Movement** component. Press **Play**. You did not write any code for it!
5. In the Content Browser, choose **Blueprint Class > Actor Component**. Name it `BPC_Health`. Move the variable `Health` into it. Add `BPC_Health` to `BP_Player`.

</details>

<details><summary><b>Godot</b></summary>

1. In *CoinGame*, add an **Area2D** called *Player*. Add the children **Sprite2D** (`icon.svg`, scale 0.4) and **CollisionShape2D** (rectangle).
2. Put `player_health.gd` from [Activity 1.4](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-4.html) on *Player*.
3. Add *Player* to the group `player` (**Node** panel > **Groups**).
4. Right-click *Player* and choose **Save Branch as Scene**. Now the player is a part that you can use in every level.
5. Press **F6**, then **Space**, then move.

</details>

## Part B. Take the parts away (10 min)
1. Switch off one part, play, and write down what is missing. Switch it on again. Do this for four parts.

| I switched off | What still works? | What is missing? |
|---|---|---|
| the picture | | |
| the collision shape | | |
| the movement script | | |
| the health script | | |
## Part C. Use a part again (15 min)
1. Make an *Enemy* with **some** of the same parts. It has a picture and health, but no keyboard movement.
2. Make one new small part by yourself, for example "turns slowly" or "goes left and right". Put it on **two** different things.
## You are done when
- The player only moves in the state Playing.
- Your **POST** has a screenshot of the list of parts, and the table.
- You can finish this sentence: *With parts it is easy to ..., because ...*
## If something goes wrong
| Problem | Try this |
|---|---|
| The player does not move | Is the game in the state Playing? Press **Space** first. |
| Unity: the player falls | Set **Gravity Scale** to 0. |
| My new part does nothing | Does it use *delta time*? Without it, small numbers are too small to see, or much too big. |

---

Created by Isac Artzi
