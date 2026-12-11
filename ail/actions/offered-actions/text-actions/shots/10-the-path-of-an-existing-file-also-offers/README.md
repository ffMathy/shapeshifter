# TextActions · the path of an existing file also offers Copy file at this path and Show in file manager

✅ **Holds.** With Ctrl+V held, the Shapeshifter history opened with one item, the copied text "/home/user/shapeshifter/.ail/desktop/1/state/files/report.txt" (an existing file). Its Actions panel lists, in order: "Paste", "Paste as file", "Upload and paste link", "Copy file at this path", "Search the web", "Show in file manager", "Pin to clipboard". This is exactly the list the scenario expects.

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
- typed “quarterly report” into “Contents”
- chose “Copy text” in “Tool to run”
- typed “/home/user/shapeshifter/.ail/desktop/1/…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Show the text editor” in “Tool to run”
- a file report.txt containing "quarterly report", saved at /home/user/shapeshifter/.ail/desktop/1/state/files/report.txt
- that file's full path copied to the clipboard as text

**Steps** (31)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a file” in “Tool to run”">

3. after: type “report.txt” into “File name”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “report.txt” into “File name”">

4. after: type “quarterly report” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “quarterly report” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “/home/user/shapeshifter/.ail/desktop/1/…” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “/home/user/shapeshifter/.ail/desktop/1/…” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Hold down”">

12. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Hold down”">

13. 👁 watched, click “Text field of Avalonia Application”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Text field of Avalonia Application”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, click “Tap”">

19. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Tap”">

20. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

22. 👁 watched, choose “Show the text editor” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, choose “Show the text editor” in “Tool to run”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: click “Text field of Avalonia Application”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Text field of Avalonia Application”">

26. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Hold down”">

27. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Hold down”">

28. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Hold down”">

29. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Hold down”">

30. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.5 s after click “Hold down”">

31. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an existing file also offers Copy file at this path and Show in file manager: the final screen">
