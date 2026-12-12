# Capture · a password manager's secret is not recorded

✅ **Holds.** After the password manager copied "secret" marked as secret, no notification appeared in the watched screens. The history now shows "1 item", and its newest and only entry is "plain" (5 characters). "secret" was not recorded.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a password manager's secret is not recorded
Given "plain" was copied
When a password manager copies "secret", marked as a secret
Then no notification appears
And the newest item in the history is still "plain"
```

**Test data**

- typed “plain” into “Text”
- chose “Copy a password” in “Tool to run”
- typed “secret” into “Password”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied "plain" as normal text with the Copy text tool
- copied "secret" marked as a password with the Copy a password tool

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “plain” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “plain” into “Text”">

3. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after click “Run tool”">

4. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2 s after click “Run tool”">

5. 👁 watched, choose “Copy a password” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, choose “Copy a password” in “Tool to run”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “secret” into “Password”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “secret” into “Password”">

8. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Run tool”">

9. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Run tool”">

10. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Run tool”">

11. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Run tool”">

12. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.5 s after click “Run tool”">

13. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after click “Run tool”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: click “Text field of Avalonia Application”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Text field of Avalonia Application”">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Hold down”">

18. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Hold down”">

19. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Hold down”">

20. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a password manager's secret is not recorded: the final screen">
