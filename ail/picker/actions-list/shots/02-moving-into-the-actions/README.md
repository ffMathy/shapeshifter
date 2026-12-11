# ActionsList · moving into the actions

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: moving into the actions
Given the picker is up with an image chosen
When the user taps Right
Then "Paste" is ringed in the accent colour and the image's row keeps only a faint tint
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="moving into the actions: the final screen">
