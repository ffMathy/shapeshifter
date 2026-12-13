# SearchBar · the results

✅ **Holds.** With the query "zebra" in the search box, the history pane lists only "zebra crossing notes" and it is highlighted as chosen. The count beside "History" reads "1 item". The preview beside it shows "zebra crossing notes" and "20 characters", and "Actions" lists that text's actions: Paste (ticked), Paste as file, Upload and paste link, Search the web, Pin to clipboard.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results
When the query matches one item
Then the history pane lists only it, chosen, and its count reads "1 item"
And the preview and the actions beside it are those of the chosen result
```

**Test data**

- typed “zebra crossing notes” into “Text”
- typed “apple pie recipe” into “Text”
- chose “Play a timed key sequence” in “Tool to run”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “z” into “Keys to hold, such as ctrl+v”
- typed “zebra” into “Text field of Shapeshifter”
- typed “z down, wait 50, z up, wait 50, e down,…” into “Steps, such as: ctrl down, v down, wait…”
- copied "zebra crossing notes" from the Shapeshifter E2E Target window
- copied "apple pie recipe" as a second item, which the query "zebra" does not match

**Steps** (39)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zebra crossing notes” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zebra crossing notes” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “apple pie recipe” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “apple pie recipe” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Play a timed key sequence” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Play a timed key sequence” in “Tool to run”">

7. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

8. after: click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Hold down”">

9. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “s” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “z” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “z” into “Keys to hold, such as ctrl+v”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: wait 0.8 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 0.8 s">

14. after: type “zebra” into “Text field of Shapeshifter”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “zebra” into “Text field of Shapeshifter”">

15. after: wait 1 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1 s">

16. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.6 s after click “Tap”">

17. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after click “Tap”">

18. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.6 s after click “Tap”">

19. after: click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tap”">

20. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Let go”">

21. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Let go”">

22. 👁 watched, 1.5 s after click “Let go”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.5 s after click “Let go”">

23. after: click “Let go”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Let go”">

24. after: press z on “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press z on “Text field of Shapeshifter”">

25. after: type “z down, wait 50, z up, wait 50, e down,…” into “Steps, such as: ctrl down, v down, wait…”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “z down, wait 50, z up, wait 50, e down,…” into “Steps, such as: ctrl down, v down, wait…”">

26. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.6 s after click “Run tool”">

27. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Run tool”">

28. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.6 s after click “Run tool”">

29. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2 s after click “Run tool”">

30. after: click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Run tool”">

31. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-31.png" width="512" alt="step 31: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

32. 👁 watched, 0.6 s after click “Let go”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.6 s after click “Let go”">

33. 👁 watched, 1.1 s after click “Let go”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Let go”">

34. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.6 s after click “Let go”">

35. after: click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: after: click “Let go”">

36. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.6 s after click “Run tool”">

37. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.1 s after click “Run tool”">

38. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.6 s after click “Run tool”">

39. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 2.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the results: the final screen">
