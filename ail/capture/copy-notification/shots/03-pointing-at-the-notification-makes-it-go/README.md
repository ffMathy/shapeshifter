# CopyNotification · pointing at the notification makes it go away

✅ **Holds.** In the watched screens the "Copied · 2 items in your history" notification appears at the bottom centre at 0.9 s and is still there at 1.1 s. By 1.3 s it is gone, far sooner than its 1.5 s lifetime would end (about 2.4 s). The tool's status confirms the timing: "the notification ... was on screen for 136 ms before the pointer reached it; the pointer is on it now · 0.5 s later the notification is gone". So pointing at the notification dismissed it at once.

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
- typed “hover-dismiss-7319” into “Text”
- typed “hover-dismiss-8426” into “Text”
- copied the text "hover-dismiss-8426" in the target text editor so a Copied notification appeared

**Steps** (28)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text and point at the notification” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text and point at the notification” in “Tool to run”">

3. after: type “hover-dismiss-7319” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “hover-dismiss-7319” into “Text”">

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

9. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after click “Run tool”">

10. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.8 s after click “Run tool”">

11. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Run tool”">

12. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.3 s after click “Run tool”">

13. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.6 s after click “Run tool”">

14. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.8 s after click “Run tool”">

15. 👁 watched, type “hover-dismiss-8426” into “Text”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, type “hover-dismiss-8426” into “Text”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. 👁 watched, 0.2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.2 s after click “Run tool”">

18. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.4 s after click “Run tool”">

19. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.7 s after click “Run tool”">

20. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.9 s after click “Run tool”">

21. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after click “Run tool”">

22. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.3 s after click “Run tool”">

23. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Run tool”">

24. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.6 s after click “Run tool”">

25. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.9 s after click “Run tool”">

26. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Run tool”">

27. 👁 watched, 2.2 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2.2 s after click “Run tool”">

28. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="pointing at the notification makes it go away: the final screen">
