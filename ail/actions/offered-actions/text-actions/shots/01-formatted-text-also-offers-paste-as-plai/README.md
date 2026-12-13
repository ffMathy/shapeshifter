# TextActions · formatted text also offers Paste as plain text and Paste as Markdown

✅ **Holds.** With the copied formatted text selected in the history ("Hello bold world"), the Actions list shows, in order: "Paste", "Paste as file", "Paste as plain text", "Paste as Markdown", "Upload and paste link", "Search the web", "Pin to clipboard". This matches the scenario exactly.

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
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “right” into “Keys to hold, such as ctrl+v”
- copied text "Hello bold world" together with HTML "&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;"

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “Hello bold world” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Hello bold world” into “Text”">

4. after: type “&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;p&gt;Hello &lt;b&gt;bold&lt;/b&gt; world&lt;/p&gt;” into “HTML”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, choose “Click Shapeshifter's tray icon” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Run tool”">

10. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Text field of Avalonia Application”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Text field of Avalonia Application”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.6 s after click “Hold down”">

15. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after click “Hold down”">

16. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.6 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: type “right” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “right” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Tap”">

20. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="formatted text also offers Paste as plain text and Paste as Markdown: the final screen">
