# HistoryLimit · a pinned item stays on top and keeps its place

✅ **Holds.** Holding Ctrl+V, the picker first started on "newest", and a quick release pasted "newest" into the target. Up from there highlighted "pinned", the row above it. After "pinned" was copied again, the picker still lists "pinned" on top with its pin icon, followed by "newest", "newer" (then "filler").

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a pinned item stays on top and keeps its place
Given "filler" and then "pinned" were copied, and "pinned" was pinned
And "newer" and then "newest" were copied after it
When the user holds Ctrl+V
Then the picker starts on "newest", and a quick release pastes it
And Up from there chooses "pinned", above it
When "pinned" is copied again
Then it stays on top and the history below it starts "newest", "newer"
```

**Test data**

- typed “filler” into “Text”
- typed “pinned” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “newer” into “Text”
- typed “newest” into “Text”
- typed “up” into “Keys to hold, such as ctrl+v”
- copied "filler", then "pinned", pinned "pinned" through the picker's Pin to clipboard action, then copied "newer" and "newest"
- copied "pinned" again at the end

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “filler” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “filler” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “pinned” into “Text”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “pinned” into “Text”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. after: click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Hold down”">

8. after: click “Pin to clipboard”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Pin to clipboard”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: type “newer” into “Text”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “newer” into “Text”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “newest” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “newest” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Hold down”">

15. after: click “Let go”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Let go”">

16. after: click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Hold down”">

17. after: type “up” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “up” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

20. after: click “Let go”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Let go”">

21. after: type “pinned” into “Text”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “pinned” into “Text”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a pinned item stays on top and keeps its place: the final screen">
