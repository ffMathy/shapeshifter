# WhatSearchFinds · copied HTML is searched by its words, not its markup

✅ **Holds.** Searching "marker" showed "No matches" in the picker (step 18), so the markup's class name isn't searched. Searching "hello tangerine" and pressing Enter pasted "Hello tangerine" into the target window. Reading the clipboard now lists the text/html format with HTML &lt;span class="marker"&gt;Hello tangerine&lt;/span&gt;, so the fragment is on the clipboard as HTML.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copied HTML is searched by its words, not its markup
Given a web page fragment "Hello tangerine" was copied, with a class name "marker" in its markup only
When the user searches for "marker"
Then the picker shows "No matches"
When the user searches for "hello tangerine" instead and taps Enter
Then the fragment is back on the clipboard, as HTML
```

**Test data**

- chose “Copy text and HTML” in “Tool to run”
- typed “Hello tangerine” into “Text”
- typed “&lt;span class="marker"&gt;Hello tangerine&lt;/s…” into “HTML”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “marker” into “Text field of Shapeshifter”
- typed “hello tangerine” into “Text field of Shapeshifter”
- chose “Read the clipboard” in “Tool to run”
- an HTML fragment copied with text "Hello tangerine" and HTML &lt;span class="marker"&gt;Hello tangerine&lt;/span&gt;

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “Hello tangerine” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Hello tangerine” into “Text”">

4. after: type “&lt;span class="marker"&gt;Hello tangerine&lt;/s…” into “HTML”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “&lt;span class=&quot;marker&quot;&gt;Hello tangerine&lt;/s…” into “HTML”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “space” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “s” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. after: type “marker” into “Text field of Shapeshifter”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “marker” into “Text field of Shapeshifter”">

18. after: type “hello tangerine” into “Text field of Shapeshifter”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “hello tangerine” into “Text field of Shapeshifter”">

19. after: type “marker” into “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “marker” into “Text field of Shapeshifter”">

20. after: type “hello tangerine” into “Text field of Shapeshifter”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “hello tangerine” into “Text field of Shapeshifter”">

21. after: press Enter on “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press Enter on “Text field of Shapeshifter”">

22. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copied HTML is searched by its words, not its markup: the final screen">
