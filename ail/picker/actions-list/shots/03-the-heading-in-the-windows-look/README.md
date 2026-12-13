# ActionsList · the heading in the Windows look

✅ **Holds.** With Shapeshifter restarted in the Windows look and "dotnet run --project src/App" chosen, the picker's actions pane heading says "Actions for this text". The first entry "Paste" has "Default" written dim at its right end.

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
- chose “List what the app opened” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with the windows look
- copied text "dotnet run --project src/App" from the E2E target window

**Steps** (23)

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

9. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Hold down”">

14. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Hold down”">

15. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: choose “List what the app opened” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “List what the app opened” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Hold down”">

22. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Hold down”">

23. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the heading in the Windows look: the final screen">
