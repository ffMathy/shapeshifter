# PreviewCard · text of several lines

✅ **Holds.** The picker's preview card shows "line one of three", "line two of three" and "line three of three" on three separate lines, and the strip below reads "3 lines · 55 characters".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: text of several lines
Given "line one of three", "line two of three" and "line three of three" were copied as one text on three lines
Then the card shows the three lines as three lines, and the strip says "3 lines · 55 characters"
```

**Test data**

- typed “line one of three
line two of three
lin…” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- a copied text of three lines: "line one of three", "line two of three", "line three of three"

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “line one of three
line two of three
lin…” into “Text”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “line one of three
line two of three
lin…” into “Text”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="text of several lines: the final screen">
