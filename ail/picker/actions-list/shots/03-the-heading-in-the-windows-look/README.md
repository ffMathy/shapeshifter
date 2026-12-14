# ActionsList · the heading in the Windows look

✅ **Holds.** In the Windows look, with the text "dotnet run --project src/App" chosen in the picker, the actions heading reads "Actions for this text" and "Default" is written at the end of the "Paste" entry.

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
- chose “Click the text editor's text box” in “Tool to run”
- Shapeshifter restarted in the Windows look
- the text "dotnet run --project src/App" copied from the E2E target editor, so it is the only history item

**Steps** (19)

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

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Click the text editor's text box” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Hold down”">

17. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Hold down”">

18. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Hold down”">

19. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the heading in the Windows look: the final screen">
