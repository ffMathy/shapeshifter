# TextActions · JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON

✅ **Holds.** For the one-line {"a":1}, the actions were "Paste", "Paste as file", "Upload and paste link", "Paste formatted JSON", "Search the web", "Pin to clipboard" (seen with it selected before letting go). For the same JSON over three lines (preview reads "3 lines · 12 characters"), the actions panel now lists "Paste", "Paste as file", "Upload and paste link", "Paste minified JSON", "Pin to clipboard". There is no "Search the web", exactly as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON
Given the text "{\"a\":1}" was copied, and then the same JSON spread over three lines
When the user opens the actions of each
Then the first's are "Paste", "Paste as file", "Upload and paste link", "Paste formatted JSON", "Search the web", "Pin to clipboard"
And the second's are "Paste", "Paste as file", "Upload and paste link", "Paste minified JSON", "Pin to clipboard"
```

**Test data**

- typed “{"a":1}” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “{
  "a": 1
}” into “Text”
- copied the text {"a":1} from the E2E target window
- then copied the same JSON spread over three lines: {, "a": 1, }

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “{"a":1}” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “{&quot;a&quot;:1}” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Copied · 1 item in your history”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Copied · 1 item in your history”">

5. after: click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tray icon”">

6. after: click “Text field of Avalonia Application”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Text field of Avalonia Application”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Hold down”">

9. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Hold down”">

10. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.6 s after click “Hold down”">

11. after: click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Hold down”">

12. after: click “Let go”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Let go”">

13. after: type “{
  "a": 1
}” into “Text”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “{
  &quot;a&quot;: 1
}” into “Text”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Hold down”">

17. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Hold down”">

18. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON: the final screen">
