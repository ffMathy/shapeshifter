# RememberHistory · with the setting on, the whole history comes back in its order

✅ **Holds.** After restarting with "Remember history after restart" on, holding Ctrl+V opened the picker listing "cherry", "banana", "apple" in that order. Tapping 3 and letting go pasted "apple" into the editor's text box, which now reads "apple".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: with the setting on, the whole history comes back in its order
Given "Remember history after restart" was turned on in the settings
And "apple", "banana" and "cherry" were copied, in that order
When the user quits Shapeshifter from its tray menu, closes the app they copied from, and starts Shapeshifter again
And holds Ctrl+V until the picker appears
Then the history lists "cherry", "banana", "apple", in that order
And tapping 3 and letting go of Ctrl pastes "apple"
```

**Test data**

- typed “apple” into “Text”
- typed “banana” into “Text”
- typed “cherry” into “Text”
- chose “Click Shapeshifter's tray icon” in “Tool to run”
- typed “right” into “Button: left (empty) or right”
- chose “Close the text editor” in “Tool to run”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “3” into “Keys to hold, such as ctrl+v”
- "Remember history after restart" turned on in Shapeshifter's settings
- copied "apple", then "banana", then "cherry" with the Copy text tool
- quit Shapeshifter from the tray menu, closed the text editor, started Shapeshifter again with default options

**Steps** (34)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Remember history after restart”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Remember history after restart”">

4. after: type “apple” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “apple” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “banana” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “banana” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “cherry” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “cherry” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Right-click the next click”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Right-click the next click”">

11. after: click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tray icon”">

12. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

13. after: type “right” into “Button: left (empty) or right”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “right” into “Button: left (empty) or right”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Quit Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Quit Shapeshifter”">

16. after: choose “Close the text editor” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Close the text editor” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Hold down”">

25. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after click “Hold down”">

26. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after click “Hold down”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “3” into “Keys to hold, such as ctrl+v”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

31. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.5 s after click “Let go”">

32. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Let go”">

33. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.5 s after click “Let go”">

34. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="with the setting on, the whole history comes back in its order: the final screen">
