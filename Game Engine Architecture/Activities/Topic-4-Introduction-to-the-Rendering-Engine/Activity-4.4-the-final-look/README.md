# Activity 4.4: The Final Look

Week 9 · Friday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-4-4.html)

**Why we do this.** Post-processing changes the finished picture, like a filter on a photo. A little is beautiful. A lot hides your work.

**It helps with:** *Rendering Engine*, Part 3: the README and a video of two to three minutes. It is due this Sunday.

**You will make:** a scene with its own mood, and a plan for your video.

## Part A. Switch it on (15 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Choose **GameObject > Volume > Global Volume**. In the Inspector, click **New** next to **Profile**.
2. Click **Add Override > Post-processing** and add **Bloom**, **Vignette** and **Color Adjustments**. Check the box in front of each value that you change.
3. Select the camera and check **Post Processing**.

</details>

<details><summary><b>Unreal</b></summary>

1. In **Place Actors > Volumes**, add a **Post Process Volume**.
2. In its Details, check **Infinite Extent (Unbound)**. Now it works everywhere.
3. Open **Bloom**, **Exposure**, **Image Effects > Vignette** and **Color Grading**. Check the box in front of each value that you change.

</details>

<details><summary><b>Godot</b></summary>

1. Select the **WorldEnvironment** node and open its **Environment**.
2. Switch on **Glow**, try another mode under **Tonemap**, and switch on **Adjustments** for brightness, contrast and saturation.
3. For depth of field, select the camera and add **Attributes > New CameraAttributesPractical**.

</details>

## Part B. One mood (15 min)
1. Choose one word: *cozy, cold, scary, dreamy, old*.
2. Change only **three** values until your scene feels like this word.
3. Show the scene to another team. Which word do they say?
## Part C. Too much (5 min)
1. Set every value to the maximum and take a screenshot. This is a good slide for your video: "What not to do".
2. Go back to your good values.
## Part D. Prepare the video (20 min)
1. Fill in this plan. A video of 2 to 3 minutes has only about 300 words!

| Time | We show | We say |
|---|---|---|
| 0:00–0:20 | the scene | who we are, and which rendering topic we chose |
| 0:20–1:10 | our topic, on and off | how it works |
| 1:10–1:50 | our table from last class | what we measured, and what it means |
| 1:50–2:20 | the best view | what we learned |

2. Practice once with a clock.
## Part E. Check the README (5 min)
1. It needs: how to run the project, the GitHub link, the video link, and where your models and textures come from.
## You are done when
- You have a picture with post-processing and one without, from the same place.
- Your **POST** has both pictures, your word, and your video plan.
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: no effect at all | Is **Post Processing** checked on the camera? Is the box in front of the value checked? |
| Unreal: only an effect in one corner | Check **Infinite Extent (Unbound)**. |
| Bloom makes everything white | Lower the intensity, or make the light weaker. |
| The midterm is this week | Use the cards in the [lecture notes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/topic-4.html#s4). |

---

Created by Isac Artzi
