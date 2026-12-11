# The actions a copied text offers

Text that is more than plain words (formatted, a colour, a time, a sum, an
address, a path, links) offers actions for what it holds, in the fixed order.

```ail
node TextActions : flow   level: 2-experience   @existing
  why   A text that holds something recognisable should offer to paste it in the
        shape it is needed in, without a trip through another app (#62).   <- OfferedActions
  what
    Scenario: formatted text also offers Paste as plain text and Paste as Markdown
      Given a text with formatting (bold, from a web page) was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Paste as plain text", "Paste as Markdown", "Upload and paste link", "Search the web", "Pin to clipboard"
    Scenario: text with spaces or blank lines around it also offers Paste trimmed
      Given the text "  padded \n" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Paste trimmed", "Upload and paste link", "Search the web", "Pin to clipboard"
    Scenario: Base64 of a readable text also offers Paste decoded Base64
      Given the Base64 of a readable text, such as "aGVsbG8gd29ybGQ=", was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Paste decoded Base64", "Search the web", "Pin to clipboard"
    Scenario: a text with %-codes also offers Paste URL-decoded
      Given the text "a%20b" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Paste URL-decoded", "Search the web", "Pin to clipboard"
    Scenario: JSON on one line also offers Paste formatted JSON, and JSON over several lines Paste minified JSON
      Given the text "{\"a\":1}" was copied, and then the same JSON spread over three lines
      When the user opens the actions of each
      Then the first's are "Paste", "Paste as file", "Upload and paste link", "Paste formatted JSON", "Search the web", "Pin to clipboard"
      And the second's are "Paste", "Paste as file", "Upload and paste link", "Paste minified JSON", "Pin to clipboard"
    Scenario: a colour also offers it in the other notations
      Given the text "#3584e4" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Paste as RGB colour", "Paste as HSL colour", "Search the web", "Pin to clipboard"
    Scenario: a Unix time also offers Paste as date and time, and a date and time Paste as Unix time
      Given the text "1795703400" was copied, and then "2026-11-26T14:30:00Z"
      When the user opens the actions of each
      Then the first's are "Paste", "Paste as file", "Upload and paste link", "Paste as date and time", "Search the web", "Pin to clipboard"
      And the second's are "Paste", "Paste as file", "Upload and paste link", "Paste as Unix time", "Search the web", "Pin to clipboard"
    Scenario: a calculation also offers Paste result
      Given the text "12*7+3" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Paste result", "Search the web", "Pin to clipboard"
    Scenario: an e-mail address also offers Write email
      Given the text "anna@example.com" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Write email", "Search the web", "Pin to clipboard"
    Scenario: the path of an existing file also offers Copy file at this path and Show in file manager
      Given the path of an existing file, such as "/home/anna/report.txt", was copied as text
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Copy file at this path", "Search the web", "Show in file manager", "Pin to clipboard"
    Scenario: text with links also offers the link actions
      Given the text "see https://example.com/a.png and https://example.org" was copied
      When the user opens its actions
      Then they are "Paste", "Paste as file", "Upload and paste link", "Copy image from link", "Open links", "Search the web", "Pin to clipboard"
  uses      ActionCatalog
  sources
    driven on Linux (Xvfb, openbox) 2026-11-20: HTML text and text with two links put on the clipboard with xclip; actions read from screenshots
    src/Shapeshifter.Core/Actions/ActionCatalog.cs, CreateDefault and GetAvailable
```
