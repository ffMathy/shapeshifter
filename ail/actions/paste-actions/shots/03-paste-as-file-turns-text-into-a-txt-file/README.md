# PasteActions · Paste as file turns text into a .txt file

✅ **Holds.** After letting go of Ctrl+V with "Paste as file" chosen, the text box (which takes no files) stayed empty. Reading the clipboard shows only the formats TARGETS, MULTIPLE and text/uri-list. That is one file, "Text 2026-12-11 16.32.28.txt", in its own folder under "Text files". Its contents read "first line · second line", the two lines that were copied. The file is 25 bytes against 22 characters of text, probably a 3-byte UTF-8 byte-order mark (BOM, a marker some programs add at the start of a text file); the tool reads its contents as exactly the copied text.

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
- a two-line text "first line" / "second line" copied with the Copy text tool

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first line
second line” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first line
second line” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “right” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “down” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Let go”">

15. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Let go”">

16. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Let go”">

17. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Let go”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.8 s after click “Let go”">

21. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Let go”">

22. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.3 s after click “Let go”">

23. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after click “Let go”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-25.png" width="512" alt="step 25: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Paste as file turns text into a .txt file: the final screen">
