# PreviewCard · the path of an image, on Linux

✅ **Holds.** With the path row chosen, the card shows the sunset.png picture (red, darkening to black at the bottom) with a text icon and "/tmp/pictures/sunset.png" written over the dark bottom. The strip below shows a folder icon and "/tmp/pictures". The choice was not moved: the path is the only row and was already chosen when the picker opened.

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
- chose “Copy text” in “Tool to run”
- typed “/tmp/pictures/sunset.png” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Set the screen size” in “Tool to run”
- typed “1920” into “Width in pixels, such as 1000”
- typed “1080” into “Height in pixels, such as 1000”
- a picture file saved at /tmp/pictures/sunset.png
- the text "/tmp/pictures/sunset.png" copied from the Shapeshifter E2E Target window
- the screen size set to 1920 × 1080 for the picker

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture file” in “Tool to run”">

3. after: type “/tmp/pictures/sunset.png” into “File name, such as red.png, or a full p…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “/tmp/pictures/sunset.png” into “File name, such as red.png, or a full p…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Copy text” in “Tool to run”">

6. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “/tmp/pictures/sunset.png” into “Text”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

9. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.6 s after click “Hold down”">

10. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Hold down”">

11. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.6 s after click “Hold down”">

12. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Hold down”">

13. after: click “Hold down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Hold down”">

14. after: click “Let go”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Let go”">

15. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Set the screen size” in “Tool to run”">

16. after: type “1920” into “Width in pixels, such as 1000”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “1920” into “Width in pixels, such as 1000”">

17. after: type “1080” into “Height in pixels, such as 1000”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “1080” into “Height in pixels, such as 1000”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: wait 3 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 3 s">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.6 s after click “Hold down”">

22. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Hold down”">

23. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Hold down”">

24. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “Hold down”">

25. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.6 s after click “Hold down”">

26. 👁 watched, click “Let go”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, click “Let go”">

27. after: click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Hold down”">

28. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “/tmp/pictures/sunset.png” into “Text”">

29. after: click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: after: click “Run tool”">

30. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.5 s after click “Hold down”">

31. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after click “Hold down”">

32. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Hold down”">

33. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Hold down”">

34. 👁 watched, 2.5 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.5 s after click “Hold down”">

35. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an image, on Linux: the final screen">
