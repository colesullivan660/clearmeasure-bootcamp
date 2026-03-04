## Context

The ChurchBulletin work order system follows a state machine pattern where each status transition is modeled as a `StateCommandBase` record. Commands validate their own preconditions (begin status + user authorization) via `IsValid()`, and the `StateCommandHandler` in DataAccess persists the result. The UI renders available commands dynamically via `StateCommandList.GetValidStateCommands()`.

Currently the state machine has a terminal `Complete` state with no outbound transitions. The `CanReassign()` method on `WorkOrder` only returns `true` for `Draft` status, controlling whether the assignee dropdown is enabled in the UI.

## Goals / Non-Goals

**Goals:**
- Allow the creator of a completed work order to reassign it to a new employee
- Follow the established state command pattern exactly (new `StateCommandBase` subclass)
- Reuse existing infrastructure: `StateCommandHandler`, `StateCommandList`, UI rendering
- Maintain backward compatibility -- no changes to existing transitions

**Non-Goals:**
- Reassignment from other terminal states (Cancelled)
- Allowing non-creators to reassign
- Adding role-based validation (e.g., checking `CanFulfillWorkOrder` on the new assignee) -- this is not enforced by any existing command and is out of scope
- Modifying the `StateCommandHandler` or `DataContext`

## Decisions

### Decision 1: Model as a new `CompleteToAssignedCommand` state command

**Rationale:** Every status transition in the system is a `StateCommandBase` subclass. Adding a `CompleteToAssignedCommand` follows this established pattern exactly. The existing `StateCommandHandler` will handle persistence without modification. The UI will automatically render a "Reassign" button because `GetValidStateCommands()` will include it.

**Alternatives considered:**
- Special-purpose "reassign" endpoint outside the state machine: Would bypass existing validation and persistence patterns. Rejected.
- Reusing `DraftToAssignedCommand` with relaxed begin status: Would violate the single-responsibility of that command and its specific logic (e.g., bot detection). Rejected.

### Decision 2: Update `CanReassign()` to include Complete status

**Rationale:** The `CanReassign()` method gates the assignee dropdown in the UI. For the creator to select a new assignee before clicking "Reassign", the dropdown must be enabled. Adding `Status == WorkOrderStatus.Complete` to the condition is the minimal change needed.

### Decision 3: Clear `CompletedDate` and set `AssignedDate` on execution

**Rationale:** When a completed work order is reassigned, it re-enters the Assigned state. The `CompletedDate` is no longer accurate and should be cleared. The `AssignedDate` should reflect when the reassignment occurred, matching the behavior of `DraftToAssignedCommand`.

### Decision 4: Use "Reassign" as the transition verb

**Rationale:** The verb "Reassign" clearly communicates the action to the user. It is distinct from "Assign" (used by `DraftToAssignedCommand`) to avoid naming collisions in `StateCommandList.GetMatchingCommand()`.

## Risks / Trade-offs

- **Complete is no longer terminal:** This changes the state machine semantics. A "completed" work order can now be reopened. This is intentional but should be documented in the architecture diagram.
- **No audit trail for reassignment:** The system does not currently log state transitions beyond date fields. The original `CompletedDate` is lost when cleared. This is consistent with how `AssignedToCancelledCommand` clears `AssignedDate`.

## Open Questions

- Should there be a limit on how many times a completed work order can be reassigned? (Current answer: no, consistent with other transitions)
