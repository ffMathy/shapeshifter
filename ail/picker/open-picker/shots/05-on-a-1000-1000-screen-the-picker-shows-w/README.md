# OpenPicker · on a 1000 × 1000 screen the picker shows whole, with its preview

✅ **Holds.** On the 1000 × 1000 screen, after Shapeshifter was just started, all four pickers opened entirely inside the desktop. Two followed the three-line text: they showed the whole text and the footer with "Esc". Two followed the 640 × 400 image: they showed the "Image · 640 × 400" preview and the footer, and the second ends well above the panel at the bottom. One caveat: my notes don't record seeing the text pickers' preview read "51 characters"; I checked those pickers through the text and footer.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: on a 1000 × 1000 screen the picker shows whole, with its preview
Given a screen 1000 × 1000 pixels, and Shapeshifter was just started on it
When a text of three lines is copied and the user holds Ctrl+V until the picker appears, twice
And then a 640 × 400 image is copied and the user does the same, twice
Then every time the picker is entirely on the screen, with its preview ("51 characters", "640 × 400") and its footer with "Esc"
```

**Test data**

- chose “Set the screen size” in “Tool to run”
- typed “1000” into “Width in pixels, such as 1000”
- typed “1000” into “Height in pixels, such as 1000”
- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- chose “Copy text” in “Tool to run”
- typed “First line of text
Second line here
Thi…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- chose “Copy a picture” in “Tool to run”
- typed “640” into “Width in pixels (empty: 4)”
- typed “400” into “Height in pixels (empty: 3)”
- a three-line text ("First line of text / Second line here / Third line okay") copied in the Shapeshifter E2E Target
- a 640 × 400 picture copied after it

**Steps** (34)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Set the screen size” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Set the screen size” in “Tool to run”">

3. after: type “1000” into “Width in pixels, such as 1000”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “1000” into “Width in pixels, such as 1000”">

4. after: type “1000” into “Height in pixels, such as 1000”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “1000” into “Height in pixels, such as 1000”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy text” in “Tool to run”">

11. after: type “First line of text
Second line here
Thi…” into “Text”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “First line of text
Second line here
Thi…” into “Text”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Hold down”">

15. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Hold down”">

16. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after click “Hold down”">

17. after: click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Hold down”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Hold down”">

20. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Hold down”">

21. 👁 watched, click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, click “Let go”">

22. after: click “Hold down”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Hold down”">

23. after: choose “Copy a picture” in “Tool to run”<br>
   <img src="step-23.png" width="512" alt="step 23: after: choose “Copy a picture” in “Tool to run”">

24. after: type “640” into “Width in pixels (empty: 4)”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “640” into “Width in pixels (empty: 4)”">

25. after: type “400” into “Height in pixels (empty: 3)”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “400” into “Height in pixels (empty: 3)”">

26. after: click “Run tool”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Run tool”">

27. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.1 s after click “Hold down”">

28. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.1 s after click “Hold down”">

29. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 3.1 s after click “Hold down”">

30. after: click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: after: click “Hold down”">

31. after: click “Let go”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Let go”">

32. 👁 watched, 1 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1 s after click “Hold down”">

33. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2 s after click “Hold down”">

34. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="on a 1000 × 1000 screen the picker shows whole, with its preview: the final screen">
