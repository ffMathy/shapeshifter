# HistoryRow · a text from an unknown window describes itself

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text from an unknown window describes itself
Given "dotnet run --project src/App" was copied where no window could be named
Then its second line shows a globe and "28 characters"
And a text of four lines that ends with a line break says "5 lines"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="a text from an unknown window describes itself: the final screen">
