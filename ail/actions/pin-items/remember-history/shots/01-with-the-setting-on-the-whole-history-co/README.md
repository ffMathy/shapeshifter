# RememberHistory · with the setting on, the whole history comes back in its order

✅ **Holds.** After Shapeshifter was quit from its tray menu, the text editor was closed and Shapeshifter was started again, holding Ctrl+V opened the picker with the restored history, newest first: cherry, banana, apple. Tapping 3 and letting go of Ctrl pasted "apple": the editor's text box now reads "apple".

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
- "Remember history after restart" turned on in Shapeshifter's settings
- "apple", "banana" and "cherry" copied in that order with the Copy text tool

**Steps** (38)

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

10. after: click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tray icon”">

11. after: click “Right-click the next click”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Right-click the next click”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

13. after: click “Quit Shapeshifter”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Quit Shapeshifter”">

14. after: choose “Close the text editor” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Close the text editor” in “Tool to run”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

19. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Hold down”">

20. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Hold down”">

21. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Hold down”">

22. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Hold down”">

23. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after click “Hold down”">

24. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.1 s after click “Hold down”">

25. after: click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Hold down”">

26. after: type “3” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “3” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

28. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.6 s after click “Let go”">

29. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Let go”">

30. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Let go”">

31. 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, type “ctrl+v” into “Keys to hold, such as ctrl+v”">

32. after: click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Let go”">

33. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.5 s after click “Let go”">

34. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1 s after click “Let go”">

35. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.6 s after click “Let go”">

36. 👁 watched, 2 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2 s after click “Let go”">

37. 👁 watched, 2.6 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 2.6 s after click “Let go”">

38. 👁 watched, 3.1 s after click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 3.1 s after click “Let go”">

**The screen it ended on**, after: click “Let go”

<img src="final.png" width="512" alt="with the setting on, the whole history comes back in its order: the final screen">
