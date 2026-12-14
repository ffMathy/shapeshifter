# RememberHistory · turning the setting off deletes the saved history

✅ **Holds.** With the setting on and "saved" copied, the data folder listing showed History/order.json. After turning the setting off, the listing showed no History folder. After copying "after", quitting from the tray and starting Shapeshifter again, holding Ctrl+V opens a picker whose history lists only "after" (1 item), not "saved".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: turning the setting off deletes the saved history
Given the setting was turned on and "saved" was copied
Then a "History" folder with an "order.json" file is in Shapeshifter's data folder
When the user turns the setting off
Then that folder is gone
When "after" is copied and the user quits and starts Shapeshifter again
Then the history does not show "saved"
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “saved” into “Text”
- chose “List Shapeshifter's data folder” in “Tool to run”
- typed “after” into “Text”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Click the text editor's text box” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- turned "Remember history after restart" on, copied "saved", turned it off, copied "after", then quit and restarted Shapeshifter

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Remember history after restart”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Remember history after restart”">

5. after: click “Remember history after restart”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Remember history after restart”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “saved” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “saved” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “List Shapeshifter's data folder” in “Tool to run”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Remember history after restart”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Remember history after restart”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Remember history after restart”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Remember history after restart”">

14. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Copy text” in “Tool to run”">

15. after: type “saved” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “saved” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “List Shapeshifter's data folder” in “Tool to run”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: click “Remember history after restart”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Remember history after restart”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Copy text” in “Tool to run”">

22. after: type “after” into “Text”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “after” into “Text”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: click “Right-click the next click”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Right-click the next click”">

25. after: click “Tray icon”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tray icon”">

26. after: click “Quit Shapeshifter”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Quit Shapeshifter”">

27. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: wait 2 s<br>
   <img src="step-29.png" width="512" alt="step 29: after: wait 2 s">

30. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Click the text editor's text box” in “Tool to run”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="turning the setting off deletes the saved history: the final screen">
