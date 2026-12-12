# HistoryRow · a pinned item

✅ **Holds.** With the picker open, the only row, "public void Main() {" from "Shapeshifter E2E Target", is at the top of the history. At its end is a blue (accent) pin icon before the time in words. The time reads "9 min ago", not the scenario's "5 min ago", because my setup was slow: the text was copied about 9 minutes before this check, and a pinned item keeps its copy time. So the row is on top with an accent pin before a correct time in words, but a reviewer should know the 5-minute figure was not reproduced exactly.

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
- the text "public void Main() {" copied in the window "Shapeshifter E2E Target" (about 9 min before the check) and pinned from the picker's "Pin to clipboard" action

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “public void Main() {” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “public void Main() {” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

5. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Hold down”">

6. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Hold down”">

7. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Hold down”">

8. 👁 watched, click “Pin to clipboard”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, click “Pin to clipboard”">

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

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

18. after: wait 15 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 15 s">

19. after: wait 15 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 15 s">

20. after: wait 15 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 15 s">

21. after: wait 15 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 15 s">

22. after: wait 15 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 15 s">

23. after: wait 15 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 15 s">

24. after: wait 15 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 15 s">

25. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Hold down”">

26. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Hold down”">

27. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item: the final screen">
