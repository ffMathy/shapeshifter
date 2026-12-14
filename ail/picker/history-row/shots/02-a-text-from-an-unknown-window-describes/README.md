# HistoryRow · a text from an unknown window describes itself

✅ **Holds.** The picker's history shows the row "dotnet run --project src/App" with a globe and "28 characters" on its second line. The row "one two three four", copied as four lines ending with a line break and with no window active, shows a globe and "5 lines".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text from an unknown window describes itself
Given "dotnet run --project src/App" was copied where no window could be named
Then its second line shows a globe and "28 characters"
And a text of four lines that ends with a line break says "5 lines"
```

**Test data**

- chose “Copy text with no window active” in “Tool to run”
- typed “dotnet run --project src/App” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- typed “one
two
three
four
” into “Text”
- "dotnet run --project src/App" copied with no window active
- "one\ntwo\nthree\nfour\n" (four lines ending with a line break) copied with no window active

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Copy text with no window active” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Copy text with no window active” in “Tool to run”">

3. after: type “dotnet run --project src/App” into “Text”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “dotnet run --project src/App” into “Text”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

6. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Hold down”">

7. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Hold down”">

8. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Hold down”">

9. 👁 watched, 2 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Hold down”">

10. after: click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Hold down”">

11. after: click “Let go”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Let go”">

12. after: type “one
two
three
four
” into “Text”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “one
two
three
four
” into “Text”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. 👁 watched, 0.8 s after click “Hold down”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.8 s after click “Hold down”">

15. 👁 watched, 1.6 s after click “Hold down”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after click “Hold down”">

16. 👁 watched, 2.3 s after click “Hold down”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.3 s after click “Hold down”">

17. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="a text from an unknown window describes itself: the final screen">
