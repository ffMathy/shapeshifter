# Picker · a long history scrolls

✅ **Holds.** When the picker opened at 1280x800, seven whole rows showed (item eight to item two) and the count said "8 items". After moving the choice down seven times to the eighth row, the list scrolled: item eight is now out of view, item seven is on top, and the chosen row "item one" shows in full at the bottom with its preview "item one".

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

- chose “Set the screen size” in “Tool to run”
- typed “1280” into “Width in pixels, such as 1000”
- typed “800” into “Height in pixels, such as 1000”
- chose “Copy text” in “Tool to run”
- typed “item one” into “Text”
- typed “item two” into “Text”
- typed “item three” into “Text”
- typed “item four” into “Text”
- typed “item five” into “Text”
- typed “item six” into “Text”
- typed “item seven” into “Text”
- typed “item eight” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “down” into “Keys to hold, such as ctrl+v”
- eight texts copied in order: "item one" through "item eight"
- screen set to 1280x800

**Steps** (34)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Set the screen size” in “Tool to run”">

3. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1280” into “Width in pixels, such as 1000”">

4. after: type “800” into “Height in pixels, such as 1000”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “800” into “Height in pixels, such as 1000”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Copy text” in “Tool to run”">

8. after: type “item one” into “Text”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “item one” into “Text”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “item two” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “item two” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “item three” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “item three” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “item four” into “Text”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “item four” into “Text”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: type “item five” into “Text”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “item five” into “Text”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “item six” into “Text”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “item six” into “Text”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: type “item seven” into “Text”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “item seven” into “Text”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: type “item eight” into “Text”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “item eight” into “Text”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

25. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1 s after click “Hold down”">

26. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2 s after click “Hold down”">

27. 👁 watched, type “down” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, type “down” into “Keys to hold, such as ctrl+v”">

28. after: click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Hold down”">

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

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a long history scrolls: the final screen">
