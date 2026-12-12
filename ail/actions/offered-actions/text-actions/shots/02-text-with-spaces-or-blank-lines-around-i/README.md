# TextActions · text with spaces or blank lines around it also offers Paste trimmed

✅ **Holds.** With the copied text "  padded \n" selected in the history (shown as "padded", 2 lines · 10 characters), the Actions panel lists "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard", in that order. This is exactly the list the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text with spaces or blank lines around it also offers Paste trimmed
Given the text "  padded \n" was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “  padded 
” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "  padded \n" copied from the Shapeshifter E2E Target window

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “  padded 
” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “  padded 
” into “Text”">

3. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Run tool”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.5 s after click “Run tool”">

8. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Run tool”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tray icon”">

11. after: click “Text field of Avalonia Application”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Text field of Avalonia Application”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Hold down”">

14. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Hold down”">

15. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after wait 1.5 s">

18. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after wait 1.5 s">

19. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after wait 1.5 s">

20. after: wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1.5 s">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: click “Text field of Avalonia Application”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Text field of Avalonia Application”">

23. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after click “Hold down”">

24. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Hold down”">

25. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Hold down”">

26. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.1 s after click “Hold down”">

27. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text with spaces or blank lines around it also offers Paste trimmed: the final screen">
