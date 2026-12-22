# Activity 4.3: The Stone Puzzle

Week 8, Tuesday · about 60 minutes · laptop, then headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-4-3.html)

**Why we do this.** A good puzzle makes people feel smart. You build one, give a hint, and connect it to a door.

**It helps with:** *UI and Interaction Design*, and the *Puzzles* part of your Game Design Document.

**You will make:** three stones that open the door to the last piece.

## Part A. Add the puzzle (10 min)

1. Choose **Elaria Kit > Topic 4 > Add Stone Puzzle and Door**.
2. Press Play and go to the ruins. The door to the small room is closed.
3. Press the stones: **STAR, SUN, MOON**. The door opens.
4. Press a wrong stone. What do you see?

## Part B. Make it your puzzle (20 min)

1. Click **Stone Puzzle**. **Right Order** holds three numbers: 2, 0, 1. The first stone is number 0, the second is 1, the third is 2.
2. Choose a new order that fits your story.
3. Change the words on the stones (*Label*), and their shape or color.
4. Put a **hint** somewhere in the forest or in the pass: a picture, three colored rocks, or a line from the guide.

**Check:** the hint and the right order match.

## Part C. Read the script (10 min)

1. Open **StonePuzzle** and find `PressStone`.
2. Follow it with your finger for a right stone, then for a wrong stone.
3. Finish this sentence: *"If the number is right, then ... , else ..."*

## Part D. Is it too hard? (20 min)

1. Let two people try it. Say only: *"Open the door."*
2. Write down how long each person needs, and what they say.
3. Less than 20 seconds: too easy. More than 3 minutes: too hard, or the hint is hidden too well.
4. Change one thing and test again.

## You are done when

- A video of someone solving your puzzle is in the **POST** column.
- You wrote: *"Person 1 needed ... Person 2 needed ... So we changed ..."*

## If something goes wrong

| Problem | Try this |
|---|---|
| The door does not open | Click *Stone Puzzle* and look at **On Solved**. The *Door* must be there, with *SlidingDoor.Open*. |
| Nobody understands the hint | Put it closer to the door, or let the guide say it. |
| The door opens into my wall | Click *Door* and change **Move By**. 0, -2.45, 0 means *down into the floor*. |
| The stones are too high for a sitting player | Move *Stone Puzzle* down a little. |

---

Created by Isac Artzi
