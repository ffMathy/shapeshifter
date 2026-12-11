# The actions copied files and large images offer

Files copied in a file manager, and images too large to paste as they are,
offer actions for what they are, in the fixed order.

```ail
node FileActions : flow   level: 2-experience   @existing
  why   Files and big images are pasted into places that want their path, their
        contents or a smaller copy rather than the thing itself (#62).   <- OfferedActions
  what
    Scenario: a large image also offers Paste smaller image
      Given an image of 2400 × 1300 pixels was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Paste smaller image", "Pin to clipboard"
    Scenario: a text file offers Paste, Paste path, Paste file contents, Paste as compressed file and Pin
      Given one text file was copied in a file manager
      When the user opens its actions
      Then they are "Paste", "Paste path", "Paste file contents", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
    Scenario: an image file offers Paste as image
      Given one PNG file was copied in a file manager
      When the user opens its actions
      Then they are "Paste", "Paste path", "Paste as image", "Paste as compressed file", "Upload and paste link", "Show in file manager", "Pin to clipboard"
    Scenario: a .zip file offers Paste extracted
      Given one .zip file was copied in a file manager
      When the user opens its actions
      Then they are "Paste", "Paste path", "Paste as compressed file", "Paste extracted", "Upload and paste link", "Show in file manager", "Pin to clipboard"
    Scenario: several files offer the same as one file, with Paste paths
      Given two files were copied together
      When the user opens their actions
      Then they are "Paste", "Paste paths", "Paste as compressed file", "Show in file manager", "Pin to clipboard"
  uses      ActionCatalog
  sources
    driven on Linux (Xvfb, openbox) 2026-11-20: one file and two files put on the clipboard with xclip; actions read from screenshots
    src/Shapeshifter.Core/Actions/ActionCatalog.cs, CreateDefault and GetAvailable
```
