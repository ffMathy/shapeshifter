# PickFromHistory · the arrow keys move the choice

✅ **Holds.** After holding Ctrl+V the picker listed blue, green, red. Tapping Down, Down, Up left "green" highlighted (seen 0.6 s after letting go). After letting go of Ctrl+V the picker closed and the target field reads "green" exactly once. It stayed that way over the following 3 s.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the arrow keys move the choice
Given "red", "green" and "blue" were copied, in that order
When the user holds Ctrl+V until the picker appears and taps Down, Down, Up
And lets go of Ctrl
Then "green" is pasted, once
```

**Test data**

- typed “red” into “Text”
- typed “green” into “Text”
- typed “blue” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “up” into “Keys to hold, such as ctrl+v”
- copied "red", then "green", then "blue" with the desktop Copy text tool

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “red” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “red” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “green” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “green” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “blue” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “blue” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “down” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “up” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Let go”">

21. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Let go”">

22. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Let go”">

23. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Let go”">

24. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.6 s after click “Let go”">

25. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3.1 s after click “Let go”">

26. after: click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Let go”">

27. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

28. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.6 s after click “Let go”">

29. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Let go”">

30. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Let go”">

31. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.1 s after click “Let go”">

32. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2.6 s after click “Let go”">

33. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="the arrow keys move the choice: the final screen">
