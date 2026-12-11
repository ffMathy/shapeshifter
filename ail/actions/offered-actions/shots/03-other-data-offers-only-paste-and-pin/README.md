# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** With an item of the custom format application/x-shapeshifter-test (shown as "Other data") selected, the actions list after holding Ctrl+V and tapping Right shows exactly "Paste" (ticked as the default) and "Pin to clipboard", nothing else.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: other data offers only Paste and Pin
Given something that is neither text, an image nor files was copied
When the user opens its actions
Then they are "Paste", "Pin to clipboard"
```

**Test data**

- chose “Copy as a format” in “Tool to run”
- typed “application/x-shapeshifter-test” into “Format, such as text/html”
- typed “some custom data” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “Right” into “Keys to hold, such as ctrl+v”
- copied "some custom data" as the custom format application/x-shapeshifter-test, which is neither text, an image nor files

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-shapeshifter-test” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-shapeshifter-test” into “Format, such as text/html”">

4. after: type “some custom data” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “some custom data” into “Contents”">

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

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. 👁 watched, wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, wait 1.5 s">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after wait 1.5 s">

14. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after wait 1.5 s">

15. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after wait 1.5 s">

16. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after wait 1.5 s">

17. 👁 watched, 2.5 s after wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.5 s after wait 1.5 s">

18. 👁 watched, click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, click “Let go”">

19. after: wait 1.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 1.5 s">

20. after: click “Text field of Avalonia Application”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Text field of Avalonia Application”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Hold down”">

25. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.6 s after click “Hold down”">

26. 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="other data offers only Paste and Pin: the final screen">
