# Capture · a password manager's secret is not recorded

✅ **Holds.** After the password manager copied "secret" marked as a secret, no notification appeared in the screens I watched. The history opened with Ctrl+V now shows "1 item", and its newest (only) item is "plain". "secret" is not in it.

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
- typed “secret” into “Text”
- chose “Copy a password” in “Tool to run”
- typed “secret” into “Password”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- "plain" copied as plain text from the test window, then "secret" copied as a password-manager secret

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “plain” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “plain” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “secret” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “secret” into “Text”">

5. after: choose “Copy a password” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy a password” in “Tool to run”">

6. after: type “secret” into “Password”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “secret” into “Password”">

7. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Run tool”">

8. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Run tool”">

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Run tool”">

11. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Run tool”">

12. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a password manager's secret is not recorded: the final screen">
