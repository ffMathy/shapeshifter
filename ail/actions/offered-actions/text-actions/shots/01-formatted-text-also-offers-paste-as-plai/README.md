# TextActions · formatted text also offers Paste as plain text and Paste as Markdown

✅ **Holds.** Holding Ctrl+V opened Shapeshifter's history with the formatted item "Hello bold world" selected. Its Actions panel lists, in order, "Paste", "Paste as file", "Paste as plain text", "Paste as Markdown", "Upload and paste link", "Search the web", "Pin to clipboard", exactly as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: formatted text also offers Paste as plain text and Paste as Markdown
Given a text with formatting (bold, from a web page) was copied
When the user opens its actions
Then they are "Paste", "Paste as file", "Paste as plain text", "Paste as Markdown", "Upload and paste link", "Search the web", "Pin to clipboard"
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “Hello bold world” into “Text”
- typed “&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;” into “HTML”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied text "Hello bold world" with HTML "&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;" from the E2E target window

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “Hello bold world” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Hello bold world” into “Text”">

4. after: type “&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;” into “HTML”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Text field of Avalonia Application”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Text field of Avalonia Application”">

15. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Hold down”">

16. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Hold down”">

17. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="formatted text also offers Paste as plain text and Paste as Markdown: the final screen">
