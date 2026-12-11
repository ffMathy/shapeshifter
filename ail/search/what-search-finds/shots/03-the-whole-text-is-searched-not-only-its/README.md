# WhatSearchFinds · the whole text is searched, not only its first line

✅ **Holds.** Searching "saffron" found the list item "milk eggs bread saffron" ("4 lines · 23 characters"). After Enter the picker closed and the E2E Target editor shows all four lines, "milk", "eggs", "bread" and "saffron", each on its own line, with the cursor after saffron. The whole list was pasted, not just its first line.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the whole text is searched, not only its first line
Given a shopping list was copied whose last line says "saffron"
When the user searches for "saffron" and taps Enter
Then the whole list is pasted, every line of it
```

**Test data**

- typed “milk
eggs
bread
saffron” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “saffron” into “Text field of Shapeshifter”
- a 4-line shopping list "milk / eggs / bread / saffron" copied as plain text with the Copy text tool

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “milk
eggs
bread
saffron” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “milk
eggs
bread
saffron” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: press Space on “Window: Shapeshifter”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Space on “Window: Shapeshifter”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: press s on “Window: Shapeshifter”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press s on “Window: Shapeshifter”">

15. after: type “saffron” into “Text field of Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “saffron” into “Text field of Shapeshifter”">

**The screen it ended on**, after: press Enter on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="the whole text is searched, not only its first line: the final screen">
