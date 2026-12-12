# ActionsList · the heading in the Windows look

✅ **Holds.** With Shapeshifter restarted in the Windows look and "dotnet run --project src/App" chosen, the actions heading says "Actions for this text". The first entry, "Paste", shows "Default" written at its end (right side).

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
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted in the Windows look
- copied the text "dotnet run --project src/App" from the Shapeshifter E2E Target window

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “windows” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “windows” into “Look: linux, windows or macos (empty: l…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “dotnet run --project src/App” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the heading in the Windows look: the final screen">
