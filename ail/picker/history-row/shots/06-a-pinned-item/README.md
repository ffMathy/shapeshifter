# HistoryRow · a pinned item

✅ **Holds.** The pinned row "public void Main() {" is the top (and only) row, with a blue accent pin right before the time "8 min ago". The Given wasn't met exactly: about 8 minutes, not 5, had passed since the copy at step 2, because each step adds its own time to the 15 s waits. The time therefore says "8 min ago", not the scenario's "5 min ago", but it is accurate for the time that passed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item
Given "public void Main() {" was copied and pinned five minutes ago
Then its row sits at the top with a pin in the accent colour before "5 min ago"
```

**Test data**

- typed “public void Main() {” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- the text "public void Main() {" copied in the window "Shapeshifter E2E Target" and pinned through the picker's "Pin to clipboard" action, about 8 minutes before the check

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “public void Main() {” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “public void Main() {” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. after: click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Hold down”">

6. after: click “Pin to clipboard”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Pin to clipboard”">

7. after: click “Let go”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Let go”">

8. after: wait 15 s, not the 150 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 15 s, not the 150 s asked for: a wait is at most 15 s, so a longer one takes several">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item: the final screen">
