# PreviewCard · a search that finds nothing

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search that finds nothing
Given the user searches for "zzqq" and nothing matches
Then the card stays, empty: a dark band over its lower half with an empty text icon, and an empty strip
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="a search that finds nothing: the final screen">
