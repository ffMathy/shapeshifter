# TextActions · the path of an existing file also offers Copy file at this path and Show in file manager

✅ **Holds.** With the copied path "/home/user/shapeshifter/.ail/desktop/0/state/files/report.txt" (an existing file) at the top of the history, the actions are exactly "Paste", "Paste as file", "Upload and paste link", "Copy file at this path", "Search the web", "Show in file manager", "Pin to clipboard", in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the path of an existing file also offers Copy file at this path and Show in file manager
Given the path of an existing file, such as "/home/anna/report.txt", was copied as text
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Copy file at this path", "Search the web", "Show in file manager", "Pin to clipboard"
```

**Test data**

- chose “Save a file” in “Tool to run”
- typed “report.txt” into “File name”
- typed “Quarterly report” into “Contents”
- chose “Copy text” in “Tool to run”
- typed “/home/user/shapeshifter/.ail/desktop/0/…” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a file report.txt with the contents "Quarterly report", saved at /home/user/shapeshifter/.ail/desktop/0/state/files/report.txt
- that file's path copied as text

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “report.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “report.txt” into “File name”">

4. after: type “Quarterly report” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Quarterly report” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “/home/user/shapeshifter/.ail/desktop/0/…” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “/home/user/shapeshifter/.ail/desktop/0/…” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an existing file also offers Copy file at this path and Show in file manager: the final screen">
