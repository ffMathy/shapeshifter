# KeepHistoryOpen · Escape closes a history kept open, without pasting

✅ **Holds.** After holding Ctrl+V and tapping Space, the picker stayed open even after V and then Ctrl were let go. Tapping Escape closed it: no picker shows now, and the editor's text box is still empty, so neither "newest" nor "stay" was pasted.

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
- copied "stay" and then "newest" with the Copy text desktop tool

**Steps** (16)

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

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “v” into “Keys to hold, such as ctrl+v”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “escape” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Escape closes a history kept open, without pasting: the final screen">
