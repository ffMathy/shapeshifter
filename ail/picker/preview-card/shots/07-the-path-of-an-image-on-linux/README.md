# PreviewCard · the path of an image, on Linux

✅ **Holds.** The path row "/tmp/pictures/sunset.png" is the chosen row. The card shows the orange picture filling it edge to edge, darkened towards the bottom. Over that dark bottom are a text icon and the path "/tmp/pictures/sunset.png" in white. The strip below shows a folder icon and "/tmp/pictures".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the path of an image, on Linux
Given the text "/tmp/pictures/sunset.png" was copied and that file exists
When the user moves the choice to it
Then the card shows that image, with a text icon and the path over its darkened bottom, and the strip shows a folder icon and "/tmp/pictures"
```

**Test data**

- chose “Save a picture file” in “Tool to run”
- typed “/tmp/pictures/sunset.png” into “File name, such as red.png, or a full p…”
- typed “orange” into “Colour, such as red”
- chose “Copy text” in “Tool to run”
- typed “/tmp/pictures/sunset.png” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Set the screen size” in “Tool to run”
- typed “1280” into “Width in pixels, such as 1000”
- typed “1024” into “Height in pixels, such as 1000”
- an orange picture file saved at /tmp/pictures/sunset.png
- the text "/tmp/pictures/sunset.png" copied, the only item in the history

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture file” in “Tool to run”">

3. after: type “/tmp/pictures/sunset.png” into “File name, such as red.png, or a full p…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “/tmp/pictures/sunset.png” into “File name, such as red.png, or a full p…”">

4. after: type “orange” into “Colour, such as red”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “orange” into “Colour, such as red”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “/tmp/pictures/sunset.png” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after click “Hold down”">

11. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Hold down”">

12. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after click “Hold down”">

13. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after click “Hold down”">

14. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.5 s after click “Hold down”">

15. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after click “Hold down”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: click “Let go”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Let go”">

18. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Set the screen size” in “Tool to run”">

19. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “1280” into “Width in pixels, such as 1000”">

20. after: type “1024” into “Height in pixels, such as 1000”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “1024” into “Height in pixels, such as 1000”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: wait 3 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 3 s">

23. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

24. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.8 s after click “Hold down”">

25. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after click “Hold down”">

26. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.5 s after click “Hold down”">

27. 👁 watched, 3.3 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3.3 s after click “Hold down”">

28. 👁 watched, click “Let go”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, click “Let go”">

29. after: click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Hold down”">

30. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “/tmp/pictures/sunset.png” into “Text”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.8 s after click “Hold down”">

33. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after click “Hold down”">

34. 👁 watched, 2.4 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.4 s after click “Hold down”">

35. 👁 watched, 3.2 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 3.2 s after click “Hold down”">

36. 👁 watched, 4 s after click “Hold down”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 4 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an image, on Linux: the final screen">
