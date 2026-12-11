# HistoryLimit · the history keeps the newest items, up to Items to remember

✅ **Holds.** With Items to remember set to 3 and first..fourth copied, the picker showed only fourth, third and second. Holding Ctrl+V and tapping 4 left the selection on "fourth", and releasing pasted "fourth". Holding Ctrl+V and tapping 3 then chose and pasted "second". The target text field now reads "fourthsecond".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the history keeps the newest items, up to Items to remember
Given "Items to remember" is set to 3 in the settings
And "first", "second", "third" and "fourth" were copied, in that order
When the user holds Ctrl+V and taps 4
Then nothing is chosen and "fourth" is pasted as usual
When the user holds Ctrl+V and taps 3
Then "second" is pasted: "first" was dropped
```

**Test data**

- typed “3” into “Text field of Shapeshifter”
- typed “first” into “Text”
- typed “second” into “Text”
- typed “third” into “Text”
- typed “fourth” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “4” into “Keys to hold, such as ctrl+v”
- typed “3” into “Keys to hold, such as ctrl+v”
- Items to remember set to 3 in the Shapeshifter settings
- texts "first", "second", "third" and "fourth" copied in that order with the Copy text tool

**Steps** (31)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: wait 1 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1 s">

4. after: type “3” into “Text field of Shapeshifter”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “3” into “Text field of Shapeshifter”">

5. after: press Tab on “Items to remember”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Tab on “Items to remember”">

6. after: type “first” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “first” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “second” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “second” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “third” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “third” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 1 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1 s">

13. after: type “fourth” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “fourth” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Hold down”">

18. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “Hold down”">

19. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Hold down”">

20. after: click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Hold down”">

21. after: type “4” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “4” into “Keys to hold, such as ctrl+v”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after click “Hold down”">

26. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after click “Hold down”">

27. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.6 s after click “Hold down”">

28. after: click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Hold down”">

29. after: type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “3” into “Keys to hold, such as ctrl+v”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="the history keeps the newest items, up to Items to remember: the final screen">
