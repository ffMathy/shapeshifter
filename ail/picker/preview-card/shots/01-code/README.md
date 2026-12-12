# PreviewCard · code

✅ **Holds.** With Ctrl+V held, the picker appeared. Its preview card shows "dotnet run --project src/App" in a monospaced font, unlike the proportional row text in the history. The strip below it shows a small icon and "28 characters".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code
Given "dotnet run --project src/App" was copied
When the user holds Ctrl+V until the picker appears
Then the card shows "dotnet run --project src/App" in a monospaced font, and the strip says "28 characters"
```

**Test data**

- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "dotnet run --project src/App" from the E2E target window

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “dotnet run --project src/App” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Hold down”">

9. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Hold down”">

10. 👁 watched, wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 2 s">

11. 👁 watched, 1 s after wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after wait 2 s">

12. 👁 watched, 2 s after wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after wait 2 s">

13. 👁 watched, 3 s after wait 2 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after wait 2 s">

14. 👁 watched, 4 s after wait 2 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after wait 2 s">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.5 s after click “Hold down”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after click “Hold down”">

21. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after click “Hold down”">

22. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.5 s after click “Hold down”">

23. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="code: the final screen">
