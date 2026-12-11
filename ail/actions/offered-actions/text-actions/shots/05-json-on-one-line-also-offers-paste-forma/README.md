# TextActions · JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON

✅ **Holds.** The first copy, {"a":1} on one line, listed "Paste", "Paste as file", "Upload and paste link", "Paste formatted JSON", "Search the web", "Pin to clipboard" (checked in step 6). The second copy is the same JSON over three lines; its preview reads "3 lines · 9 characters". With it selected, the Actions list shows exactly "Paste", "Paste as file", "Upload and paste link", "Paste minified JSON", "Pin to clipboard", with no "Search the web".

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
- typed “escape” into “Keys to hold, such as ctrl+v”
- typed “{
"a":1
}” into “Text”
- the text {"a":1} copied into the history
- then the same JSON spread over three lines ({ / "a":1 / }) copied after it

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “{"a":1}” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “{&quot;a&quot;:1}” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Text field of Avalonia Application”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Text field of Avalonia Application”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “escape” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Let go”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “{
"a":1
}” into “Text”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “{
&quot;a&quot;:1
}” into “Text”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: click “Text field of Avalonia Application”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Text field of Avalonia Application”">

19. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Hold down”">

20. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON: the final screen">
