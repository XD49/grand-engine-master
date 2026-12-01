# Approval Board: how departments send cards

The director answers decisions on the Approval Board (phone page). The Lead loads cards onto it. To make a card easy to judge, write it as a JSON file here: `reports/board/<department>.json` (for example `art.json`). One file per department, holding all of that department's open cards. The Lead reads it and loads it.

Keep the text plain and short: the director reads it on a phone.

```json
{
  "dept": "art",
  "cards": [
    {
      "id": "art-culture",
      "title": "Culture look",
      "question": "Which look for the Ancient culture?",
      "summary": "One or two sentences: why this decision matters now.",
      "details": [
        "Optional paragraphs shown under 'Read more'.",
        "What changes in the game for each pick, cost, risk."
      ],
      "table": {
        "columns": ["", "Option A", "Option B"],
        "rows": [["The god", "The Fourfold", "Old Throw"]]
      },
      "recommended": "ac",
      "options": [
        {
          "id": "ac",
          "label": "A bore temples + C firing-order script",
          "detail": "One line on what this means.",
          "examples": ["Concrete example 1", "Concrete example 2"]
        }
      ],
      "report": "reports/Art - Style Guide v0.md"
    }
  ],
  "needs": "Free text: what you need from the board (see the Lead's questions)."
}
```

- `id`: keep the id the board already uses for that card (the Lead lists them). New cards get a new id: `<dept>-<short-name>`.
- `table` is optional: use it for side-by-side comparisons.
- `examples` are optional but wanted: real sample names, numbers or descriptions, never placeholders.
- Option ids are short lowercase words. "Something else" is added by the board, don't add it.

## Revisions
The director can tap **Revise** on a card with a note saying what should change. The Lead sends you that note. Update the card in your JSON file (same id) and tell the Lead; the Lead reloads it and the card goes back to Waiting.
