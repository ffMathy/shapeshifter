# SearchHistory · Right inside the query moves the caret instead

✅ **Holds.** After searching "note" and tapping Left then Right, the picker was still open with the caret at the end of the query (watched screen 1, status "Tapped Right"). Right did not run an action such as "Paste as file". After Enter the picker closed and the target's text box shows "note" once, as text.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Right inside the query moves the caret instead
Given "note" was copied
When the user searches for "note", taps Left, then Right, then Enter
Then "note" is pasted as text
```

**Test data**

- typed “note” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “n” into “Keys to hold, such as ctrl+v”
- typed “o” into “Keys to hold, such as ctrl+v”
- typed “t” into “Keys to hold, such as ctrl+v”
- typed “e” into “Keys to hold, such as ctrl+v”
- typed “left” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied the text "note" with the Copy text tool

**Steps** (28)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “note” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “note” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “s” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “n” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “n” into “Keys to hold, such as ctrl+v”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: type “o” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “o” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “t” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “t” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: type “e” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “e” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: type “left” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “left” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “right” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “enter” into “Keys to hold, such as ctrl+v”">

25. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after click “Tap”">

26. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Tap”">

27. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Tap”">

28. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Right inside the query moves the caret instead: the final screen">
