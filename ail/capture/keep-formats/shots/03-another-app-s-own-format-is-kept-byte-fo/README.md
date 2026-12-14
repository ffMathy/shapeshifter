# KeepFormats · another app's own format is kept byte for byte

✅ **Holds.** After picking the acme item from the history and releasing Ctrl to paste it, Read the clipboard reports "Formats: TARGETS MULTIPLE application/x-acme-widget · application/x-acme-widget: a c m e - w i d g e t - 4 2 p · a y l o a d". That is the same format with the same bytes "acme-widget-42 payload" that were copied before "plain after acme".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: another app's own format is kept byte for byte
Given an app copied data in a format only it knows
And some text was copied after it
When the user picks that item from the history and pastes it
Then the clipboard offers that format with exactly the same bytes
```

**Test data**

- chose “Copy as a format” in “Tool to run”
- typed “application/x-acme-widget” into “Format, such as text/html”
- typed “acme-widget-42 payload” into “Contents”
- chose “Copy text” in “Tool to run”
- typed “plain after acme” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- a copy in the app-only format application/x-acme-widget holding "acme-widget-42 payload"
- the text "plain after acme" copied after it

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy as a format” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy as a format” in “Tool to run”">

3. after: type “application/x-acme-widget” into “Format, such as text/html”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “application/x-acme-widget” into “Format, such as text/html”">

4. after: type “acme-widget-42 payload” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “acme-widget-42 payload” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “plain after acme” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “plain after acme” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: click “Text field of Avalonia Application”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Text field of Avalonia Application”">

11. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after click “Hold down”">

13. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Hold down”">

14. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after click “Hold down”">

15. after: click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Hold down”">

16. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “v” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Read the clipboard” in “Tool to run”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="another app's own format is kept byte for byte: the final screen">
