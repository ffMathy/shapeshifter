# BoxedSheet · without a compositor

✅ **Holds.** With Ctrl+V held, the Shapeshifter picker appears and its sheet fills its whole window. The corners are square, a thin light grey border (consistent with #C0BFBC) frames it, and there is no shadow or empty room around it on the bare X desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: without a compositor
Given a bare X server, as when driven here
Then the sheet fills its window: square corners, a #C0BFBC border, no shadow
```

**Test data**

- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "dotnet run --project src/App" with the Copy text tool

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “dotnet run --project src/App” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="without a compositor: the final screen">
