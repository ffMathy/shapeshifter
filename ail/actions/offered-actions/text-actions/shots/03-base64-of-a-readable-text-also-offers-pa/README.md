# TextActions · Base64 of a readable text also offers Paste decoded Base64

✅ **Holds.** With "aGVsbG8gd29ybGQ=" copied and the history opened by holding Ctrl+V, the item's Actions panel lists "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard". These are exactly the actions the scenario names, in the same order.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Base64 of a readable text also offers Paste decoded Base64
Given the Base64 of a readable text, such as "aGVsbG8gd29ybGQ=", was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard"
```

**Test data**

- typed “aGVsbG8gd29ybGQ=” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the Base64 text "aGVsbG8gd29ybGQ=" copied from the E2E target window

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “aGVsbG8gd29ybGQ=” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “aGVsbG8gd29ybGQ=” into “Text”">

3. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.6 s after click “Run tool”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.6 s after click “Run tool”">

8. 👁 watched, click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, click “Tray icon”">

9. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Tray icon”">

10. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Tray icon”">

11. 👁 watched, 1.6 s after click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Tray icon”">

12. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after click “Tray icon”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Text field of Avalonia Application”">

15. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

16. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Hold down”">

17. 👁 watched, 1.2 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.2 s after click “Hold down”">

18. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="Base64 of a readable text also offers Paste decoded Base64: the final screen">
