# SearchBar · the search begins

✅ **Holds.** After tapping S while ctrl+v was held, a search box appeared under the "Shapeshifter" title, with a magnifier and the placeholder "Search everything you copied". The footer changed from "Ctrl Release to paste · Space Keep open · V ↑↓ Move · 1–9 Jump · ←→ Actions · S Search · Del Remove · Esc Cancel" to "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the search begins
When the user presses S during the gesture
Then a search box appears under the title, with a magnifier and the placeholder "Search everything you copied"
And the footer changes to "Enter Paste · ↑↓ Move · ←→ Actions · Esc Cancel"
```

**Test data**

- typed “Hello from the search test” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- one copied text in the history: "Hello from the search test", copied from the Shapeshifter E2E Target window

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Hello from the search test” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Hello from the search test” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Hold down”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “s” into “Keys to hold, such as ctrl+v”">

11. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Tap”">

12. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Tap”">

13. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Tap”">

14. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the search begins: the final screen">
