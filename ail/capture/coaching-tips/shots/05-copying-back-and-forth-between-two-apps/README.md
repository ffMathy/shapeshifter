# CoachingTips · copying back and forth between two apps shows a tip

✅ **Holds.** After the text editor copied "first copy", a quick Ctrl+V pasted it in XTerm and the editor copied "second copy" seconds later, a tip appeared (watched screens 3–10): "Did you know?" / "You can copy several things from Shapeshifter.EndToEnd.TargetApp first, then hold Ctrl+V in XTerm to pick each one from your history." It names the first app and the other app, as the scenario states.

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
- typed “first copy” into “First text”
- typed “second copy” into “Second text”
- the text editor copied "first copy", a quick Ctrl+V pasted it into XTerm, then the text editor copied "second copy"

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy, paste in the terminal and copy ag…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy, paste in the terminal and copy ag…” in “Tool to run”">

3. after: type “first copy” into “First text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “first copy” into “First text”">

4. after: type “second copy” into “Second text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “second copy” into “Second text”">

5. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.8 s after click “Run tool”">

6. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after click “Run tool”">

7. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.4 s after click “Run tool”">

8. 👁 watched, 3.2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.2 s after click “Run tool”">

9. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4 s after click “Run tool”">

10. 👁 watched, 4.8 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.8 s after click “Run tool”">

11. 👁 watched, 5.6 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 5.6 s after click “Run tool”">

12. 👁 watched, 6.4 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6.4 s after click “Run tool”">

13. 👁 watched, 7.2 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 7.2 s after click “Run tool”">

14. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 8 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="copying back and forth between two apps shows a tip: the final screen">
