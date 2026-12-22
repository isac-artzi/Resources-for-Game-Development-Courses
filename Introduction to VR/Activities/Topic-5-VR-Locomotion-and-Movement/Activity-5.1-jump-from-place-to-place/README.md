# Activity 5.1: Jump From Place to Place

Week 9, Tuesday · about 55 minutes · headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-5-1.html)

**Why we do this.** Teleporting is the most comfortable way to move in VR, because the player's view never slides. You learn to decide **where** people may land.

**It helps with:** *Movement Mechanics*. It asks for teleportation that feels comfortable.

**You will make:** good landing places in all three zones.

## Part A. Try it with open eyes (10 min)

1. Build and run your game. Push the **right stick forward**. You see a curved line.
2. Point at the floor and let go of the stick. You are there.
3. Point at a wall, a tree, the sky. What does the line look like when you cannot land?

## Part B. Where may people land? (15 min)

Every floor has a **Teleportation Area**. The player can land only on objects that have one.

1. Click **Zone 2 > Floor**. Find *Teleportation Area* in the Inspector.
2. Add a flat rock that is easy to stand on. Give it a *Teleportation Area* too.
3. In that component find **Interaction Layer Mask** and choose **Teleport**. Without this the line does not see your rock.
4. Test: you can land on the rock.
5. Now think the other way. Is there a place where people should **not** land, such as water or a deep hole? Put an object there **without** a Teleportation Area.

## Part C. A perfect landing (15 min)

A **Teleportation Anchor** is one exact spot. It can also turn the player to look in the right direction.

1. Choose **GameObject > XR > Teleportation Anchor**. Put it in front of the guide.
2. Set its **Interaction Layer Mask** to *Teleport*.
3. Set **Match Orientation** to *Target Up And Forward*.
4. Turn the anchor so that its blue arrow points to the guide.
5. Make one more anchor in front of the puzzle.

**Check:** when you land there, you look at the guide without turning.

## Part D. Test (15 min)

1. Ask two people to go from the start to the ruins **only by teleporting**.
2. Count how often each person lands in a bad place.
3. Write one rule for your document: *"Players can land on ..., but not on ..., because ..."*

## You are done when

- A video is in the **POST** column. It shows one free teleport and one anchor.
- Your rule is under the video.

## If something goes wrong

| Problem | Try this |
|---|---|
| The line never turns to its *good* color | Interaction Layer Mask must be *Teleport*. The object also needs a Collider. |
| I land inside a tree | Move the tree, or put an anchor near it. |
| The anchor turns me the wrong way | Rotate the anchor. Look for the blue arrow in the Scene window. |
| I want to test on the laptop | Use the XR Interaction Simulator from Activity 1.2. The simple laptop mode of the kit cannot teleport. |

---

Created by Isac Artzi
