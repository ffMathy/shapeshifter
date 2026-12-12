# SearchHistory · Escape gives the focus back without pasting

✅ **Holds.** After Escape the picker is gone and nothing was pasted: the editor holds neither "first" nor "second". The "a" tapped next, without clicking the editor, appears in the editor's text box ("Text field of Avalonia Application": a), so the other app had the focus back.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Escape gives the focus back without pasting
Given "first" and "second" were copied
When the user starts a search, types "first" and taps Escape
Then the picker closes, nothing is pasted, and what the user types next reaches the other app
```

**Test data**

- typed “first” into “Text”
- typed “second” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “first” into “Text field of Shapeshifter”
- typed “escape” into “Keys to hold, such as ctrl+v”
- typed “a” into “Keys to hold, such as ctrl+v”
- copied "first" then "second" with the Copy text tool

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “second” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “second” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “s” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “first” into “Text field of Shapeshifter”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “first” into “Text field of Shapeshifter”">

14. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “escape” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: type “a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “a” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Escape gives the focus back without pasting: the final screen">
