Added file in the context.

Prompt:

```
Explain this code.
```

## Answer

`LegacyReportGenerator` generates a plain-text task summary report for a given project. Here's what it does:

1. **Data fetch** — queries all `TaskItems` for the given `projectId`, ordered by priority then creation date.

2. **Early exit** — returns `"(no tasks)"` if nothing is found.

3. **Grouping** — groups tasks by `Status` (e.g. Todo, InProgress, Done), ordered by the enum's integer value.

4. **Report building** — constructs a formatted string with:
   - A header line using the first 8 chars of the project ID.
   - A section per status group labeled `[STATUS]`.
   - One line per task showing:
     - A sequential index (`idx`)
     - First letter of priority (`[H]`, `[M]`, `[L]`)
     - Title (padded to 40 chars)
     - Days until/since due date, or `"no deadline"`
     - Age in days since creation

**Notable issues:**

- Synchronous EF Core query (`.ToList()`) — no async.
- Direct `DbContext` dependency instead of going through a repository.
- `DateTimeOffset.UtcNow` is called multiple times per task inside the loop rather than once before.
