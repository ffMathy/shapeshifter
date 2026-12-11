# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** After holding Ctrl+V and tapping Right on the item copied as application/x-shapeshifter-test (shown as "Other data"), the Actions list shows exactly "Paste" then "Pin to clipboard".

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
- typed “opaque test data 123” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a clipboard item of the custom format application/x-shapeshifter-test with contents "opaque test data 123"

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-shapeshifter-test” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-shapeshifter-test” into “Format, such as text/html”">

4. after: type “opaque test data 123” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “opaque test data 123” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 1.5 s">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. 👁 watched, 0.5 s after wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after wait 2 s">

13. 👁 watched, 1 s after wait 2 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after wait 2 s">

14. 👁 watched, 1.5 s after wait 2 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after wait 2 s">

15. 👁 watched, click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, click “Let go”">

16. after: wait 2 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 2 s">

17. after: click “Text field of Avalonia Application”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Text field of Avalonia Application”">

18. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after click “Hold down”">

19. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.2 s after click “Hold down”">

20. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.6 s after click “Hold down”">

21. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.1 s after click “Hold down”">

22. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.6 s after click “Hold down”">

23. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after click “Hold down”">

24. after: click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Hold down”">

25. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="other data offers only Paste and Pin: the final screen">
