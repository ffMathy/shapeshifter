# WhatSearchFinds · copied HTML is searched by its words, not its markup

✅ **Holds.** Searching "marker" showed "No matches" in the picker, because "marker" is only in the markup. Searching "hello tangerine" and tapping Enter put the item back on the clipboard. Reading the clipboard then reported the format text/html with "HTML: &lt;p class=\"marker\"&gt;Hello tangerine&lt;/p&gt;", so the fragment is back as HTML.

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
- a fragment copied as text "Hello tangerine" with HTML &lt;p class="marker"&gt;Hello tangerine&lt;/p&gt;

**Steps** (31)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and HTML” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and HTML” in “Tool to run”">

3. after: type “&lt;p class="marker"&gt;Hello tangerine&lt;/p&gt;” into “HTML”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “&lt;p class=&quot;marker&quot;&gt;Hello tangerine&lt;/p&gt;” into “HTML”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Hello tangerine” into “Text”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Hello tangerine” into “Text”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Text field of Avalonia Application”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Text field of Avalonia Application”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “space” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Let go”">

17. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Let go”">

18. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Let go”">

19. after: click “Let go”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Let go”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Let go”">

22. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Let go”">

23. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Let go”">

24. after: click “Let go”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Let go”">

25. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “s” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: type “marker” into “Text field of Shapeshifter”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “marker” into “Text field of Shapeshifter”">

28. after: type “hello tangerine” into “Text field of Shapeshifter”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “hello tangerine” into “Text field of Shapeshifter”">

29. after: type “enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “enter” into “Keys to hold, such as ctrl+v”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-31.png" width="512" alt="step 31: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copied HTML is searched by its words, not its markup: the final screen">
