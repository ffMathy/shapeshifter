# PickFromHistory · the pasted item moves to the top

✅ **Holds.** After "older" was picked from the history and pasted (the editor showed "older"), a quick tap of Ctrl+V pasted "older" again: the editor now reads "olderolder", not "oldernewer".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the pasted item moves to the top
Given "older" and then "newer" were copied
And the user picked "older" from the history and pasted it
When the user makes a quick paste
Then "older" is pasted again
```

**Test data**

- typed “older” into “Text”
- typed “newer” into “Text”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "older" and then "newer" with the desktop Copy text tool
- picked "older" from the history in the text editor (held Ctrl+V, let go of V, tapped V, let go of Ctrl)

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “older” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “older” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “newer” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “newer” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click the text editor's text box” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. 👁 watched, type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, type “v” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Let go”">

18. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Let go”">

19. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Let go”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

22. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after click “Tap”">

23. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1 s after click “Tap”">

24. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.5 s after click “Tap”">

25. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the pasted item moves to the top: the final screen">
