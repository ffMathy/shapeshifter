# PickFromHistory · the pasted item moves to the top

✅ **Holds.** "older" and then "newer" were copied. Picking "older" from the history (hold Ctrl+V, let go of V, Down, let go of Ctrl) pasted "older" into the field. A quick Ctrl+V tap afterwards turned the field into "olderolder": "older" was pasted again, not "newer".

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
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "older" then "newer" with the desktop Copy text tool
- picked "older" from the paste history into the target window's text field

**Steps** (22)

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

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “v” into “Keys to hold, such as ctrl+v”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “down” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Tap”">

20. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

22. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the pasted item moves to the top: the final screen">
