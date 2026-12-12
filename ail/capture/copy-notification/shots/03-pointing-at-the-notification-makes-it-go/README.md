# CopyNotification · pointing at the notification makes it go away

❌ **Does not hold.** After Run tool the "Copied · 1 item in your history" notification appeared at the bottom centre (screen at 0.8 s). The tool's status says the pointer was then put on it (screen pixel 622,706) and that "0.5 s later the notification is still there". The watched screens agree: it stays visible at 1.0, 1.3, 1.5, 1.8 and 2.0 s and only disappears by 2.3 s, its normal ~1.5 s lifetime. The scenario says pointing at it makes it "gone at once".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pointing at the notification makes it go away
Given a notification is on screen
When the user moves the pointer onto it
Then it is gone at once
```

**Test data**

- chose “Copy text and point at the notification” in “Tool to run”
- typed “pointer-test-7341” into “Text”
- copied the text "pointer-test-7341" in the target app, giving 1 item in the history

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and point at the notification” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and point at the notification” in “Tool to run”">

3. after: type “pointer-test-7341” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “pointer-test-7341” into “Text”">

4. 👁 watched, 0.3 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.3 s after click “Run tool”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.8 s after click “Run tool”">

7. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Run tool”">

8. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.3 s after click “Run tool”">

9. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Run tool”">

10. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.8 s after click “Run tool”">

11. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Run tool”">

12. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.3 s after click “Run tool”">

13. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.5 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="pointing at the notification makes it go away: the final screen">
