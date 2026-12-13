# WhatSearchFinds · copied HTML is searched by its words, not its markup

✅ **Holds.** Searching "marker" showed "No matches" (seen at step 17), so the class name in the markup was not searched. After searching "hello tangerine" and tapping Enter, "Hello tangerine" was pasted into the editor. Reading the clipboard shows the formats include text/html, with HTML: &lt;p class="marker"&gt;Hello tangerine&lt;/p&gt;, so the fragment is back on the clipboard as HTML.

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
- typed “&lt;p class="marker"&gt;Hello tangerine&lt;/p&gt;” into “HTML”
- typed “Hello tangerine” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “marker” into “Text field of Shapeshifter”
- typed “hello tangerine” into “Text field of Shapeshifter”
- typed “enter” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- an HTML fragment &lt;p class="marker"&gt;Hello tangerine&lt;/p&gt; copied with the plain text "Hello tangerine"

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “&lt;p class="marker"&gt;Hello tangerine&lt;/p&gt;” into “HTML”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;p class=&quot;marker&quot;&gt;Hello tangerine&lt;/p&gt;” into “HTML”">

4. after: type “Hello tangerine” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Hello tangerine” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Text field of Avalonia Application”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Text field of Avalonia Application”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Hold down”">

12. after: click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Hold down”">

13. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “space” into “Keys to hold, such as ctrl+v”">

14. after: click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tap”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “s” into “Keys to hold, such as ctrl+v”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. after: type “marker” into “Text field of Shapeshifter”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “marker” into “Text field of Shapeshifter”">

21. after: type “hello tangerine” into “Text field of Shapeshifter”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “hello tangerine” into “Text field of Shapeshifter”">

22. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “enter” into “Keys to hold, such as ctrl+v”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copied HTML is searched by its words, not its markup: the final screen">
