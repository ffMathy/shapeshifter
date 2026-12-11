# BoxedSheet · the Linux picker

✅ **Holds.** Holding Ctrl+V opened the picker. The header shows the clipboard icon with "Shapeshifter" centred. "History" sits above the history card with "7 items" at its right end. The chosen row "dotnet run --project src/App" has a pale blue tint and a blue ring, and its tile is white with a blue document icon. "Actions" and "→ to choose" head the actions card, and "Paste" is in blue with a blue check mark at its right end.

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

- typed “Meeting notes for Thursday” into “Text”
- typed “Groceries: milk, eggs, bread” into “Text”
- typed “Call the dentist at 3pm” into “Text”
- typed “Pick up the parcel from the post office” into “Text”
- typed “Renew the library books” into “Text”
- typed “Water the plants on the balcony” into “Text”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- seven text items copied in this order: "Meeting notes for Thursday", "Groceries: milk, eggs, bread", "Call the dentist at 3pm", "Pick up the parcel from the post office", "Renew the library books", "Water the plants on the balcony", then "dotnet run --project src/App"

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Meeting notes for Thursday” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Meeting notes for Thursday” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “Groceries: milk, eggs, bread” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Groceries: milk, eggs, bread” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Call the dentist at 3pm” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Call the dentist at 3pm” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Pick up the parcel from the post office” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Pick up the parcel from the post office” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Renew the library books” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Renew the library books” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Water the plants on the balcony” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Water the plants on the balcony” into “Text”">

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

21. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Hold down”">

22. 👁 watched, click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Let go”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: click “Text field of Avalonia Application”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Text field of Avalonia Application”">

25. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.9 s after click “Hold down”">

26. 👁 watched, 1.7 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.7 s after click “Hold down”">

27. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.5 s after click “Hold down”">

28. 👁 watched, 3.3 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3.3 s after click “Hold down”">

29. 👁 watched, 4.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 4.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the Linux picker: the final screen">
