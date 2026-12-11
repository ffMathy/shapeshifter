# Languages · the picker speaks the language SHAPESHIFTER_LANGUAGE names

✅ **Holds.** After holding Ctrl+V the picker appeared. It says "Noch nichts kopiert", the first key cap in the footer reads "Strg" ("Loslassen zum Einfügen"), and the Esc cap's hint reads "Abbrechen". "Nothing copied yet" appears nowhere on screen or in the accessibility tree.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the picker speaks the language SHAPESHIFTER_LANGUAGE names
Given Shapeshifter was started with SHAPESHIFTER_LANGUAGE set to "de", and nothing was copied
When the user holds Ctrl+V until the picker appears
Then the picker says "Noch nichts kopiert", the modifier's key cap says "Strg", and Escape's hint says "Abbrechen"
And "Nothing copied yet" is nowhere
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “de” into “Display language, such as de (empty: th…”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- Shapeshifter restarted through the desktop tool with display language "de"; nothing copied since

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Start Shapeshifter again with a look, t…” in “Tool to run”">

3. after: type “de” into “Display language, such as de (empty: th…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “de” into “Display language, such as de (empty: th…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

7. 👁 watched, 0.5 s after click “Hold down”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Hold down”">

8. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Hold down”">

9. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Hold down”">

10. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after click “Hold down”">

11. 👁 watched, 2.6 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.6 s after click “Hold down”">

12. 👁 watched, 3.1 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the picker speaks the language SHAPESHIFTER_LANGUAGE names: the final screen">
