# KeepHistoryOpen · Escape closes a history kept open, without pasting

❌ **Does not hold.** The text field is still empty after Escape, so nothing was pasted. But the picker was never open, so I can't confirm that Escape closed it. After holding Ctrl+V and tapping Space (status "Tapped space"), the screen showed no picker, though the spec says Space shows it at once and keeps it open. It also didn't appear after letting go of V and then of Ctrl. The only windows on screen were "Shapeshifter E2E Target" with its empty text field and the xfce4 panel. The scenario needs a history kept open that Escape then closes; the app never showed one.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Escape closes a history kept open, without pasting
Given "stay" and then "newest" were copied
When the user holds Ctrl and V, taps Space, and lets go of V and then of Ctrl
And taps Escape
Then the picker closes and nothing is pasted
```

**Test data**

- typed “stay” into “Text”
- typed “newest” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “escape” into “Keys to hold, such as ctrl+v”
- copied "stay" and then "newest" with the desktop Copy text tool

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “stay” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “stay” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “newest” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “newest” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “space” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Tap”">

11. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Tap”">

12. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Tap”">

13. after: click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tap”">

14. after: wait 1 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1 s">

15. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “v” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Let go”">

17. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Let go”">

18. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Let go”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. 👁 watched, click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, click “Tap”">

25. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after click “Tap”">

26. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “Tap”">

27. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after click “Tap”">

28. 👁 watched, type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, type “escape” into “Keys to hold, such as ctrl+v”">

29. after: click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Let go”">

30. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Tap”">

31. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Tap”">

32. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Tap”">

33. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Escape closes a history kept open, without pasting: the final screen">
