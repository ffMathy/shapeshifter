# PreviewCard · the path of an image, on Linux

✅ **Holds.** With the only row (/tmp/pictures/sunset.png) chosen, the card shows the saved orange picture filling the card and darkening towards the bottom, with a text icon and "/tmp/pictures/sunset.png" over the dark part. The strip shows a folder icon and "/tmp/pictures". The row keeps its page icon.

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
- an orange picture saved as /tmp/pictures/sunset.png, then its path copied as text
- the screen set to 1280 × 1024 so the picker fits with its card

**Steps** (26)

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

11. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after click “Hold down”">

12. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after click “Hold down”">

13. 👁 watched, click “Let go”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Let go”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Set the screen size” in “Tool to run”">

16. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “1280” into “Width in pixels, such as 1000”">

17. after: type “1024” into “Height in pixels, such as 1000”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “1024” into “Height in pixels, such as 1000”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: wait 3 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 3 s">

20. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “/tmp/pictures/sunset.png” into “Text”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

23. 👁 watched, 0.9 s after click “Hold down”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.9 s after click “Hold down”">

24. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.6 s after click “Hold down”">

25. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.3 s after click “Hold down”">

26. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an image, on Linux: the final screen">
