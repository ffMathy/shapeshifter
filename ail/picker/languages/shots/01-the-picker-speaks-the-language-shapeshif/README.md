# Languages · the picker speaks the language SHAPESHIFTER_LANGUAGE names

✅ **Holds.** With Shapeshifter restarted using SHAPESHIFTER_LANGUAGE=de and nothing copied, holding Ctrl+V opened the picker. It says "Noch nichts kopiert". The modifier's key cap reads "Strg" ("Strg — Loslassen zum Einfügen"). Esc's hint says "Abbrechen". "Nothing copied yet" appears nowhere on the screen or in the accessibility tree.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the picker speaks the language SHAPESHIFTER_LANGUAGE names
Given Shapeshifter was started with SHAPESHIFTER_LANGUAGE set to "de", and nothing was copied
When the user holds Ctrl+V until the picker appears
Then the picker says "Noch nichts kopiert", the modifier's key cap says "Strg", and Escape's hint says "Abbrechen"
And "Nothing copied yet" is nowhere
```

**Test data**

- chose “Start Shapeshifter again” in “Tool to run”
- typed “de” into “Display language, such as de (empty: th…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again” in “Tool to run”">

3. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “de” into “Display language, such as de (empty: th…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Hold down”">

10. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Hold down”">

11. 👁 watched, wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, wait 3 s">

12. 👁 watched, 1 s after wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after wait 3 s">

13. 👁 watched, 2 s after wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after wait 3 s">

14. 👁 watched, 3 s after wait 3 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after wait 3 s">

15. 👁 watched, click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, click “Let go”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.6 s after click “Hold down”">

21. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.1 s after click “Hold down”">

22. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.6 s after click “Hold down”">

23. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after click “Hold down”">

24. 👁 watched, 3.6 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.6 s after click “Hold down”">

25. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the picker speaks the language SHAPESHIFTER_LANGUAGE names: the final screen">
