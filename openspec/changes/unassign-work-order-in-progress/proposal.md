## Why

When a work order is in the **InProgress** status, the assignee can only **Shelve** (return to Assigned, keeping themselves as assignee) or **Complete** the work order. There is no mechanism for the assignee to fully remove themselves from the work order. In practice, an assignee may realize mid-work that they cannot complete a task — due to shifting priorities, incorrect assignment, or capacity constraints. Today they must ask the creator to cancel the work order or wait for external intervention. Allowing the assignee to unassign themselves returns the work order to **Draft** status, clearing the assignment so the creator can reassign it.

## What Changes

- New state command `InProgressToDraftCommand` with transition verb "Unassign"
- New state transition: `InProgress --[Unassign]--> Draft` (Assignee only)
- The command clears `Assignee` and `AssignedDate` on the work order
- `StateCommandList` registers the new command
- Unit tests validate the command's validity rules and state transition behavior

## Capabilities

### New Capabilities
- `unassign-command`: A state command allowing the assignee to unassign themselves from an in-progress work order, returning it to Draft status

### Modified Capabilities
- `StateCommandList` is updated to include the new `InProgressToDraftCommand`

## Impact

- **New file**: `src/Core/Model/StateCommands/InProgressToDraftCommand.cs`
- **Modified file**: `src/Core/Services/Impl/StateCommandList.cs` — adds the new command to the list
- **New test file**: `src/UnitTests/Core/Model/StateCommands/InProgressToDraftCommandTests.cs`
- **Database**: No schema changes — reuses existing WorkOrder table columns (Assignee, AssignedDate, Status)
- **UI**: No UI changes required — the existing `WorkOrderManage` page dynamically renders valid commands from `StateCommandList`, so the "Unassign" button will appear automatically for the assignee when a work order is InProgress
