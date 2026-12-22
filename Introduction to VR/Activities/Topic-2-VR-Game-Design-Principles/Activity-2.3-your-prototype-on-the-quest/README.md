# Activity 2.3: Your Prototype on the Quest

Week 4, Tuesday · about 60 minutes · headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-2-3.html)

**Why we do this.** Things that work on a laptop do not always work in a headset. You test on the real device now, while the game is small and problems are easy to fix.

**It helps with:** *Platform Compatibility Design*. The rubric asks for notes from compatibility testing. You write them today.

**You will make:** a build on the Quest, and a filled-in test table.

## Part A. Check the settings (10 min)

1. Choose **File > Build Profiles**. Android must be the active platform.
2. Your **ElariaGame** scene must be at the top of the scene list.
3. Choose **Edit > Project Settings > XR Plug-in Management**. On the Android tab, **OpenXR** has a check mark.
4. Click **Project Validation**. Click **Fix All** if you see red items.
5. Choose **Project Settings > Player**. Write your team name in *Company Name* and your game's name in *Product Name*.

## Part B. Build and test (25 min)

1. Click **Build And Run** and put on the headset.
2. Copy this table into your Game Design Document, in the *Platform Compatibility Design* section.
3. Test every line. Write *yes* or *no*, and what you saw.

| Test on the Quest | Works? | What we saw, and what we changed |
|---|---|---|
| The app starts and I stand on the floor | | |
| My height feels right | | |
| I can walk with the left stick | | |
| I can teleport with the right stick | | |
| I can grab an object with each hand | | |
| I can press the START button | | |
| I can read all the words | | |
| I can play sitting down | | |
| The picture stays smooth when I turn fast | | |

## Part C. Change places (15 min)

1. Give your headset to a teammate or another team. Wipe the lenses and the face pad first.
2. Watch, and do not help. Write down where the person stops or looks confused.
3. Choose **one** thing to fix today. Fix it and build again.

## Part D. Write three sentences (10 min)

Finish these for your document:

- *"Our game runs on the Meta Quest 3. We tested ..."*
- *"We found that ... did not work, so we ..."*
- *"To bring the game to another platform, such as a PC headset, we would need to ..."*

## You are done when

- A picture of your filled-in table is in the **POST** column.
- You wrote one line: *"The biggest difference between the laptop and the headset was ..."*

## If something goes wrong

| Problem | Try this |
|---|---|
| The old scene opens on the Quest | Move *ElariaGame* to the top of the scene list and build again. |
| I am too tall, too short, or under the floor | Click *XR Origin* and set **Tracking Origin Mode** to *Floor*. |
| The build fails | Read the first red line in the Console. Copy it into your post, so others can help. |
| I cannot see the app | In the headset open *Library* and choose *Unknown Sources*. |

---

Created by Isac Artzi
