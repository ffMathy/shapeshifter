# SearchBar · the search begins

✅ **Holds.** After tapping S while ctrl+v was held, a full-width rounded search field appeared under the "Shapeshifter" title. It has a magnifier glyph on the left and the placeholder "Search everything you copied". The footer changed from "Ctrl Release to paste · Space Keep open · V ↑↓ Move · 1–9 Jump · ←→ Actions · S Search · Del Remove · Esc Cancel" to "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the search begins
When the user presses S during the gesture
Then a search box appears under the title, with a magnifier and the placeholder "Search everything you copied"
And the footer changes to "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel"
```

**Test data**

- typed “Hello from the search test” into “Text”
- typed “ctrl+shift” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- one copied text in the history, "Hello from the search test", copied from the Shapeshifter E2E Target window
- the picker opened by holding ctrl+v together

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the search test” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the search test” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Tap”">

8. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Tap”">

9. 👁 watched, click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, click “Let go”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+shift” into “Keys to hold, such as ctrl+v”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “v” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

19. 👁 watched, click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, click “Tap”">

20. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Tap”">

21. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Tap”">

22. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Tap”">

23. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Tap”">

24. after: click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tap”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.8 s after click “Hold down”">

27. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Hold down”">

28. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.3 s after click “Hold down”">

29. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3 s after click “Hold down”">

30. after: click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Hold down”">

31. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “s” into “Keys to hold, such as ctrl+v”">

32. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.6 s after click “Tap”">

33. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Tap”">

34. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Tap”">

35. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the search begins: the final screen">
