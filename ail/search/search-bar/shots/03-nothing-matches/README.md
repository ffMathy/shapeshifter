# SearchBar · nothing matches

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matches
When the query matches nothing
Then the history pane shows "No matches" and "Nothing you copied contains “…”." in place of the list, without the "History" heading or the count
And the actions pane keeps its place, so the picker keeps its width
And the preview above "Actions" is an empty card, grey shading at its bottom, with a small text icon
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="nothing matches: the final screen">
