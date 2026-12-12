# PreviewCard · one file, on Linux

✅ **Holds.** With the picker open after holding Ctrl+V, the preview card shows a file icon next to "notes.txt". The strip along its bottom shows a folder icon next to "/tmp/files".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: one file, on Linux
Given only "notes.txt" was copied, from the folder "/tmp/files"
Then the card shows its icon and "notes.txt", and the strip shows a folder icon and "/tmp/files"
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “/tmp/files/notes.txt” into “File names of the files folder, or full…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Set the screen size” in “Tool to run”
- typed “1920” into “Width in pixels, such as 1000”
- typed “1080” into “Height in pixels, such as 1000”
- the single file /tmp/files/notes.txt copied as a file, with the screen set to 1920 × 1080

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Let go”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Set the screen size” in “Tool to run”">

13. after: type “1920” into “Width in pixels, such as 1000”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “1920” into “Width in pixels, such as 1000”">

14. after: type “1080” into “Height in pixels, such as 1000”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “1080” into “Height in pixels, such as 1000”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 3 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 3 s">

17. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Copy files” in “Tool to run”">

18. after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “/tmp/files/notes.txt” into “File names of the files folder, or full…”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: click “Text field of Avalonia Application”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Text field of Avalonia Application”">

21. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Hold down”">

24. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Hold down”">

25. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="one file, on Linux: the final screen">
