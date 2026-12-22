# Activity 2.4: Finish a Game

Week 5 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-2-4.html)

**Why we do this.** A small game that is finished teaches you more than a big game that is not. Today you add a goal and a danger.

**It helps with:** *GamePlay Feature Mechanic Implementation*. After today you have the core. Then add your own special mechanic, the README and the video.

**You will make:** a complete little game: collect five coins and do not touch the red zones.

## Part A. Coins (20 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Add a **Circle**: yellow, scale (0.3, 0.3, 1). Add a **Circle Collider 2D** and check **Is Trigger**.
2. Put this script on it:

→ [`Unity/Collectible.cs`](./Unity/Collectible.cs)

3. Drag the coin from the Hierarchy into the Project window. Now it is a **prefab**. Drag five coins into the scene.

</details>

<details><summary><b>Unreal</b></summary>

1. Make an Actor Blueprint `BP_Coin` with a **Sphere** (small, yellow) and a **Sphere Collision**. Set the Sphere's collision to **No Collision**.
2. In `BP_Player`, add a variable `Score` (Integer).
3. In `BP_Coin`, build:

| Node | Setting |
|---|---|
| On Component Begin Overlap (Sphere Collision) | gives you *Other Actor* |
| Cast To BP_Player | Object = *Other Actor* |
| Set Score | `Score` + 1 |
| Print String | `Score` |
| Destroy Actor | self |

4. Put five coins into the level. When `Score` is 5, print "VICTORY".

</details>

<details><summary><b>Godot</b></summary>

1. Make a new scene with an **Area2D** as the root. Add a **Sprite2D** (small, with a yellow **Modulate**) and a **CollisionShape2D** (circle). Save it as `coin.tscn`.
2. Put this script on the root:

→ [`Godot/collectible.gd`](./Godot/collectible.gd)

3. Open your game scene and drag `coin.tscn` into it five times.
4. Check that *Player* is in the group `player`.

</details>

## Part B. Danger (10 min)
1. Add two or three red zones from [Activity 1.4](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-1-4.html).
2. When health is 0, the state changes to **Game Over**. You have everything you need: find the place in the health script, and call the function that changes the state.
## Part C. Make it nice (15 min)
1. Choose **two**: a sound for a coin · a coin that turns · a background · a harder level · a text that explains the keys.
2. Every action of the player needs an answer that you can **see or hear**.
## Part D. Let others play (15 min)
1. Change places with another team. Play their game. Do not ask questions.
2. Write down one thing that was fun, and one thing that was not clear.
3. Put your project on GitHub. The [Git and GitHub guide](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/tools/github-guide.html) shows how.
## You are done when
- Somebody who never saw your game can win it **and** lose it.
- Your **POST** has a video (one minute or less) and the link to your GitHub project.
## If something goes wrong
| Problem | Try this |
|---|---|
| The coin does not disappear | Unity: is **Is Trigger** checked? Does the player have `PlayerHealth` and a Rigidbody 2D? Godot: is the player in the group `player`? |
| One coin counts two times | The player has two collision shapes. Remove one. |
| I do not know how to start Game Over | Unity: `GameManager.Instance.ChangeState(GameManager.GameState.GameOver);` Godot: `get_tree().call_group("game", "change_state", 3)`. States are counted from 0, so 3 is GAME_OVER. |
| My project is too big for GitHub | You need a `.gitignore` file. The guide explains it. |

---

Created by Isac Artzi
