# Activity 1.1: Your First Unity App

Week 1, Tuesday and Thursday · about 55 minutes · laptop only

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-1-1.html)

**Why we do this.** You learn to move around in Unity, add objects, give them color and weight, and use a script.

**It helps with:** *Re-imagining an Experience in Virtual Reality* (due the end of Week 2). That report needs mock views, and a mock view is made of exactly these things: simple shapes, sizes and colors.

**You will make:** a floor, a ball that falls, a cube that jumps, and a shape that spins.

**Download first:** [Bouncer.cs](https://raw.githubusercontent.com/isac-artzi/Resources-for-Game-Development-Courses/main/Introduction%20to%20VR/Activities/Topic-1-Introduction-to-VR/Activity-1.1-your-first-unity-app/Scripts/Bouncer.cs) and [Spinner.cs](https://raw.githubusercontent.com/isac-artzi/Resources-for-Game-Development-Courses/main/Introduction%20to%20VR/Activities/Topic-1-Introduction-to-VR/Activity-1.1-your-first-unity-app/Scripts/Spinner.cs). Right-click each link and choose *Save link as*. The names must stay exactly the same.

## Part A. Make the project (10 min)

1. Open **Unity Hub**. Click **New project**.
2. At the top, choose your **6.3 LTS** version.
3. Choose the **Universal 3D** template. Name the project `FirstApp_YourLastName`, with no spaces.
4. Click **Create project**. The first time is slow. This is normal.
5. Find the five windows: Hierarchy, Scene, Game, Inspector, Project.
6. Practice looking around: hold the **right mouse button** in the Scene window and move the mouse.

**Check:** you can click *Main Camera* in the Hierarchy and see its details in the Inspector.

## Part B. Floor, ball and cube (15 min)

1. In the top menu choose **GameObject > 3D Object > Plane**. This is the floor.
2. In the Inspector, set its **Position** to 0, 0, 0.
3. Add a **Sphere** the same way. Set Position to -1, 3, 0.
4. Add a **Cube**. Set Position to 1, 1, 0.
5. Click the Sphere. In the Inspector click **Add Component**, type `Rigidbody`, press Enter.
6. Press **Play** (the triangle at the top). The ball falls.
7. Press **Play again to stop**. Always stop before you make changes.

**Check:** the ball falls and stops on the floor.

## Part C. Color (5 min)

1. In the Project window, right-click in *Assets* and choose **Create > Material**. Name it `Blue`.
2. In the Inspector, click the color box next to **Base Map** and pick a blue.
3. Drag the material from the Project window onto the cube.
4. Make a second color for the ball.

## Part D. Make things move (15 min)

1. In the Project window, right-click in *Assets*, choose **Create > Folder**, and name it `Scripts`.
2. Drag `Bouncer.cs` and `Spinner.cs` from your computer into that folder. Wait until Unity finishes loading.
3. Drag **Bouncer** onto the Cube in the Hierarchy. Unity adds a Rigidbody for you.
4. Press Play. Click once inside the Game window, then press **Space**. The cube jumps.
5. Stop. Change **Jump Force** in the Inspector to 10 and try again.
6. Add a **Capsule** at Position 0, 1, 2. Rotate it: set Rotation X to 45. Drag **Spinner** onto it.
7. Press Play. Change **Degrees Per Second** while it runs, and watch.

**Check:** you can say what happens when the number gets bigger.

## Part E. Make it yours (10 min)

1. Change at least three things: a color, a size, a number.
2. Drag the cube from the Hierarchy into the Project window. Now it is a **prefab**. Drag it back into the scene three times.
3. Save with **Ctrl + S** (Windows) or **Cmd + S** (Mac).
4. Record a video of 30 to 60 seconds. Windows: press **Windows + Alt + R**. Mac: press **Shift + Cmd + 5**.

## You are done when

- Your video is in the **POST** column. It shows the ball falling, the cube jumping and the shape spinning.
- Under it you wrote three short lines: what I did, what works, what does not work yet.

## If something goes wrong

| Problem | Try this |
|---|---|
| Red message in the Console | Read the first red line. Often the file name and the script name are different. Download the script again. |
| I cannot add a script to an object | There is a red error somewhere. Unity waits until you fix it. |
| Space does nothing | Click inside the Game window first. Then check that Bouncer is on the Cube. |
| My changes disappeared | You made them while the game was playing. Stop first, then change. |
| Everything is pink | The template is wrong for these materials. Make a new project with *Universal 3D*. |
| I cannot find my object | Click its name in the Hierarchy, move the mouse over the Scene window, press **F**. |

---

Created by Isac Artzi
