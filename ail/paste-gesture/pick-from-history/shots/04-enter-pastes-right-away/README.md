# PickFromHistory · Enter pastes right away

✅ **Holds.** After holding Ctrl+V the picker opened. Down highlighted "early", and Enter closed the picker and pasted "early" while Ctrl was still held (status showed Held: ctrl). Letting go of Ctrl left the target text field at exactly "early" across 6 watched screens over about 3 s: no second paste and no picker.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter pastes right away
Given "early" and then "late" were copied
When the user holds Ctrl+V until the picker appears, taps Down and taps Enter
Then the picker closes and "early" is pasted while Ctrl is still held
And letting go of Ctrl pastes nothing more
```

**Test data**

- typed “early” into “Text”
- typed “late” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "early" and then "late" to the clipboard with the Copy text tool

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “early” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “early” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “late” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “late” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “down” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “enter” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Tap”">

17. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tap”">

18. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Tap”">

19. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Tap”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Let go”">

25. after: click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Let go”">

26. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

27. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Let go”">

28. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.1 s after click “Let go”">

29. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Let go”">

30. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after click “Let go”">

31. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.6 s after click “Let go”">

32. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="Enter pastes right away: the final screen">
