# Activity 4.2: A Belt for Treasure

Week 7, Thursday · about 55 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-4-2.html)

**Why we do this.** In VR an inventory does not need a menu. The player can put things on a belt, like a real person. That is easier to learn than any list.

**It helps with:** *UI and Interaction Design*. It asks for an inventory system.

**You will make:** a belt with three pockets.

## Part A. Add the belt (10 min)

1. Choose **Elaria Kit > Topic 4 > Add Belt with 3 Pockets**.
2. Open **Belt** in the Hierarchy. Each pocket has an **XR Socket Interactor**. A socket holds the object that you let go near it.
3. Build and run. Look down. The belt is in front of your waist.

## Part B. Use it (15 min)

1. Pick up an artifact piece. Hold it near a pocket. You see a ghost of the piece.
2. Let go. The piece stays in the pocket.
3. Walk, teleport and turn. The belt comes with you.
4. Take the piece out again.

**Check:** you can carry all three pieces to the end of the world.

## Part C. Make it fit (15 min)

1. Give the headset to a taller and to a shorter person. Is the belt in a good place for both?
2. Change **Below Eyes** and **In Front** on the Belt. Test again. Write down the numbers that work for most people.
3. Try it while you sit. What must change?
4. Change the color of the pockets, so people notice them.

## Part D. Teach the player (10 min)

People do not look down by themselves.

1. Add a line to your guide: *"Look down. Your belt can carry three things."*
2. Test with someone who has not seen the belt. Do not help.

## You are done when

- A video is in the **POST** column. You put a piece in a pocket, walk, and take it out.
- You wrote your two numbers for the belt, and why.

## If something goes wrong

| Problem | Try this |
|---|---|
| The piece does not stay in the pocket | Let go closer to the pocket. Or make the **Radius** of its Sphere Collider bigger, for example 0.12. |
| The belt is inside my body | Make **In Front** bigger. |
| The floor or the table jumps into the pocket | Only objects with *XR Grab Interactable* can do that. Remove it from things that should stay. |
| No headset today | Do Part D and Part C on paper: draw where the belt should be for a sitting and a standing player. |

---

Created by Isac Artzi
