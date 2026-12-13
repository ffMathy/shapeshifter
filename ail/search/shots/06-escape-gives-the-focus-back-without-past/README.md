# SearchHistory · Escape gives the focus back without pasting

✅ **Holds.** After the search for "first" and the Escape tap, the Shapeshifter picker is gone. The target app's text box was empty right after Escape, so neither "first" nor "second" was pasted. The "x" tapped next now shows in "Text field of Avalonia Application", so the focus went back to the other app.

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
- typed “x” into “Keys to hold, such as ctrl+v”
- copied "first", then "second", with the desktop tools' Copy text

**Steps** (17)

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

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “first” into “Text field of Shapeshifter”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “first” into “Text field of Shapeshifter”">

15. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “escape” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “x” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Escape gives the focus back without pasting: the final screen">
