# HistoryRow · a pinned item

✅ **Holds.** After reopening the picker about five minutes after pinning, the 'public void Main() {' row sits at the top of the history. At its end a pin in the accent blue comes right before "5 min ago".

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
- the text "public void Main() {" copied in the window "Shapeshifter E2E Target" and pinned from the picker about five minutes before reopening (an earlier pin of the same text was unpinned and redone because the wait overran)

**Steps** (35)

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

8. after: wait 15 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 15 s">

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

15. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Hold down”">

16. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Hold down”">

17. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Hold down”">

18. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Hold down”">

19. after: click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Hold down”">

20. after: click “Unpin from clipboard”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Unpin from clipboard”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Hold down”">

24. after: click “Pin to clipboard”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Pin to clipboard”">

25. after: click “Pin to clipboard”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Pin to clipboard”">

26. after: click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Let go”">

27. after: wait 15 s<br>
   <img src="step-27.png" width="512" alt="step 27: after: wait 15 s">

28. after: wait 15 s<br>
   <img src="step-28.png" width="512" alt="step 28: after: wait 15 s">

29. after: wait 15 s<br>
   <img src="step-29.png" width="512" alt="step 29: after: wait 15 s">

30. after: wait 15 s<br>
   <img src="step-30.png" width="512" alt="step 30: after: wait 15 s">

31. after: wait 15 s<br>
   <img src="step-31.png" width="512" alt="step 31: after: wait 15 s">

32. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.8 s after click “Hold down”">

33. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Hold down”">

34. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.3 s after click “Hold down”">

35. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item: the final screen">
