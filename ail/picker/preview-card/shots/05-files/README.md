# PreviewCard · files

✅ **Holds.** Holding Ctrl+V opened the picker with the row "2 items · notes.txt, report.pdf" chosen. Its preview card lists "notes.txt" and "report.pdf", each with a file icon. The strip along the card's bottom says "2 files".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: files
Given "notes.txt" and "report.pdf" were copied together
Then the card lists "notes.txt" and "report.pdf" with their icons, and the strip says "2 files"
```

**Test data**

- chose “Copy files” in “Tool to run”
- typed “notes.txt report.pdf” into “File names of the files folder, or full…”
- chose “Save a file” in “Tool to run”
- typed “notes.txt” into “File name”
- typed “Some notes” into “Contents”
- typed “report.pdf” into “File name”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- two files saved in the files folder: notes.txt (contents "Some notes") and report.pdf
- notes.txt and report.pdf copied together with the Copy files tool

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy files” in “Tool to run”">

3. after: type “notes.txt report.pdf” into “File names of the files folder, or full…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes.txt report.pdf” into “File names of the files folder, or full…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a file” in “Tool to run”">

6. after: type “notes.txt” into “File name”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “notes.txt” into “File name”">

7. after: type “Some notes” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Some notes” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “report.pdf” into “File name”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “report.pdf” into “File name”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: choose “Copy files” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Copy files” in “Tool to run”">

12. after: type “notes.txt report.pdf” into “File names of the files folder, or full…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes.txt report.pdf” into “File names of the files folder, or full…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="files: the final screen">
