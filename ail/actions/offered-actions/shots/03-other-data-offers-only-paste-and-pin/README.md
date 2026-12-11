# OfferedActions · other data offers only Paste and Pin

✅ **Holds.** After copying an opaque 'application/x-shapeshifter-test' format, holding Ctrl+V and tapping Right opens the actions for the item (shown as "Other data"). The list holds only "Paste" (ticked as the default) and then "Pin to clipboard".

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
- typed “Right” into “Keys to hold, such as ctrl+v”
- a clipboard item of the custom format application/x-shapeshifter-test holding "opaque test data"

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Copy as a format” in “Tool to run”">

2. before: type “application/x-shapeshifter-test” into “Format, such as text/html”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “application/x-shapeshifter-test” into “Format, such as text/html”">

3. before: type “opaque test data” into “Contents”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “opaque test data” into “Contents”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. before: click “Hold down”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Hold down”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, type “Right” into “Keys to hold, such as ctrl+v”">

11. before: click “Tap”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="other data offers only Paste and Pin: the final screen">
