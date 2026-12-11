# TextActions · a text with %-codes also offers Paste URL-decoded

✅ **Holds.** After copying "a%20b" and opening its actions (hold Ctrl+V, then →), the Actions list shows, in order: "Paste", "Paste as file", "Upload and paste link", "Paste URL-decoded", "Search the web", "Pin to clipboard", exactly as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text with %-codes also offers Paste URL-decoded
Given the text "a%20b" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste URL-decoded", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “a%20b” into “Text”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “a%20b” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “a%20b” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Right-click the next click”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Right-click the next click”">

6. after: go to /<br>
   <img src="step-06.png" width="512" alt="step 6: after: go to /">

7. after: type “a%20b” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a%20b” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Copied · 1 item in your history”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Copied · 1 item in your history”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 4 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 4 s">

14. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Copy text” in “Tool to run”">

15. after: type “a%20b” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “a%20b” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tray icon”">

18. after: click “Text field of Avalonia Application”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Text field of Avalonia Application”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. after: click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Hold down”">

21. after: wait 1 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 1 s">

22. after: wait 1 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 1 s">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: click “Text field of Avalonia Application”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Avalonia Application”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a text with %-codes also offers Paste URL-decoded: the final screen">
