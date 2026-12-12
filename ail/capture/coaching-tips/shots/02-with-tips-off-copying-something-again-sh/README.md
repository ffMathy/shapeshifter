# CoachingTips · with Tips off, copying something again shows nothing

✅ **Holds.** With the Tips switch off (not pressed) and "a", then "b" copied, copying "a" again (Run 3, Copy text: done (OK)) showed nothing. On all 8 screens watched over 8 seconds there was no tip and no "Copied" notification. Copy notifications is on, so a "Copied" notification could have shown.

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

- typed “a” into “Text”
- typed “b” into “Text”
- clipboard history: "a", then "b" copied, then "a" copied again, all with Tips turned off

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Tips”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tips”">

4. after: type “a” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “b” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “b” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “a” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a” into “Text”">

9. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Run tool”">

10. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Run tool”">

11. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Run tool”">

12. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4.1 s after click “Run tool”">

13. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 5 s after click “Run tool”">

14. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 6 s after click “Run tool”">

15. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 7.1 s after click “Run tool”">

16. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 8 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="with Tips off, copying something again shows nothing: the final screen">
