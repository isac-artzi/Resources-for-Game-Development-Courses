# Activity 2.2: Grab, Count, Press

Week 3, Thursday · about 60 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-2-2.html)

**Why we do this.** Grabbing things and pressing buttons are the two actions that every VR game needs. You learn how to add both to any object.

**It helps with:** *Platform Compatibility Design*. The prototype must show movement, interaction with the world, and a menu.

**You will make:** an object that you can grab, and a button that makes something happen.

## Part A. Something to grab (15 min)

1. Open your **ElariaGame** scene.
2. Add a **Cylinder** (*GameObject > 3D Object*). Set Scale to 0.1, 0.2, 0.1. Set Position to 1, 1.2, 5.
3. Give it a color. Name it after something from your story: a torch, a potion, a key.
4. Click **Add Component** and add **XR Grab Interactable**.
5. Add a **Cube** under it as a table: Position 1, 0.45, 5, Scale 0.8, 0.9, 0.5.

**Check:** press Play. Your object rests on the table.

## Part B. A button that does something (20 min)

1. Choose **Elaria Kit > Topic 2 > Add Press Button**. Move it to Position 2, 1.2, 5.
2. Open the button in the Hierarchy and click **Label**. Change the text to `LIGHT`.
3. Add a light: *GameObject > Light > Point Light*. Position 1, 2.2, 5. Set Intensity to 5.
4. Click the button again. In the Inspector find **On Press** and click **+**.
5. Drag the **Point Light** from the Hierarchy into the empty box.
6. Click *No Function* and choose **GameObject > SetActive (bool)**. Leave the check box empty.
7. Press Play, walk to the button and left click it.

**Check:** the light goes out. You just connected an **event** to an **action**, and you did not write any code.

## Part C. Your own menu (10 min)

1. Click **Welcome Board > Words**. Change the text to the name of your game and one short sentence.
2. Click **Start Button > Label**. Change START to your own word.
3. Test it.

## Part D. In the headset (15 min)

1. Connect the headset. **File > Build Profiles > Build And Run**.
2. **Left stick:** walk. **Right stick forward:** teleport. **Right stick left or right:** turn.
3. Point at a button and squeeze the **grip**. Pick up your object the same way.

**Check:** you can press your button and carry your object to another place.

## You are done when

- A video of 30 to 60 seconds is in the **POST** column. It shows you grabbing your object and pressing your button.
- You wrote one line about what felt good, and one about what felt strange.

## If something goes wrong

| Problem | Try this |
|---|---|
| My object falls through the table | The table needs a *Box Collider*. A Unity cube has one. |
| The button does nothing | Look at *On Press*. The light must be in the box, and a function must be chosen. |
| I can see the light only on the floor | Move it closer to the table, or make *Range* bigger. |
| In the headset I grab from far away | That is normal. Unity lets you point and pull. |

---

Created by Isac Artzi
