# SearchHistory · the arrows move through the results, wrapping around

✅ **Holds.** After searching "kiwi" (results: kiwi blue, kiwi green, kiwi red), tapping Up wrapped the selection to kiwi red, the last result. After Enter the picker closed and the editor's text box shows "kiwi red", pasted once.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the arrows move through the results, wrapping around
Given "kiwi red", "kiwi green" and "kiwi blue" were copied, in that order
When the user searches for "kiwi", taps Up and taps Enter
Then "kiwi red", the last result, is pasted
```

**Test data**

- typed “kiwi red” into “Text”
- typed “kiwi green” into “Text”
- typed “kiwi blue” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “kiwi” into “Text field of Shapeshifter”
- typed “up” into “Keys to hold, such as ctrl+v”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied "kiwi red", then "kiwi green", then "kiwi blue" with the Copy text tool

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “kiwi red” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “kiwi red” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “kiwi green” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “kiwi green” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “kiwi blue” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “kiwi blue” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “s” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “kiwi” into “Text field of Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “kiwi” into “Text field of Shapeshifter”">

17. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “up” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the arrows move through the results, wrapping around: the final screen">
