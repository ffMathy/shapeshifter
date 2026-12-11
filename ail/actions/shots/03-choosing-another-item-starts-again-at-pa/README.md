# Actions · choosing another item starts again at Paste

✅ **Holds.** Copied "owl" then "fox", held Ctrl+V until the picker opened, then tapped Right and Down (Paste as file was chosen) and V. The picker moved to "owl" with Paste ticked and focused again. After letting go of Ctrl the picker closed and the text box reads "owl": plain text, once. It is not "fox" and not a file.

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
- clipboard history: "owl" copied first, then "fox"

**Steps** (35)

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

8. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Hold down”">

9. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “down” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “v” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: wait 1 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 1 s">

20. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Tap”">

21. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Tap”">

22. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Tap”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.6 s after click “Let go”">

25. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Let go”">

26. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Let go”">

27. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.1 s after click “Let go”">

28. after: click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Let go”">

29. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

30. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.6 s after click “Let go”">

31. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Let go”">

32. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.6 s after click “Let go”">

33. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Let go”">

34. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.5 s after click “Let go”">

35. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 3 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="choosing another item starts again at Paste: the final screen">
