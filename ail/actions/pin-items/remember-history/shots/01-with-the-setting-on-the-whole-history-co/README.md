# RememberHistory · with the setting on, the whole history comes back in its order

✅ **Holds.** After the restart, holding Ctrl+V opened the picker. It listed "cherry", "banana", "apple", in that order (seen at step 20). Tapping 3 and then letting go of Ctrl+V pasted "apple": the reopened text editor's text box now reads "apple".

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
- chose “Close the text editor” in “Tool to run”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “3” into “Keys to hold, such as ctrl+v”
- "Remember history after restart" turned on in the settings
- copied "apple", then "banana", then "cherry" with the Copy text tool
- quit Shapeshifter from its tray menu, closed the text editor, then started Shapeshifter again

**Steps** (36)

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

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: click “Quit Shapeshifter”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Quit Shapeshifter”">

14. after: wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1.5 s">

15. after: choose “Close the text editor” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Close the text editor” in “Tool to run”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2 s">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “3” into “Keys to hold, such as ctrl+v”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after click “Let go”">

28. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Let go”">

29. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after click “Let go”">

30. 👁 watched, 2.1 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.1 s after click “Let go”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

33. 👁 watched, 0.8 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.8 s after click “Let go”">

34. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Let go”">

35. 👁 watched, 2.3 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.3 s after click “Let go”">

36. 👁 watched, 3 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 3 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="with the setting on, the whole history comes back in its order: the final screen">
