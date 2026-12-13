# TextActions · a Unix time also offers Paste as date and time, and a date and time Paste as Unix time

✅ **Holds.** With 1795703400 selected, its actions are "Paste", "Paste as file", "Upload and paste link", "Paste as date and time" (Pastes 2026-11-26T14:30:00Z), "Search the web", "Pin to clipboard", matching the first Then. When I opened the actions of 2026-11-26T14:30:00Z earlier (watched after Hold down), they were "Paste", "Paste as file", "Upload and paste link", "Paste as Unix time", "Search the web", "Pin to clipboard", matching the second.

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
- chose “Copy text” in “Tool to run”
- typed “2026-11-26T14:30:00Z” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- copied the text "1795703400", then "2026-11-26T14:30:00Z", so both are in Shapeshifter's history

**Steps** (15)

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

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “2026-11-26T14:30:00Z” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “2026-11-26T14:30:00Z” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Text field of Avalonia Application”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Text field of Avalonia Application”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Hold down”">

12. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Hold down”">

13. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “down” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a Unix time also offers Paste as date and time, and a date and time Paste as Unix time: the final screen">
