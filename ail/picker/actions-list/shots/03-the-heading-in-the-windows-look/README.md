# ActionsList · the heading in the Windows look

✅ **Holds.** In the Windows look (restarted with 'windows'), with the text "dotnet run --project src/App" chosen, the actions pane's heading says "Actions for this text". "Default" is written dim at the right end of the "Paste" entry, which is the first action.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the heading in the Windows look
Given the Windows look and a text chosen
Then the heading says "Actions for this text", and "Default" is written at the end of "Paste"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “windows” into “Look: linux, windows or macos (empty: l…”
- chose “Copy text” in “Tool to run”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "dotnet run --project src/App" copied from the Shapeshifter E2E Target window; Shapeshifter restarted in the Windows look

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “dotnet run --project src/App” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the heading in the Windows look: the final screen">
