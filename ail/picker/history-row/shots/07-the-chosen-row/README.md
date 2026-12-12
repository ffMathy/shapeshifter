# HistoryRow · the chosen row

✅ **Holds.** With the picker up and Down tapped once, the second row "first copied text" is tinted light accent blue and ringed in a rounded accent-blue ring while the history has the keyboard. Its tile is white with the page icon in accent blue, while the unchosen first row keeps a grey tile with a dark icon.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Given the picker is up with the second row chosen
Then that row is tinted with the accent colour and, while the history has the keyboard, ringed in it; its tile turns white and its icon takes the accent
```

**Test data**

- typed “first copied text” into “Text”
- typed “second copied text” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Click the text editor's text box” in “Tool to run”
- typed “Down” into “Keys to hold, such as ctrl+v”
- two texts copied in the window "Shapeshifter E2E Target": "first copied text", then "second copied text"

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “first copied text” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “first copied text” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “second copied text” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “second copied text” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 1.5 s">

11. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after wait 1.5 s">

12. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after wait 1.5 s">

13. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after wait 1.5 s">

14. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after wait 1.5 s">

15. 👁 watched, 2.5 s after wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after wait 1.5 s">

16. 👁 watched, 3 s after wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after wait 1.5 s">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: choose “Click the text editor's text box” in “Tool to run”<br>
   <img src="step-19.png" width="512" alt="step 19: after: choose “Click the text editor's text box” in “Tool to run”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Hold down”">

22. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Hold down”">

25. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after click “Hold down”">

26. 👁 watched, type “Down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, type “Down” into “Keys to hold, such as ctrl+v”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the chosen row: the final screen">
