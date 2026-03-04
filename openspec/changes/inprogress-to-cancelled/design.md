## Context

The ChurchBulletin system uses a state machine pattern for work order lifecycle management. Each state transition is represented by a `StateCommandBase` record that defines the begin status, end status, authorization check (`UserCanExecute`), and any side effects in `Execute()`. Commands are registered in `StateCommandList` and validated via `IsValid()` before execution.

The existing `AssignedToCancelledCommand` establishes the pattern for cancellation: it transitions from Assigned to Cancelled, clears `AssignedDate` and `Assignee`, and only allows the Creator to execute. The new `InProgressToCancelledCommand` follows the same pattern but starts from InProgress and authorizes the Assignee instead of the Creator.

## Goals / Non-Goals

**Goals:**
- Allow the assignee to cancel a work order directly from InProgress status
- Follow the established state command pattern exactly (extend `StateCommandBase`, implement `GetBeginStatus`, `GetEndStatus`, `UserCanExecute`, `Execute`)
- Clear assignee and assigned date on cancellation (consistent with existing cancel behavior)
- Register the new command in `StateCommandList` so the UI automatically shows the cancel action
- Full unit and integration test coverage

**Non-Goals:**
- Changing the existing `AssignedToCancelledCommand` behavior
- Adding a cancellation reason or audit trail (could be a future enhancement)
- Allowing the Creator to cancel from InProgress (only the Assignee can)
- UI layout changes (the existing dynamic button rendering handles this automatically)

## Decisions

### Decision 1: Only the Assignee can cancel from InProgress

**Rationale:** The assignee is the person actively working on the work order and is best positioned to determine if it should be cancelled. The Creator already has a path to cancel (via Assigned status). Limiting InProgress cancellation to the Assignee maintains clear ownership boundaries.

### Decision 2: Use the same verb "Cancel" as the existing AssignedToCancelledCommand

**Rationale:** From the user's perspective, both commands perform the same action — cancelling a work order. The `StateCommandList` resolves the correct command based on the work order's current status, so both commands can share the "Cancel" verb without ambiguity. The UI will show "Cancel" to the Creator when status is Assigned, and "Cancel" to the Assignee when status is InProgress.

### Decision 3: Clear Assignee and AssignedDate on cancellation

**Rationale:** This is consistent with the existing `AssignedToCancelledCommand.Execute()` behavior. A cancelled work order should not retain an assignee reference.

## Risks / Trade-offs

- **Verb collision**: Both `AssignedToCancelledCommand` and `InProgressToCancelledCommand` use the verb "Cancel". This is safe because `StateCommandList.GetValidStateCommands()` filters by `IsValid()` which checks current status, so only one cancel command is ever valid at a time. However, `GetMatchingCommand()` uses `Single()` which would throw if both matched — this cannot happen because they have different `GetBeginStatus()` values.

## Open Questions

- Should a cancellation reason be required or optional? (Deferred to a future enhancement)
- Should the Creator also be allowed to cancel from InProgress? (Not in scope — Creator can ask the Assignee to cancel, or the Assignee can Shelve first)
