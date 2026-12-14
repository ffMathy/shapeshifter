# SearchBar · the search begins

✅ **Holds.** After tapping S while Ctrl+V was held, a full-width search box appeared under the 'Shapeshifter' title, with a magnifier glyph and the placeholder "Search everything you copied". The footer reads "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel", with no V, 1–9, Space, S or Del.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the search begins
When the user presses S during the gesture
Then a search box appears under the title, with a magnifier and the placeholder "Search everything you copied"
And the footer changes to "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel"
```

**Test data**

- typed “hello shapeshifter” into “Text”
- typed “ctrl+shift+v” into “Keys to hold, such as ctrl+v”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- one copied item in the history: the text "hello shapeshifter" from the Shapeshifter E2E Target window

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello shapeshifter” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello shapeshifter” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+shift+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Let go”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Let go”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “s” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the search begins: the final screen">
