# ActionsList · the actions of a text

✅ **Holds.** With "dotnet run --project src/App" chosen in the picker, the Actions list shows these entries in order, each with its description: "Paste" ("Pastes clipboard contents as-is."), "Paste as file" ("Saves this text to a .txt file and pastes the file."), "Upload and paste link" ("Uploads this text to Catbox and pastes a public link to it."), "Search the web" ("Searches DuckDuckGo for this text in your browser.") and "Pin to clipboard" ("Keeps this item at the top, saved for next time."). "Paste" has a blue check mark at its end, and its title and clipboard icon are in the blue accent.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the actions of a text
Given "dotnet run --project src/App" is chosen
Then the actions are, in this order, "Paste" with "Pastes clipboard contents as-is.", "Paste as file" with "Saves this text to a .txt file and pastes the file.", "Upload and paste link", "Search the web" and "Pin to clipboard", each with its description
And "Paste" is marked as the default with a check mark, its title and icon in the accent colour
```

**Test data**

- typed “dotnet run --project src/App” into “Text”
- typed “ctrl” into “Keys to hold, such as ctrl+v”
- typed “v” into “Keys to hold, such as ctrl+v”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl down, wait 100, v down, wait 100, …” into “Steps, such as: ctrl down, v down, wait…”
- typed “ctrl down, wait 100, v down, wait 700, …” into “Steps, such as: ctrl down, v down, wait…”
- typed “300” into “Delay before the history appears, in mi…”
- typed “300” into “Text field of Shapeshifter”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "dotnet run --project src/App" copied, as the only history item

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “dotnet run --project src/App” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: type “v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “v” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: type “ctrl” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl” into “Keys to hold, such as ctrl+v”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Play a timed key sequence” in “Tool to run”">

13. after: type “ctrl down, wait 100, v down, wait 100, …” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl down, wait 100, v down, wait 100, …” into “Steps, such as: ctrl down, v down, wait…”">

14. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.8 s after click “Run tool”">

15. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Run tool”">

16. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.3 s after click “Run tool”">

17. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after click “Run tool”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tray icon”">

20. after: click<br>
   <img src="step-20.png" width="512" alt="step 20: after: click">

21. after: type “ctrl down, wait 100, v down, wait 700, …” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “ctrl down, wait 100, v down, wait 700, …” into “Steps, such as: ctrl down, v down, wait…”">

22. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.7 s after click “Run tool”">

23. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.3 s after click “Run tool”">

24. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.9 s after click “Run tool”">

25. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after click “Run tool”">

26. 👁 watched, type “300” into “Delay before the history appears, in mi…”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, type “300” into “Delay before the history appears, in mi…”">

27. after: click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Run tool”">

28. after: type “300” into “Text field of Shapeshifter”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “300” into “Text field of Shapeshifter”">

29. after: click “Text field of Avalonia Application”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Text field of Avalonia Application”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after click “Hold down”">

32. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after click “Hold down”">

33. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Hold down”">

34. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after click “Hold down”">

35. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.6 s after click “Hold down”">

36. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the actions of a text: the final screen">
