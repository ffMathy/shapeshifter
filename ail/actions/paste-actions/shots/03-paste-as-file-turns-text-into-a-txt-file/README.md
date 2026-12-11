# PasteActions · Paste as file turns text into a .txt file

✅ **Holds.** After choosing "Paste as file" and releasing Ctrl, "Read the clipboard" reports formats "TARGETS MULTIPLE text/uri-list" with one file, "Text 2026-12-11 01.10.28.txt" (a "Text &lt;date&gt; &lt;time&gt;.txt" name in its own folder), whose contents are "first line · second line", the two copied lines. The tool reports the file as 25 bytes, 3 more than the 22 of the plain text, but its contents reading shows exactly the copied text. The target text box, which takes no files, stayed empty.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Paste as file turns text into a .txt file
Given a text of two lines was copied
When the user opens its actions, chooses "Paste as file" and lets go of Ctrl
Then the clipboard holds one file, "Text <date> <time>.txt", with exactly that text
And a text box, which takes no files, receives nothing
```

**Test data**

- typed “first line
second line” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- copied the two-line text "first line" / "second line" with the Copy text tool

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “first line
second line” into “Text”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “first line
second line” into “Text”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

4. before: click “Hold down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Hold down”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

9. before: click “Tap”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Tap”">

10. before: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “down” into “Keys to hold, such as ctrl+v”">

11. before: click “Tap”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tap”">

12. before: wait 1 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1 s">

13. before: click “Let go”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Let go”">

14. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 0.5 s after click “Let go”">

15. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1 s after click “Let go”">

16. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 1.5 s after click “Let go”">

17. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

18. before: click “Let go”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Let go”">

19. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 0.8 s after click “Let go”">

20. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1.5 s after click “Let go”">

21. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2.3 s after click “Let go”">

22. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, choose “Read the clipboard” in “Tool to run”">

23. before: click “Run tool”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Run tool”">

24. before: wait 1.5 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Paste as file turns text into a .txt file: the final screen">
