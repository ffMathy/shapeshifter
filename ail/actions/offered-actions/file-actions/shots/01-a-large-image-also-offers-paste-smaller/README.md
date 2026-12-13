# FileActions · a large image also offers Paste smaller image

✅ **Holds.** With the 2400 × 1300 image copied and ctrl+v held, Shapeshifter's Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Paste smaller image", "Pin to clipboard", in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a large image also offers Paste smaller image
Given an image of 2400 × 1300 pixels was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste smaller image", "Pin to clipboard"
```

**Test data**

- chose “Copy a picture” in “Tool to run”
- typed “2400” into “Width in pixels (empty: 4)”
- typed “1300” into “Height in pixels (empty: 3)”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- an image of 2400 × 1300 pixels copied with the desktop tool "Copy a picture"

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy a picture” in “Tool to run”">

3. after: type “2400” into “Width in pixels (empty: 4)”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “2400” into “Width in pixels (empty: 4)”">

4. after: type “1300” into “Height in pixels (empty: 3)”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “1300” into “Height in pixels (empty: 3)”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a large image also offers Paste smaller image: the final screen">
