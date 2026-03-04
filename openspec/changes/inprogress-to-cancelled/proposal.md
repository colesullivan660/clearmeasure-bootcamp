## Why

The ChurchBulletin work order system currently allows cancellation only from the **Assigned** status, and only by the **Creator** (via `AssignedToCancelledCommand`). When a work order reaches **InProgress**, the assignee has no way to cancel it directly. They must first Shelve it back to Assigned and then coordinate with the Creator to cancel it. This is a cumbersome two-step process that adds unnecessary friction.

Allowing the assignee to cancel an in-progress work order directly streamlines the workflow and gives the person closest to the work the authority to make cancellation decisions.

## What Changes

- New state command `InProgressToCancelledCommand` in `src/Core/Model/StateCommands/` that transitions a work order from InProgress to Cancelled
- The command is executable only by the Assignee of the work order
- On execution, the command clears `Assignee` and `AssignedDate` (consistent with existing `AssignedToCancelledCommand` behavior)
- The command is registered in `StateCommandList.GetAllStateCommands()`
- Unit tests validating command validity, authorization, and state transition
- Integration tests validating persistence through `StateCommandHandler`
- Updated state machine architecture diagram

## Capabilities

### New Capabilities
- `inprogress-to-cancelled-command`: A new state command enabling the assignee to cancel a work order directly from InProgress status

### Modified Capabilities
- `state-command-list-registration`: The `StateCommandList` class registers the new `InProgressToCancelledCommand` alongside existing commands
- `state-diagram-update`: The work order state machine diagram is updated to show the new InProgress to Cancelled transition

## Impact

- **New file**: `src/Core/Model/StateCommands/InProgressToCancelledCommand.cs`
- **Modified file**: `src/Core/Services/Impl/StateCommandList.cs` — new command added to `GetAllStateCommands()`
- **New test file**: `src/UnitTests/Core/Model/StateCommands/InProgressToCancelledCommandTests.cs`
- **New test file**: `src/IntegrationTests/DataAccess/Handlers/StateCommandHandlerForInProgressCancelTests.cs`
- **Modified file**: `arch/arch-state-workorder.md` — new transition added to state diagram
- **Database**: No schema changes — reuses existing WorkOrder table and Cancelled status
- **UI**: No UI changes required — the existing `WorkOrderManage.razor` dynamically renders action buttons from `StateCommandList.GetValidStateCommands()`, so the "Cancel" button will automatically appear for the assignee when the work order is InProgress
