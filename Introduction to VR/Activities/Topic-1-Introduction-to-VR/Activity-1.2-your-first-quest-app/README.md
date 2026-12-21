# Activity 1.2: Your First Quest App

Week 2, Tuesday · about 60 minutes · laptop and headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-1-2.html)

**Why we do this.** You put your own app on your own headset. Every milestone in this course uses these same steps, so it is worth learning them slowly once.

**It helps with:** the **videos** in both Week 2 assignments, which you may record in the headset, and with every later milestone, which must run on the Quest.

**You will make:** a VR room where you can look around, move, and pick up a cube that you added.

**Bring:** a charged headset, a USB-C **data** cable, and a verified Meta account.

**Keep this project.** You use it again on Thursday.

## Part A. Make a VR project (10 min)

1. In **Unity Hub** click **New project** and choose your **6.3 LTS** version.
2. Choose the **VR** template. If you see a download button, click it first.
3. Name the project `MyVR_YourLastName`, with no spaces. Click **Create project**.
4. If a tutorial window opens, you can close it.
5. In the Project window open **Assets > Scenes** and double-click **SampleScene**.

**Check:** you see a room in the Scene window, and *Complete XR Origin* or *XR Origin* in the Hierarchy. That is your player.

## Part B. Add your own cube (10 min)

1. Choose **GameObject > 3D Object > Cube**.
2. Set its **Scale** to 0.2, 0.2, 0.2. That is 20 centimeters, a good size for a hand.
3. Set its **Position** to 0, 1.2, 0.6. That is in front of the player. When the app starts, the cube drops to the floor. That is gravity working.
4. Click **Add Component** and add **XR Grab Interactable**. Unity also adds a Rigidbody.
5. Give the cube a color, as you did last week. Save.

**Check:** the Inspector of your cube shows *Box Collider*, *Rigidbody* and *XR Grab Interactable*.

## Part C. Turn on developer mode (5 min)

1. Turn on the headset. Open the **Meta Horizon** app on your phone.
2. In the app tap the **headset icon**, tap your headset, then **Headset Settings**, then **Developer Mode**. Switch it on.
3. Connect the headset to the laptop with the cable.
4. **Put the headset on.** A message asks to *Allow USB debugging*. Choose **Always allow from this computer**.

**Check:** you saw the message *inside* the headset. If not, unplug the cable and plug it in again.

## Part D. Send it to the headset (25 min, mostly waiting)

1. In Unity choose **File > Build Profiles**.
2. Click **Android** in the list, then **Switch Platform**. Wait. This can take several minutes.
3. In the same window, find **Run Device** and choose your Quest. Click *Refresh* if it is not there.
4. Choose **Edit > Project Settings > XR Plug-in Management > Project Validation**. If you see red items, click **Fix All**.
5. Go back to Build Profiles and click **Build And Run**. Name the file `first`. The first build is slow.
6. When Unity finishes, put on the headset. Your app starts by itself.

**Check:** you can turn your head, point at your cube, hold the **grip** button to pick it up, and let go to throw it.

## Part E. Change one thing (10 min)

1. Change the size, color or number of your cubes.
2. Click **Build And Run** again. The second time is much faster.

## You are done when

- Three pictures are in the **POST** column: your scene in Unity, your cube in the Inspector, and the view inside the headset.
- You wrote one line: *"The most surprising thing in the headset was ..."*

## No headset today?

Do parts A and B. Then try it on the laptop:

1. Choose **Edit > Project Settings > XR Plug-in Management > XR Interaction Toolkit**.
2. Check **Use XR Interaction Simulator in scenes**. If Unity offers to import the simulator, say yes.
3. Press Play. The keys are shown on the screen.

Switch it off again before you build for the headset.

## If something goes wrong

| Problem | Try this |
|---|---|
| Developer Mode is missing in the phone app | Your Meta account is not verified, or you are not on a developer team yet. See Activity 1.0. |
| Unity does not see the Quest | Try another cable. Many cables only charge. Then put on the headset and look for the USB message. |
| The VR template is missing | Check that you chose 6.3 LTS at the top, and update to the newest 6.3 in Unity Hub. |
| Android is gray, or *No Android module* | Unity Hub, *Installs*, the gear, *Add modules*, *Android Build Support* with both boxes under it. |
| The app opens as a flat window | *XR Plug-in Management*, Android tab: **OpenXR** must be checked. |
| My cube falls through the floor | The cube needs a *Box Collider*. Move it a little higher, too. |
| I closed the app. Where is it? | In the headset: *Library*, then the filter *Unknown Sources*. |
| I feel dizzy | Take the headset off and sit down. Do not push through it. |

---

Created by Isac Artzi
