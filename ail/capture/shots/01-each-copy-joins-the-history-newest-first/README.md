# Capture · each copy joins the history, newest first

✅ **Holds.** After copying "older" and then "newer" with the desktop copy tool, I held Ctrl+V in the target app and picked the second history item, "older", below the newest, "newer". On release, the target's text field shows "older".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: each copy joins the history, newest first
Given "older" and then "newer" were copied in another app
When the user picks the second item from the history and pastes it
Then "older" is pasted
```

**Test data**

- typed “older” into “Text”
- typed “newer” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- "older" copied, then "newer" copied, both from outside Shapeshifter

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “older” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “older” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “newer” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “newer” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: click “older”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “older”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="each copy joins the history, newest first: the final screen">
