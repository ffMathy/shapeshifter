# Picker · the parts of the picker

✅ **Holds.** With Ctrl+V held the picker shows the header "Shapeshifter" and the history titled "History" with "3 items" beside it. The newest row "dotnet run --project src/App" is marked as chosen (highlighted with a blue border), and the preview shows the same text with "28 characters". The actions Paste, Paste as file, Upload and paste link, Search the web and Pin to clipboard are listed under "Actions". The footer shows the key hints Ctrl Release to paste, Space Keep open, V ↑↓ Move, 1–9 Jump, ←→ Actions, S Search, Del Remove and Esc Cancel.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the parts of the picker
Given "alpha", "bravo" and "dotnet run --project src/App" were copied, in that order
When the user holds Ctrl+V until the picker appears
Then the header says "Shapeshifter"
And the history is titled "History" with "3 items" beside it
And the row "dotnet run --project src/App" is chosen, its preview shows the same text and its actions are listed under "Actions"
And the footer shows the keys
```

**Test data**

- typed “alpha” into “Text”
- typed “bravo” into “Text”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- three copied texts, in order: "alpha", "bravo", "dotnet run --project src/App"

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “alpha” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “alpha” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “bravo” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “bravo” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “dotnet run --project src/App” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Hold down”">

13. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.5 s after click “Hold down”">

14. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the parts of the picker: the final screen">
