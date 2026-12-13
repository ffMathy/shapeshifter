# CoachingTips · with Tips off, copying something again shows nothing

✅ **Holds.** The "Tips" switch is off (not pressed). "Copy notifications" is on. "a" then "b" were copied, then "a" again; the status reads "Run 4, Copy text: done (OK)". None of the 16 screens watched over 8 seconds shows a tip ("Already in your history") or a "Copied" notification: only the Settings window and the target window are on screen. This covers more than 5 seconds after the copy finished, longer than a 1.5 s Copied notification would last.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: with Tips off, copying something again shows nothing
Given "Tips" is turned off in the settings
And "a", then "b" were copied
When "a" is copied again
Then neither a tip nor the "Copied" notification appears
```

**Test data**

- chose “Click Shapeshifter's tray icon” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “a” into “Text”
- typed “b” into “Text”
- copied "a", then "b", then "a" again with the Copy text tool, with Tips turned off in Settings

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Click Shapeshifter's tray icon” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Click Shapeshifter's tray icon” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Tips”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tips”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “a” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “b” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “b” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “a” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “a” into “Text”">

11. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Run tool”">

12. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Run tool”">

13. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Run tool”">

14. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Run tool”">

15. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.6 s after click “Run tool”">

16. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after click “Run tool”">

17. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.5 s after click “Run tool”">

18. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4 s after click “Run tool”">

19. 👁 watched, 4.6 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4.6 s after click “Run tool”">

20. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 5 s after click “Run tool”">

21. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 5.6 s after click “Run tool”">

22. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 6.1 s after click “Run tool”">

23. 👁 watched, 6.6 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 6.6 s after click “Run tool”">

24. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 7.1 s after click “Run tool”">

25. 👁 watched, 7.5 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 7.5 s after click “Run tool”">

26. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 8 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with Tips off, copying something again shows nothing: the final screen">
