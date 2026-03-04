## Context

The ChurchBulletin system manages work orders through a state machine implemented via `IStateCommand` records. Each command encapsulates a single state transition with authorization rules (who can execute it) and side effects (clearing dates, setting fields). The `StateCommandList` class enumerates all possible commands and filters them by validity for the current work order status and user.

Current InProgress transitions:
- `InProgressToAssignedCommand` ("Shelve") — assignee returns the work order to Assigned status, keeping themselves as assignee
- `InProgressToCompleteCommand` ("Complete") — assignee marks the work order as done

There is no transition that allows the assignee to fully remove themselves from the work order.

## Goals / Non-Goals

**Goals:**
- Allow the assignee to unassign themselves from an in-progress work order
- Return the work order to Draft status so the creator can reassign it
- Clear the Assignee and AssignedDate fields during the transition
- Follow existing state command patterns (record type, `StateCommandBase`, authorization via `UserCanExecute`)

**Non-Goals:**
- Allowing the creator (or anyone other than the assignee) to unassign
- Adding notification when an unassign occurs (can be added later)
- Changing the existing Shelve or Cancel transitions
- UI layout changes — the existing dynamic command rendering handles this

## Decisions

### Decision 1: Transition to Draft (not Assigned)

**Rationale:** Unassigning should fully reset the work order to a state where the creator has full control to edit and reassign. Returning to Assigned would be redundant with the existing Shelve command and would leave a stale assignee. Returning to Draft clears the assignment entirely and gives the creator flexibility to update the work order before reassigning.

**Alternatives considered:**
- Transition to Assigned with null Assignee: The Assigned status semantically implies someone is assigned, making a null assignee inconsistent
- New "Unassigned" status: Adds unnecessary complexity to the state machine; Draft already represents an unassigned, editable work order

### Decision 2: Only the assignee can execute the Unassign command

**Rationale:** This is consistent with the existing pattern where InProgress transitions (Shelve, Complete) are restricted to the assignee. The creator already has the Cancel command from Assigned status. Allowing only the assignee ensures they have agency over their own workload.

### Decision 3: Clear both Assignee and AssignedDate

**Rationale:** Returning to Draft should fully reset the assignment state. The `AssignedToCancelledCommand` already follows this pattern (clearing Assignee and AssignedDate). This keeps the work order clean for the next assignment cycle.

## Risks / Trade-offs

- **[State machine complexity]** Adding a new transition increases the number of valid paths. → Mitigation: The transition is straightforward (single source status, single target status) and follows existing patterns exactly.
- **[Data loss]** In-progress work (description edits, etc.) is preserved since only assignment fields are cleared. The work order content remains intact.
- **[No notification]** The creator is not notified when their work order is unassigned. → Mitigation: This matches existing behavior (no notifications for Shelve or Complete either). Can be addressed in a follow-up feature.

## Open Questions

None.
