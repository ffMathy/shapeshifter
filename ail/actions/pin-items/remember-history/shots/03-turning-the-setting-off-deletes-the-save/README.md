# RememberHistory · turning the setting off deletes the saved history

✅ **Holds.** With the setting on and 'saved' copied, listing the data folder showed History/order.json. After the setting was turned off, listing again showed no History folder. After copying 'after', quitting from the tray and starting again, holding Ctrl+V opens a picker whose history shows just 1 item, 'after', and no 'saved'.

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
- copied 'saved' with the setting on, then 'after' after turning it off

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Remember history after restart”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Remember history after restart”">

4. after: type “saved” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “saved” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “List Shapeshifter's data folder” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “List Shapeshifter's data folder” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Remember history after restart”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Remember history after restart”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy text” in “Tool to run”">

11. after: type “after” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “after” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Right-click the next click”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Right-click the next click”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

15. after: click “Quit Shapeshifter”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Quit Shapeshifter”">

16. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="turning the setting off deletes the saved history: the final screen">
