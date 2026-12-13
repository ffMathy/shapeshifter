# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** After copying data in the custom format application/x-shapeshifter-test, holding Ctrl+V and tapping Right, the picker shows the item as "Other data". Its actions list holds only "Paste" (ticked, "Pastes clipboard contents as-is.") and then "Pin to clipboard".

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
- typed “opaque test data” into “Contents”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- a clipboard item of the custom format application/x-shapeshifter-test holding "opaque test data", copied from the Shapeshifter E2E Target window

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-shapeshifter-test” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-shapeshifter-test” into “Format, such as text/html”">

4. after: type “opaque test data” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “opaque test data” into “Contents”">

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

10. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="other data offers only Paste and Pin: the final screen">
