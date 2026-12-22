# Activity 4.1: The Guide Speaks

Week 7, Tuesday · about 60 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-4-1.html)

**Why we do this.** Your world needs someone who tells the player what to do. You learn where to put words in VR, so people can read them without pain.

**It helps with:** *UI and Interaction Design*. It asks for menus and dialogue boxes.

**You will make:** a guide who talks to the player.

## Part A. Write the lines first (10 min)

1. On paper, write three to five lines for your guide.
2. Each line has **12 words or less**. Read them out loud. Cut what you do not need.
3. The first line says *who I am*. The last line says *what you must do now*.

## Part B. Add the guide (15 min)

1. Open **ElariaGame**. Choose **Elaria Kit > Topic 4 > Add Guide**.
2. Click **Guide**. In the Inspector open **Lines**. Set the number of lines and type your text.
3. Press Play. Walk to the guide. The panel appears when you are closer than 3 meters.
4. Click **NEXT** and read all your lines.
5. Give the guide a better body. Use a model from Kenney or Quaternius, or shapes. Put it under *Guide* in the Hierarchy and hide *Body*.

**Check:** a classmate reads your lines and tells you what to do in the game.

## Part C. Can people read it? (20 min)

1. Build and run. Stand 1, 2 and 3 meters from the panel.
2. Is the panel at eye height, or a little below? People should not look up for long.
3. Change what does not work: the position of **Speech Panel**, the **Character Size** of *Words*, or the length of your lines.
4. Look at your **Welcome Board** too. Fix it the same way.

## Part D. Make something happen (10 min)

1. Click **Guide** and find **On Finished**. Click **+**.
2. Choose something that happens after the last line. For example, drag in a light and choose *GameObject > SetActive*, with the box checked.

**Check:** something in the world changes after the last line.

## You are done when

- A video is in the **POST** column. The player meets the guide and reads all lines.
- You wrote one thing that you changed after you saw it in the headset.

## If something goes wrong

| Problem | Try this |
|---|---|
| The panel never appears | You are too far away. Make **Talk Distance** bigger. |
| The words are outside the panel | The line is too long. Make two lines. |
| I press NEXT and nothing happens | Point at the button and squeeze the **grip**, not the trigger. |

---

Created by Isac Artzi
