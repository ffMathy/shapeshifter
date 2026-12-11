# Languages · the Linux look's list headings stay in English

✅ **Holds.** With SHAPESHIFTER_LANGUAGE=de and "ein kurzer Text" copied, holding Ctrl+V opened the picker. Its row says "Gerade eben" and the rest of the picker is German ("15 Zeichen", "Einfügen", "Strg", "Abbrechen"). The list headings still read "History" and "Actions", and the hint reads "→ to choose", in English.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Linux look's list headings stay in English
Given Shapeshifter was started with SHAPESHIFTER_LANGUAGE set to "de", and "ein kurzer Text" was copied
When the user holds Ctrl+V until the picker appears
Then the row says "Gerade eben", yet the headings say "History", "Actions" and "→ to choose"
```

**Test data**

- chose “Start Shapeshifter again with a look, t…” in “Tool to run”
- typed “de” into “Display language, such as de (empty: th…”
- chose “Copy text” in “Tool to run”
- typed “ein kurzer Text” into “Text”
- typed “ctrl+v” into “Keys to hold, such as ctrl+v”
- copied the text "ein kurzer Text" from the E2E target window after restarting Shapeshifter in German (de)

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

6. after: choose “Copy text” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Copy text” in “Tool to run”">

7. after: type “ein kurzer Text” into “Text”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ein kurzer Text” into “Text”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “ctrl+v” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+v” into “Keys to hold, such as ctrl+v”">

10. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after click “Hold down”">

11. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Hold down”">

12. 👁 watched, 3 s after click “Hold down”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after click “Hold down”">

**The screen it ended on**, after: click “Hold down”

<img src="final.png" width="512" alt="the Linux look's list headings stay in English: the final screen">
