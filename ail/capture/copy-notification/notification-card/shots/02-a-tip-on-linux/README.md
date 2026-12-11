# NotificationCard · a tip on Linux

✅ **Holds.** After copying "Tip test sentence" again, a tip appeared at the bottom centre (about x 345 to 678, so its centre is near 512 of 1024). It is a dark pill with a bold white title, "Already in your history". Under it is the sentence "No need to copy it again: hold Ctrl+V to pick it from your history." wrapped onto two lines. The pill is about 333 px wide, within 420.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on Linux
When a tip is shown
Then the same pill grows to a bold title over a wrapped sentence, at most 420 points wide
```

**Test data**

- typed “Tip test sentence” into “Text”
- typed “Another copied line” into “Text”
- the clipboard history holds "Tip test sentence" (copied twice) and "Another copied line"; "Tip test sentence" was then copied again, which showed the tip

**Steps** (39)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “Tip test sentence” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Tip test sentence” into “Text”">

4. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.6 s after click “Run tool”">

5. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Run tool”">

6. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after click “Run tool”">

7. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Run tool”">

8. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Run tool”">

9. 👁 watched, click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, click “Run tool”">

10. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.4 s after click “Run tool”">

11. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.9 s after click “Run tool”">

12. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.3 s after click “Run tool”">

13. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.8 s after click “Run tool”">

14. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Run tool”">

15. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Run tool”">

16. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.9 s after click “Run tool”">

17. 👁 watched, 3.2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.2 s after click “Run tool”">

18. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3.7 s after click “Run tool”">

19. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4.1 s after click “Run tool”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: type “Another copied line” into “Text”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “Another copied line” into “Text”">

22. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.6 s after click “Run tool”">

23. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after click “Run tool”">

24. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.6 s after click “Run tool”">

25. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.1 s after click “Run tool”">

26. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.6 s after click “Run tool”">

27. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3.1 s after click “Run tool”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

29. after: type “Tip test sentence” into “Text”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “Tip test sentence” into “Text”">

30. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Run tool”">

31. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.9 s after click “Run tool”">

32. 👁 watched, 1.3 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.3 s after click “Run tool”">

33. 👁 watched, 1.7 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.7 s after click “Run tool”">

34. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after click “Run tool”">

35. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.5 s after click “Run tool”">

36. 👁 watched, 2.9 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2.9 s after click “Run tool”">

37. 👁 watched, 3.3 s after click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 3.3 s after click “Run tool”">

38. 👁 watched, 3.7 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 3.7 s after click “Run tool”">

39. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a tip on Linux: the final screen">
