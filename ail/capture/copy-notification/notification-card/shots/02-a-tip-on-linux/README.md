# NotificationCard · a tip on Linux

✅ **Holds.** After copying 'hello tip test' again, a dark pill appears at the bottom centre showing a tip. It has the bold title "Already in your history" over the sentence "No need to copy it again: hold Ctrl+V to pick it from your history.", which wraps onto two lines. The pill runs from about x=303 to x=720, about 417 wide, so it stays within 420. Its corners are square, which the spec allows for Linux with no compositor.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a tip on Linux
When a tip is shown
Then the same pill grows to a bold title over a wrapped sentence, at most 420 points wide
```

**Test data**

- typed “hello tip test” into “Text”
- typed “something else in between” into “Text”
- copied 'hello tip test', then 'something else in between', then 'hello tip test' again with the Copy text tool, to trigger the 'Already in your history' tip

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: type “hello tip test” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “hello tip test” into “Text”">

4. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.6 s after click “Run tool”">

5. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Run tool”">

6. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Run tool”">

9. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Run tool”">

12. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Run tool”">

13. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Run tool”">

14. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Run tool”">

15. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.6 s after click “Run tool”">

16. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3.1 s after click “Run tool”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “something else in between” into “Text”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “something else in between” into “Text”">

19. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.6 s after click “Run tool”">

20. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Run tool”">

21. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Run tool”">

22. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after click “Run tool”">

23. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after click “Run tool”">

24. 👁 watched, type “hello tip test” into “Text”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, type “hello tip test” into “Text”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

26. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Run tool”">

27. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after click “Run tool”">

28. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.5 s after click “Run tool”">

29. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.1 s after click “Run tool”">

30. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.5 s after click “Run tool”">

31. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3 s after click “Run tool”">

32. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3.5 s after click “Run tool”">

33. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a tip on Linux: the final screen">
