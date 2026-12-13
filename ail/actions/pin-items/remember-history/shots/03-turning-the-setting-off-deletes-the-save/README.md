# RememberHistory · turning the setting off deletes the saved history

✅ **Holds.** With the setting on and "saved" copied, the data folder listing showed a History folder with order.json. After the setting was turned off, the next listing had no History folder. After copying "after", quitting from the tray and starting Shapeshifter again, holding Ctrl+V shows a history of "1 item": only "after", and no "saved".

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

- typed “saved” into “Text”
- chose “List Shapeshifter's data folder” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “after” into “Text”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "saved" with the setting on
- copied "after" after turning the setting off

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Remember history after restart”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Remember history after restart”">

4. after: click “Remember history after restart”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Remember history after restart”">

5. after: type “saved” into “Text”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “saved” into “Text”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “List Shapeshifter's data folder” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Remember history after restart”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Remember history after restart”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Copy text” in “Tool to run”">

12. after: type “after” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “after” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

15. after: click “Right-click the next click”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Right-click the next click”">

16. after: click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tray icon”">

17. after: click “Quit Shapeshifter”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Quit Shapeshifter”">

18. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="turning the setting off deletes the saved history: the final screen">
