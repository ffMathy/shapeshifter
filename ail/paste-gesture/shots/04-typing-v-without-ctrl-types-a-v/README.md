# PasteGesture · typing V without Ctrl types a v

✅ **Holds.** After tapping V twice with no Ctrl held, the target app's text box shows "vv" and the tools report "No keys held".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: typing V without Ctrl types a v
When the user taps V twice without Ctrl
Then the text box shows "vv"
```

**Test data**

- typed “v” into “Keys to hold, such as ctrl+v”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Text field of Avalonia Application”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Text field of Avalonia Application”">

3. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “v” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="typing V without Ctrl types a v: the final screen">
