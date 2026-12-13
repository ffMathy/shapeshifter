# SearchHistory · typing narrows the history, and Enter pastes into the app the user came from

✅ **Holds.** While I typed "fig" into the picker's search box, the editor's text box stayed empty. After tapping Enter the picker closed. The editor's window is active again with its caret in the text box, and the box reads "fig" exactly once.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: typing narrows the history, and Enter pastes into the app the user came from
Given "plum", "fig" and "lime" were copied
When the user starts a search and types "fig"
Then nothing reaches the text box while typing
When the user taps Enter
Then the picker closes, the other app has the focus again, and "fig" is pasted, once
```

**Test data**

- typed “plum” into “Text”
- typed “fig” into “Text”
- typed “lime” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “fig” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- copied "plum", then "fig", then "lime" with the desktop tool "Copy text"
- started the search from the text editor's text box with Ctrl+V held and S tapped

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “plum” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “plum” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “fig” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “fig” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “lime” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “lime” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “s” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “fig” into “Text field of Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “fig” into “Text field of Shapeshifter”">

16. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “enter” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="typing narrows the history, and Enter pastes into the app the user came from: the final screen">
