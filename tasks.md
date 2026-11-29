# Remaining tasks for the notebook sample

This backlog is based on the current `main` at `09a826c`. The sample already supports Turso, SQLite, and DuckDB, notebook and note CRUD, transactional notebook writes, joined reads, and note counts. The remaining work below is proposed polish for the small sample. The repository has no Spec Kit feature spec or plan, so the priorities are inferred.

## Phase 1 — Setup

- [x] T001 Record the current Release build result for `SingleDbDotnetSample.slnx` and use temporary working directories for the provider runs.

## Phase 2 — Foundation

- [x] T002 Check the demo call order in `src/SingleDbDotnetSample/Program.cs` against the public methods in `src/SingleDbDotnetSample/NotebookService.cs` and `src/SingleDbDotnetSample/NoteService.cs`. Identify which calls need to stay visible to demonstrate CRUD, transactions, joined reads, and counts.

## Phase 3 — US1: Follow one notebook through the demo (P1)

**Goal:** A reader can follow the same notebook from creation with notes through update, read, count, and deletion.

**Independent check:** Run the demo with SQLite. The output identifies the same notebook at each step, shows zero for a separate empty notebook, and confirms the first notebook was deleted.

- [x] T003 [US1] Organize the demo around one named notebook ID in `src/SingleDbDotnetSample/Program.cs`, with a second empty notebook to show the left-join behavior.
- [x] T004 [US1] Show a single `GetWithNotes` result and the `ListWithNoteCounts` output in `src/SingleDbDotnetSample/Program.cs`. Keep the service methods available and remove duplicated console output from the walkthrough.
- [x] T005 [US1] After `DeleteWithNotes`, use the existing read methods in `src/SingleDbDotnetSample/Program.cs` to show that the deleted notebook is gone and the empty notebook remains.

## Phase 4 — US2: Run and understand the same example on each engine (P2)

**Goal:** A new reader can pick a provider, run the demo, and understand the scope of the relationship guarantees.

**Independent check:** Follow the three commands in the README. Each command exits successfully and shows the same notebook lifecycle and count behavior.

- [x] T006 [US2] Update the walkthrough and expected output in `README.md` to match the final `src/SingleDbDotnetSample/Program.cs` flow.
- [x] T007 [P] [US2] Document the DuckDB service-level relationship checks and the fresh database behavior of this example in `README.md`. Use a separate short provider-notes paragraph.

## Phase 5 — Final verification

- [x] T008 Build `SingleDbDotnetSample.slnx` in Release and run `src/SingleDbDotnetSample/SingleDbDotnetSample.csproj` once each with `turso`, `sqlite`, and `duckdb`. Compare the output with `README.md` and record the results.

## Dependencies and parallel work

T001 and T002 establish the baseline. US1 comes next. Within US1, T003, T004, and T005 all edit `Program.cs` and should be done in order. T007 can run in parallel with US1 because it edits README.md and documents existing provider behavior. Apply T006 after US1 because it depends on the final demo output. T008 follows both stories.

## Suggested MVP

Finish US1, then build and run the SQLite walkthrough once. Add the provider documentation and the full three-provider check as the next increment.

## Verification results

- **T001:** Baseline Release build passed with zero warnings and zero errors.
- **T002:** Kept `CreateWithNotes`, `UpdateWithNotes`, `GetWithNotes`, `Create`, `ListWithNoteCounts`, and `DeleteWithNotes` in the demo. Used `Get` and `NoteService.List` to verify the state after deletion. The services retain their other CRUD and read methods.
- **T008:** Final Release build passed with zero warnings and zero errors. Turso, SQLite, and DuckDB each exited with code 0 and created a nonempty database file in a separate temporary working directory. Standard output matched the README line for line after replacing the generated file path with the documented placeholder.
