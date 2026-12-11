# OfferedActions · plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin

✅ **Holds.** With ctrl+v held, the picker showed "hello world". After Right was tapped, the focus moved to the Actions list, which reads "Paste", "Paste as file", "Upload and paste link", "Search the web", "Pin to clipboard", in that order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin
Given a plain text was copied
When the user holds Ctrl+V until the picker appears and taps Right
Then the actions are "Paste", "Paste as file", "Upload and paste link", "Search the web", "Pin to clipboard", in that order
```

**Test data**

- typed “hello world” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- plain text "hello world" copied to the clipboard

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “hello world” into “Text”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “hello world” into “Text”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

4. before: click “Hold down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Hold down”">

5. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.6 s after click “Hold down”">

6. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after click “Hold down”">

7. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.6 s after click “Hold down”">

8. 👁 watched, click “Hold down”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, click “Hold down”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

12. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 2 s after click “Hold down”">

13. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.6 s after click “Hold down”">

14. 👁 watched, type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, type “right” into “Keys to hold, such as ctrl+v”">

15. before: click “Tap”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Tap”">

16. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 0.5 s after click “Tap”">

17. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1.1 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="plain text offers Paste, Paste as file, Upload and paste link, Search the web, and Pin: the final screen">
