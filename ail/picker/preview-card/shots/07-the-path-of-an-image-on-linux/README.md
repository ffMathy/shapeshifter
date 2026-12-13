# PreviewCard · the path of an image, on Linux

✅ **Holds.** With the only row "/tmp/pictures/sunset.png" chosen, the card shows the red picture filling it, darkened towards the bottom, with a text icon and the path "/tmp/pictures/sunset.png" in white over it. The strip below shows a folder icon and "/tmp/pictures".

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
- typed “1280” into “Width in pixels, such as 1000”
- typed “1024” into “Height in pixels, such as 1000”
- a picture file saved at /tmp/pictures/sunset.png
- the text "/tmp/pictures/sunset.png" copied, the newest and only item in the history after the restart

**Steps** (20)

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

9. after: click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Hold down”">

10. after: click “Let go”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Let go”">

11. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Set the screen size” in “Tool to run”">

12. after: type “1280” into “Width in pixels, such as 1000”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “1280” into “Width in pixels, such as 1000”">

13. after: type “1024” into “Height in pixels, such as 1000”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “1024” into “Height in pixels, such as 1000”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 3 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 3 s">

16. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: type “/tmp/pictures/sunset.png” into “Text”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “/tmp/pictures/sunset.png” into “Text”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the path of an image, on Linux: the final screen">
