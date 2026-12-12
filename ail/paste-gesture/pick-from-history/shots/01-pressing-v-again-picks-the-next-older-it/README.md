# PickFromHistory · pressing V again picks the next older item

✅ **Holds.** After letting go of Ctrl, no picker is shown any more. The target text field reads "two", exactly once, and it stayed that way across 3 s of watching. This matches "the picker closes and 'two' is pasted, once".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pressing V again picks the next older item
Given "one", "two" and "three" were copied, in that order
When the user holds Ctrl+V until the picker appears, lets go of V and taps V once more
And lets go of Ctrl
Then the picker closes and "two" is pasted, once
```

**Test data**

- typed “one” into “Text”
- typed “two” into “Text”
- typed “three” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "one", "two" and "three" in that order with the desktop Copy text tool

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “one” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “one” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “two” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “two” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “three” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “three” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after click “Hold down”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “v” into “Keys to hold, such as ctrl+v”">

16. after: click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Let go”">

17. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Tap”">

18. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Tap”">

19. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Tap”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

22. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after click “Let go”">

23. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after click “Let go”">

24. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.5 s after click “Let go”">

25. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after click “Let go”">

26. 👁 watched, 2.5 s after click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.5 s after click “Let go”">

27. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="pressing V again picks the next older item: the final screen">
