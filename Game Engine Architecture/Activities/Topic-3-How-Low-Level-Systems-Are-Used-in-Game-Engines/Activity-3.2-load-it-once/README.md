# Activity 3.2: Load It Once

Week 6 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-2.html)

**Why we do this.** Pictures need more memory than anything else in most games. A cache remembers what is already loaded, so nothing is loaded twice.

**It helps with:** *Explore Memory Management in Game Engines*, Part 2, steps 1 and 2: loading, unloading and reusing textures.

**You will make:** a small texture cache with counters that prove that it works.

## Part A. Prepare pictures (10 min)
1. Get four pictures in different sizes. Free ones: [kenney.nl](https://kenney.nl/assets) or [ambientcg.com](https://ambientcg.com).
2. Give them simple names: small letters, no spaces. Example: `ground`, `wall`, `sky`, `icon`.
3. Put them into the correct folder:

<details><summary><b>Unity</b></summary>

Make a folder with the exact name `Resources` inside `Assets`. Put the pictures there: `Assets/Resources/ground.png`.

</details>

<details><summary><b>Unreal</b></summary>

Drag the pictures into a folder `Textures` in the Content Browser. Unreal turns them into Texture assets.

</details>

<details><summary><b>Godot</b></summary>

Make a folder `textures` in the FileSystem panel, and drag the pictures into it.

</details>

## Part B. Build the cache (25 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Make an empty GameObject called *Cache* and put this script on it:

→ [`Unity/TextureCache.cs`](./Unity/TextureCache.cs)

2. Make a second empty GameObject called *Tester* with this script:

→ [`Unity/CacheTester.cs`](./Unity/CacheTester.cs)

3. Select *Tester*. Open **Texture Names**, press **+** four times, and type your names **without** `.png`.
4. Press **Play**, and press **L** three times.

</details>

<details><summary><b>Unreal</b></summary>

1. In the **Level Blueprint**, add a variable `Names`: an Array of **Soft Object Reference** to **Texture 2D**. Choose your four textures. A *soft* reference knows the name, but does not load the picture.
2. Add a variable `Cache`: Type **Texture 2D** (Object Reference), as an **Array**. Add two Integers: `Loads` and `Hits`.
3. Build this for the key **L**:

| Node | Setting |
|---|---|
| Keyboard event: L → For Each Loop | Array = `Names` |
| Is Valid (Soft Object Reference) → Branch | Is this texture in memory already? |
| True | `Hits` + 1 |
| False | **Load Asset Blocking** → Cast To Texture2D → **Add** to `Cache` → `Loads` + 1 |
| Completed → Print String | `Loads` and `Hits` |

4. Press **Play**, and press **L** three times. The array `Cache` keeps the textures in memory.

</details>

<details><summary><b>Godot</b></summary>

1. Make a new 2D scene with a **Label**. Put this script on it:

→ [`Godot/texture_cache.gd`](./Godot/texture_cache.gd)

2. In the Inspector, open **Texture Names** and add your names **with** the ending: `ground.png`.
3. Press **F6**, and press **L** three times.

</details>

## Part C. Read the numbers (15 min)
1. You pressed L three times with four pictures. How many loads do you expect? How many hits? Check it.
2. Press **C** to clear, and then **L** again. Which number changes now? Why?
3. Write a name with a mistake on purpose. Read the error message. It tells you which names exist.
## Part D. Talk about it (10 min)
1. When should a game load a picture: at the start, before each level, or at the moment you need it? Find one good and one bad thing about each answer.
## You are done when
- Your numbers are 4 loads and 8 hits (with four pictures, and L pressed three times).
- Your **POST** has a screenshot of the numbers and your answer from Part D.
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: *I cannot find ...* | Read the names in the message. Is the folder called `Resources` with a big R? Did you type `.png`? Remove it. |
| Unity: the memory number is 0 | Press **L** first. |
| Godot: *I cannot find ...* | In Godot you **do** type the ending, for example `ground.png`. |
| Unreal: only hits and no loads | The editor keeps textures that you opened. Restart the editor and try again. |

---

Created by Isac Artzi
