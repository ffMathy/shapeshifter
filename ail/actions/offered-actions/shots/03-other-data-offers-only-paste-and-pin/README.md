# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** With Ctrl+V held, the picker shows the item "application/x-custom-data" (preview reads "Other data"). After tapping Right, the Actions list holds exactly two actions: "Paste" ("Pastes clipboard contents as-is.") and "Pin to clipboard" ("Keeps this item at the top, saved for next time."), as the scenario says.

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
- typed “application/x-custom-data” into “Format, such as text/html”
- typed “custom payload 123” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- typed “right” into “Keys to hold, such as ctrl+v”
- a clipboard item copied in the custom format application/x-custom-data with contents "custom payload 123" (neither text, image nor files)

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-custom-data” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-custom-data” into “Format, such as text/html”">

4. after: type “custom payload 123” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “custom payload 123” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Click the text editor's text box” in “Tool to run”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Hold down”">

17. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Hold down”">

18. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Hold down”">

19. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Hold down”">

20. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Hold down”">

21. after: click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Hold down”">

22. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “right” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Tap”">

24. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after click “Tap”">

25. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Tap”">

26. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="other data offers only Paste and Pin: the final screen">
