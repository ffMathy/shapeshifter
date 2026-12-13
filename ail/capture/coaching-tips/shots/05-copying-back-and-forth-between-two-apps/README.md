# CoachingTips · copying back and forth between two apps shows a tip

✅ **Holds.** The tool ran the sequence: the text editor copied "alpha", a quick Ctrl+V pasted it in the terminal (XTerm), and the editor then copied "beta". On watched screen 3, about 3 s after the click, a tip showed in the notification's place. Its title was "Did you know?" and its text was "You can copy several things from Shapeshifter.EndToEnd.TargetApp first, then hold Ctrl+V in XTerm to pick each one from your history." It names the first app and the other app, as the scenario says. This was the first run of the session, and no tip appeared before it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: copying back and forth between two apps shows a tip
Given no tip was shown in the last five minutes
And the user copied something in one app and pasted it with a quick Ctrl+V in another
When, less than 30 seconds after that copy, they copy something new in the first app
Then a tip appears: "Did you know?", "You can copy several things from {first app} first, then hold Ctrl+V in {other app} to pick each one from your history."
```

**Test data**

- chose “Copy, paste in the terminal and copy ag…” in “Tool to run”
- typed “alpha” into “First text”
- typed “beta” into “Second text”
- copied "alpha" in the text editor (Shapeshifter.EndToEnd.TargetApp), pasted it with a quick Ctrl+V in XTerm, then copied "beta" in the text editor within 30 seconds

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy, paste in the terminal and copy ag…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy, paste in the terminal and copy ag…” in “Tool to run”">

3. after: type “alpha” into “First text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “alpha” into “First text”">

4. after: type “beta” into “Second text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “beta” into “Second text”">

5. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Run tool”">

6. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Run tool”">

7. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Run tool”">

8. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Run tool”">

9. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after click “Run tool”">

10. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6 s after click “Run tool”">

11. 👁 watched, 7.1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7.1 s after click “Run tool”">

12. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 8.1 s after click “Run tool”">

13. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 9 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying back and forth between two apps shows a tip: the final screen">
