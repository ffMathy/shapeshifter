# HistoryRow · files

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: files
Given "notes.txt" alone was copied from the folder "files"
Then its tile is the file's system icon, its row says "notes.txt" and, below, a folder icon and "files"
Given "notes.txt" and "report.pdf" were copied together
Then its tile shows the two files' icons side by side and its row says "2 items · notes.txt, report.pdf"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="414" alt="files: the final screen">
