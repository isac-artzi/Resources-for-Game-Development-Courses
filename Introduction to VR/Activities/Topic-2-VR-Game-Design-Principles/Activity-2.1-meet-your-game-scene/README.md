# Activity 2.1: Meet Your Game Scene

Week 3, Tuesday · about 60 minutes · laptop

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-2-1.html)

**Why we do this.** Today you get the empty world that becomes your team's game. You walk through it, change numbers in scripts, and see what happens. That is how most people learn to program.

**It helps with:** *Platform Compatibility Design*. The scene you build today is the start of the prototype you hand in.

**You will make:** one scene with three empty zones: forest, mountain pass and ruins.

**Download first:** [ElariaKit.zip](https://github.com/isac-artzi/Resources-for-Game-Development-Courses/raw/main/Introduction%20to%20VR/Activities/Elaria-Kit/ElariaKit.zip). Unzip it. **You need** your `MyVR_...` project from Week 2.

## Part A. Build the scene (10 min)

1. Open your `MyVR_...` project.
2. Drag the folder **ElariaKit** into *Assets*. Wait until Unity finishes.
3. At the top, open the new menu **Elaria Kit > Topic 2 > Build Game Scene**.
4. In the Hierarchy, open the objects one by one: *Zone 1*, *Zone 2*, *Zone 3*, *Artifact Piece 1*, *Welcome Board*.

**Check:** in the Scene window you see three floors in a row, with walls around them.

## Part B. Walk through it on the laptop (10 min)

1. Press **Play** and click once in the Game window.
2. Walk with **W A S D**. Hold the **right mouse button** and move the mouse to look around.
3. Point the middle of the view at the green START button and **left click**. The board goes away.
4. Find all three pieces. Left click to collect each one. The last one is in the small room at the end.

**Check:** the sign near the start says *3 of 3*.

## Part C. Change numbers, see what happens (20 min)

A script has **variables**: boxes with a name and a value. In the Inspector you can change them without writing code.

1. Click **Artifact Piece 1**. Change **Turn Speed** to 300. Press Play and look.
2. Change **Float Height** to 0.5. What is different?
3. Click **Zone 2 Mountain Pass**. Change **Fog Amount** to 0.2 and walk in. Then try 0.03.
4. Click **Quest Log**. Change **Pieces Needed** to 2. What does the sign say when you find two?
5. Choose the values you like best. Remember: change them when the game is **stopped**.

## Part D. Read some code (15 min)

1. In the Project window open **ElariaKit > Scripts** and double-click **QuestLog**.
2. Find the line `PiecesFound++;`. It means *add one*.
3. Find the line that starts with `if`. Say in your own words what it asks and what happens then.
4. In the line with `sign.text`, change the words `Artifact pieces:` to your own words. Save. Go back to Unity and test.

**Check:** the sign shows your words.

## You are done when

- A screenshot of your scene with your own sign text is in the **POST** column.
- You wrote one line: *"I changed ... and then ..."*

## If something goes wrong

| Problem | Try this |
|---|---|
| No *Elaria Kit* menu | There is a red error in the Console. If it says that *XR.Interaction* does not exist, you are not in the VR template project. |
| I cannot walk | Click inside the Game window first. |
| A piece does not react to a click | Go closer. You can reach 4 meters. |
| The sign words did not change | Save the script (Ctrl/Cmd + S), then wait until Unity finishes loading. |

---

Created by Isac Artzi
