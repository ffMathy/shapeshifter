# Languages · the Linux look's list headings stay in English

✅ **Holds.** Holding Ctrl+V brought up the picker. The history row for "ein kurzer Text" says "Gerade eben", yet the list headings read "History" and "Actions" and the hint says "→ to choose", in English. The rest of the picker is German (Einfügen, Strg, Abbrechen).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Linux look's list headings stay in English
Given Shapeshifter was started with SHAPESHIFTER_LANGUAGE set to "de", and "ein kurzer Text" was copied
When the user holds Ctrl+V until the picker appears
Then the row says "Gerade eben", yet the headings say "History", "Actions" and "→ to choose"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “de” into “Display language, such as de (empty: th…”
- typed “linux” into “Look: linux, windows or macos (empty: l…”
- chose “Copy text” in “Tool to run”
- typed “ein kurzer Text” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted with display language de and the Linux look
- the text "ein kurzer Text" copied from the Shapeshifter E2E Target window

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “de” into “Display language, such as de (empty: th…”">

4. after: type “linux” into “Look: linux, windows or macos (empty: l…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “linux” into “Look: linux, windows or macos (empty: l…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “ein kurzer Text” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ein kurzer Text” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Hold down”">

14. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.5 s after click “Hold down”">

15. 👁 watched, wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, wait 2 s">

16. 👁 watched, 0.5 s after wait 2 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after wait 2 s">

17. 👁 watched, 1 s after wait 2 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after wait 2 s">

18. 👁 watched, 1.5 s after wait 2 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after wait 2 s">

19. 👁 watched, 2 s after wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after wait 2 s">

20. 👁 watched, 2.5 s after wait 2 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.5 s after wait 2 s">

21. 👁 watched, 3 s after wait 2 s<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after wait 2 s">

22. after: click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Hold down”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Run tool”">

25. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Hold down”">

26. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Hold down”">

27. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Hold down”">

28. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2 s after click “Hold down”">

29. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.5 s after click “Hold down”">

30. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3 s after click “Hold down”">

31. 👁 watched, 3.5 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.5 s after click “Hold down”">

32. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the Linux look's list headings stay in English: the final screen">
