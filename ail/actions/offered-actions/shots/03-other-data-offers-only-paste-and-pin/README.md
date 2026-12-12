# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** With an application/x-shapeshifter-test item copied (preview reads "Other data"), the picker's Actions list after tapping Right shows exactly "Paste" ("Pastes clipboard contents as-is.") then "Pin to clipboard" ("Keeps this item at the top, saved for next time."), and nothing else.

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
- typed “application/x-shapeshifter-test” into “Format, such as text/html”
- typed “custom-data-123” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a clipboard item in the custom format application/x-shapeshifter-test with contents "custom-data-123", copied from the Shapeshifter E2E Target window

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-shapeshifter-test” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-shapeshifter-test” into “Format, such as text/html”">

4. after: type “custom-data-123” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “custom-data-123” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Hold down”">

11. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Hold down”">

12. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="other data offers only Paste and Pin: the final screen">
