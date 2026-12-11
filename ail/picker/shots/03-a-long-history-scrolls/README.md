# Picker · a long history scrolls

✅ **Holds.** When the picker opened on the 800-pixel-high screen it showed seven whole rows (item 8 to item 2) with "8 items" beside "History". After moving the choice down to the eighth row, the list scrolled: "item 8" left the top, rows "item 7" to "item 1" show whole, and "item 1" is the marked row, with its preview saying "item 1".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a long history scrolls
Given eight items were copied, on a screen 800 pixels high
When the user holds Ctrl+V until the picker appears
Then seven whole rows show and the count says "8 items"
When the user moves the choice to the eighth
Then the list scrolls so the chosen row shows
```

**Test data**

- typed “item 1” into “Text”
- typed “item 2” into “Text”
- typed “item 3” into “Text”
- typed “item 4” into “Text”
- typed “item 5” into “Text”
- typed “item 6” into “Text”
- typed “item 7” into “Text”
- typed “item 8” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- eight texts copied in order: "item 1" through "item 8"

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “item 1” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “item 1” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “item 2” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “item 2” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “item 3” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “item 3” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “item 4” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “item 4” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “item 5” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “item 5” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “item 6” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “item 6” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “item 7” into “Text”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “item 7” into “Text”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: type “item 8” into “Text”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “item 8” into “Text”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: make the window 1024 × 800<br>
   <img src="step-18.png" width="512" alt="step 18: after: make the window 1024 × 800">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.6 s after click “Hold down”">

21. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after click “Hold down”">

22. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.6 s after click “Hold down”">

23. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Hold down”">

24. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.6 s after click “Hold down”">

25. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3 s after click “Hold down”">

26. after: click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Hold down”">

27. after: type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “down” into “Keys to hold, such as ctrl+v”">

28. after: click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Tap”">

29. after: click “Tap”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Tap”">

30. after: click “Tap”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Tap”">

31. after: click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Tap”">

32. after: click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Tap”">

33. after: click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a long history scrolls: the final screen">
