# TextActions · a Unix time also offers Paste as date and time, and a date and time Paste as Unix time

✅ **Holds.** For "1795703400" the actions were "Paste", "Paste as file", "Upload and paste link", "Paste as date and time", "Search the web", "Pin to clipboard" (seen before step 8). For "2026-11-26T14:30:00Z" the actions panel now lists "Paste", "Paste as file", "Upload and paste link", "Paste as Unix time" (Pastes 1795703400.), "Search the web", "Pin to clipboard". Both match the scenario.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a Unix time also offers Paste as date and time, and a date and time Paste as Unix time
Given the text "1795703400" was copied, and then "2026-11-26T14:30:00Z"
When the user opens the actions of each
Then the first's are "Paste", "Paste as file", "Upload and paste link", "Paste as date and time", "Search the web", "Pin to clipboard"
And the second's are "Paste", "Paste as file", "Upload and paste link", "Paste as Unix time", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “1795703400” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “Escape” into “Keys to hold, such as ctrl+v”
- chose “Copy text” in “Tool to run”
- typed “2026-11-26T14:30:00Z” into “Text”
- copied the text "1795703400", then the text "2026-11-26T14:30:00Z", from the E2E target

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “1795703400” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “1795703400” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, type “Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, type “Escape” into “Keys to hold, such as ctrl+v”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Copy text” in “Tool to run”">

17. after: type “2026-11-26T14:30:00Z” into “Text”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “2026-11-26T14:30:00Z” into “Text”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: click “Text field of Avalonia Application”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Text field of Avalonia Application”">

20. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Hold down”">

21. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Hold down”">

22. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a Unix time also offers Paste as date and time, and a date and time Paste as Unix time: the final screen">
