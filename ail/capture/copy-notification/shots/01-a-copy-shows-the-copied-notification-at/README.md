# CopyNotification · a copy shows the Copied notification at the bottom centre for a moment

✅ **Holds.** After copying "notification check 7731", a one-line notification reading "Copied · 1 item in your history" appeared within 0.9 s. It sat horizontally centred (about x 418–606 of 1024), just above the bottom panel at y≈614. It was still showing at 1.8 s and gone at 2.1 s, about 1.5 s on screen. The count of 1 matches the one item copied; no item was pinned, so the pinned part of the count was not exercised.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a copy shows the Copied notification at the bottom centre for a moment
When something new is copied in another app
Then within a moment a one-line notification appears, centred, just above the bottom of the screen and any panel there
And it reads "Copied · N items in your history", N counting every item, pinned ones too
And about a second and a half later it is gone
```

**Test data**

- typed “notification check 7731” into “Text”
- one copied text item: "notification check 7731"

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notification check 7731” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notification check 7731” into “Text”">

3. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.4 s after click “Run tool”">

4. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.7 s after click “Run tool”">

5. 👁 watched, 0.9 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.9 s after click “Run tool”">

6. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.2 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 1.8 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.8 s after click “Run tool”">

9. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Run tool”">

10. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.4 s after click “Run tool”">

11. 👁 watched, 2.7 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.7 s after click “Run tool”">

12. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a copy shows the Copied notification at the bottom centre for a moment: the final screen">
