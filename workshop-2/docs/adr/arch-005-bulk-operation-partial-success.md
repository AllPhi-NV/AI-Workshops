# ADR arch-005 — Bulk Operation Partial Success

**Status:** Accepted
**Date:** 2026-05-26
**Context:** The BulkUpdateTaskStatusCommand accepts up to 100 task IDs. In a real application,
it is possible that some IDs are stale (the task was deleted between the client loading the list
and submitting the update).

**Decision:** Missing task IDs are silently skipped. The response includes `UpdatedCount` and
`SkippedCount` so the caller can detect partial success.

**Consequences:**
- Callers must check `SkippedCount` if all-or-nothing semantics are required
- The behaviour is consistent with common bulk API patterns (e.g., bulk delete in REST APIs)
- Avoids a 404 error causing a complete rollback of a 99-task update because one ID is stale

**Alternatives considered:**
- Fail on any missing ID (rejected: poor UX for large batches with stale data)
- Return a list of failed IDs (future enhancement if clients need precise error reporting)
