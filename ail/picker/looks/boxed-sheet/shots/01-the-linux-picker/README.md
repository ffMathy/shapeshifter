# BoxedSheet · the Linux picker

✅ **Holds.** While Ctrl+V is held, the picker shows a header with the clipboard icon and "Shapeshifter" bold in the centre. "History" sits above the history card with "7 items" at its right end. The chosen row "dotnet run --project src/App" is tinted pale blue and ringed in blue, and its tile is white with a blue document icon. "Actions" and "→ to choose" head the actions card, and "Paste" is blue with a blue check mark at its right end.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Linux picker
Given "dotnet run --project src/App" and six other items were copied
When the user holds Ctrl+V until the picker appears
Then the header shows the clipboard icon and "Shapeshifter" centred
And "History" is written above the history's card with "7 items" at the card's end
And the chosen row is tinted pale blue and ringed in blue, its tile white with a blue icon
And "Actions" and "→ to choose" head the actions' card, and "Paste" is blue with a blue check mark at its end
```

**Test data**

- typed “first copied item” into “Text”
- typed “second copied item” into “Text”
- typed “third copied item” into “Text”
- typed “fourth copied item” into “Text”
- typed “fifth copied item” into “Text”
- typed “sixth copied item” into “Text”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- six texts copied in order: "first copied item" through "sixth copied item"
- then "dotnet run --project src/App" copied last, as the seventh item

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first copied item” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first copied item” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “second copied item” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “second copied item” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “third copied item” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “third copied item” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “fourth copied item” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “fourth copied item” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “fifth copied item” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “fifth copied item” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “sixth copied item” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “sixth copied item” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “dotnet run --project src/App” into “Text”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Hold down”">

20. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Hold down”">

21. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.6 s after click “Hold down”">

22. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the Linux picker: the final screen">
