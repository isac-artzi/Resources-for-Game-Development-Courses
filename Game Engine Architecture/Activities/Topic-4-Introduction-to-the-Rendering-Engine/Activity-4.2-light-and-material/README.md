# Activity 4.2: Light and Material

Week 8 · Friday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-4-2.html)

**Why we do this.** The same shape can look like plastic, stone or gold. Only three numbers and the light decide.

**It helps with:** *Rendering Engine*. If you choose *Shading Models* or *Lighting Techniques* as your topic, this is your test lab.

**You will make:** three materials, three lights, and before-and-after pictures.

## Part A. Three materials (20 min)
1. First, play with the sphere in the [lecture notes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/topic-4.html#s2). Then make these three materials in your scene:

| Material | Base color | Metallic | Roughness |
|---|---|---|---|
| Gold | yellow-orange | 1 | 0.25 |
| Red plastic | red | 0 | 0.4 |
| Old stone | gray-brown | 0 | 0.95 |

<details><summary><b>Unity</b></summary>

**Create > Material**. Unity uses **Smoothness**, and that is the opposite: Smoothness = 1 − Roughness. So gold has a Smoothness of 0.75.

</details>

<details><summary><b>Unreal</b></summary>

1. Right-click in the Content Browser: **Material**. Name it `M_Basic`. Open it.
2. Hold **V** and click for the color. Hold **S** and click two times for *Metallic* and *Roughness*. These are **parameters**. Connect all three, then **Apply** and **Save**.
3. Right-click `M_Basic` and choose **Create Material Instance**, three times. In each instance, check the boxes and type the numbers. An instance is faster than a new material.

</details>

<details><summary><b>Godot</b></summary>

Select a shape and choose **New StandardMaterial3D**. Set **Albedo > Color**, **Metallic > Metallic** and **Roughness > Roughness**. Right-click the material and choose **Save As**, so you can use it again.

</details>

## Part B. Three lights (20 min)
1. Take a screenshot now. This is your "before" picture.
2. Turn the sun, so the light comes from the side. Look at the shadows.
3. Add a **point light** with a warm color near an object. Add a **spot light** with a cool color from above.
4. Switch the lights off one by one. What does each light do for your scene?

<details><summary><b>Unity</b></summary>

**GameObject > Light**. If you do not see a difference, make **Intensity** and **Range** bigger.

</details>

<details><summary><b>Unreal</b></summary>

**Place Actors > Lights**. Lumen calculates light that bounces off the walls. Put a red wall next to a white object, and look at the white object.

</details>

<details><summary><b>Godot</b></summary>

Add an **OmniLight3D** and a **SpotLight3D**. Switch on **Shadow** for both. For bounced light, open the **WorldEnvironment** and switch on **SDFGI** (Forward+ only).

</details>

## Part C. A thing that glows (10 min)
1. Make one material that glows: a sign, a lamp, a crystal. Look for **Emission** (Unity, Godot) or **Emissive Color** (Unreal).
2. Does it really light up the things next to it? Put a small point light inside to help.
## Part D. Choose your topic (5 min)
1. Decide which topic you will write about: geometric transformations, rasterization, shading models, lighting techniques, or post-processing effects.
## You are done when
- Gold, plastic and stone look different, and you can say why.
- Your **POST** has a before picture, an after picture, and the topic you chose.
## If something goes wrong
| Problem | Try this |
|---|---|
| My gold is black or dark | Metal shows what is around it. Add a sky or an environment, and more light. |
| The light does nothing | Is it too far away? Make the range or attenuation radius bigger. |
| Unreal is very slow | Open **Settings > Engine Scalability Settings** and choose **Medium** or **Low**. |
| Godot: no SDFGI | It works only with the Forward+ renderer. Skip it. |

---

Created by Isac Artzi
