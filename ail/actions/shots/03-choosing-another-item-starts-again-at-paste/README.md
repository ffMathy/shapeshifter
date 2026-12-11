# Actions · choosing another item starts again at Paste

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing another item starts again at Paste
Given "owl" and then "fox" were copied
When the user holds Ctrl+V until the picker appears, taps Right and Down, then taps V
And lets go of Ctrl
Then "owl" is pasted as it was copied
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="choosing another item starts again at Paste: the final screen">
