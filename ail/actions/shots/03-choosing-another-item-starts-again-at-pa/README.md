# Actions · choosing another item starts again at Paste

❌ **Does not hold.** After Right and Down chose "Paste as file" for "fox", tapping V left the picker on "fox" with "Paste as file" still chosen. It did not move to "owl" with Paste chosen. Letting go of V and then Ctrl closed the picker, but the text box is still empty 3 s later. The scenario says "owl" is pasted as it was copied.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing another item starts again at Paste
Given "owl" and then "fox" were copied
When the user holds Ctrl+V until the picker appears, taps Right and Down, then taps V
And lets go of Ctrl
Then "owl" is pasted as it was copied
```

**Test data**

- typed “owl” into “Text”
- typed “fox” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "owl", then "fox", with the Copy text tool

**Steps** (31)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “owl” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “owl” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “fox” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “fox” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

11. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Hold down”">

12. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.5 s after click “Hold down”">

13. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “down” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “v” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.5 s after click “Let go”">

21. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after click “Let go”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

26. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after click “Let go”">

27. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Let go”">

28. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Let go”">

29. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2 s after click “Let go”">

30. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.5 s after click “Let go”">

31. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="choosing another item starts again at Paste: the final screen">
