# PreviewCard · a search that finds nothing

✅ **Holds.** With the search "zzqq" the list shows "No matches" / "Nothing you copied contains “zzqq”." The preview card is still beside it, with no item. Its lower half darkens to a dark band with an empty text (page) icon at its bottom left, and the strip along its bottom has no caption or icon.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search that finds nothing
Given the user searches for "zzqq" and nothing matches
Then the card stays, empty: a dark band over its lower half with an empty text icon, and an empty strip
```

**Test data**

- typed “hello world” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “space” into “Keys to hold, such as ctrl+v”
- typed “s” into “Keys to hold, such as ctrl+v”
- typed “zzqq” into “Text field of Shapeshifter”
- typed “z” into “Keys to hold, such as ctrl+v”
- copied "hello world" so the history had an item, then searched for "zzqq"

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “hello world” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “hello world” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: click “Text field of Avalonia Application”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Text field of Avalonia Application”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. after: click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Hold down”">

7. after: type “space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “space” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. after: click “Let go”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Let go”">

10. after: type “s” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “s” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. after: type “zzqq” into “Text field of Shapeshifter”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “zzqq” into “Text field of Shapeshifter”">

13. after: wait 1 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1 s">

14. after: type “z” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “z” into “Keys to hold, such as ctrl+v”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. after: click “Text field of Shapeshifter”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Text field of Shapeshifter”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: click “Let go”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Let go”">

19. after: press z on “Text field of Shapeshifter”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press z on “Text field of Shapeshifter”">

20. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

21. after: click “Let go”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Let go”">

22. after: click “Text field of Shapeshifter”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Text field of Shapeshifter”">

23. after: press z on “Text field of Shapeshifter”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press z on “Text field of Shapeshifter”">

24. after: press z on “Text field of Shapeshifter”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press z on “Text field of Shapeshifter”">

25. after: press q on “Text field of Shapeshifter”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press q on “Text field of Shapeshifter”">

**The screen it ended on**, after: press q on “Text field of Shapeshifter”

<img src="final.png" width="512" alt="a search that finds nothing: the final screen">
