# BoxedSheet · without a compositor

✅ **Holds.** Holding Ctrl+V on the bare X server opened the picker. The sheet fills its window to the edges. All four corners are square, not rounded by 12. A thin light grey hairline border (consistent with #C0BFBC; its exact value can't be measured from the screenshot) frames it against the black desktop. No soft shadow or blurred halo appears around it.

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
- copied "dotnet run --project src/App" from the Shapeshifter E2E Target window

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “dotnet run --project src/App” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Hold down”">

6. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Hold down”">

7. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="without a compositor: the final screen">
