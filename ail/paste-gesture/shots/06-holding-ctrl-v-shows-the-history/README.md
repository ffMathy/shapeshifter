# PasteGesture · holding Ctrl+V shows the history

✅ **Holds.** While Ctrl and V were held, the Shapeshifter picker appeared with "newest" chosen (highlighted at the top of History, "first" below it). Letting go of V kept the picker up. Letting go of Ctrl closed it within a second, and the target text box now reads "newest" exactly once.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: holding Ctrl+V shows the history
Given "first" and then "newest" were copied
When the user holds Ctrl and holds V for the show delay
Then the picker appears with "newest" chosen
When the user lets go of V and then of Ctrl
Then the picker closes and "newest" is pasted, once
```

**Test data**

- typed “first” into “Text”
- typed “newest” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- copied "first" and then "newest" with the Copy text desktop tool

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first” into “Text”">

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

8. 👁 watched, 0.3 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.3 s after click “Hold down”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.9 s after click “Hold down”">

11. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.2 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “v” into “Keys to hold, such as ctrl+v”">

15. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Let go”">

16. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Let go”">

17. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Let go”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Let go”">

21. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="holding Ctrl+V shows the history: the final screen">
