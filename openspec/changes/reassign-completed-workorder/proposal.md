## Why

Currently, once a work order reaches Complete status, no further state transitions are available. The creator has no way to redirect completed work to a different team member without creating an entirely new work order. This loses history and continuity. Allowing the creator to reassign a completed work order back to Assigned status with a new assignee enables follow-up work, corrections, and hand-offs while preserving the original work order record.

## What Changes

- Add `CompleteToAssignedCommand` to `src/Core/Model/StateCommands/` that transitions a work order from Complete to Assigned with a new assignee
- The command validates that the requesting user is the work order creator (only creators can reassign completed work orders)
- On execution: clear `CompletedDate`, set `AssignedDate` to current time, change status to Assigned
- Update `WorkOrder.CanReassign()` to return `true` when status is Complete (in addition to Draft)
- Register the new command in `StateCommandList.GetAllStateCommands()`
- The UI assignee dropdown becomes enabled when the creator views a completed work order, and a "Reassign" button appears

## Capabilities

### New Capabilities
- Creators can reassign a Complete work order to a different employee, transitioning it back to Assigned status
- The new assignee inherits the work order and can begin working on it via the normal Assigned -> InProgress flow

### Modified Capabilities
- `WorkOrder.CanReassign()` returns `true` for both Draft and Complete statuses
- `StateCommandList.GetAllStateCommands()` includes the new `CompleteToAssignedCommand`
- `WorkOrderManage` page shows the assignee dropdown and action buttons for completed work orders when viewed by the creator

## Impact

- **Core** -- New `CompleteToAssignedCommand` state command; updated `CanReassign()` on `WorkOrder`
- **DataAccess** -- No handler changes needed; existing `StateCommandHandler` handles all `StateCommandBase` subclasses
- **UI.Shared** -- No template changes needed; existing `CanReassign()` check and `ValidCommands` rendering automatically pick up the new command
- **Database** -- No schema changes
- **Architecture docs** -- `arch-state-workorder.md` updated with new Complete -> Assigned transition

## Acceptance Criteria

### Unit Tests
- `CompleteToAssignedCommand_ShouldTransitionToAssigned` -- verify status changes from Complete to Assigned
- `CompleteToAssignedCommand_ShouldClearCompletedDate` -- verify CompletedDate is set to null
- `CompleteToAssignedCommand_ShouldSetAssignedDate` -- verify AssignedDate is set to current time
- `CompleteToAssignedCommand_ShouldOnlyAllowCreator` -- verify only the creator can execute the command
- `CompleteToAssignedCommand_ShouldRejectNonCreator` -- verify non-creators (e.g., assignee) cannot execute
- `WorkOrder_CanReassign_ShouldReturnTrueForComplete` -- verify CanReassign() returns true for Complete status
- `StateCommandList_ShouldIncludeCompleteToAssignedCommand` -- verify the command is registered

### Integration Tests
- `CompleteToAssignedCommand_ShouldPersistReassignment` -- reassign a completed work order and verify the new status, assignee, dates are persisted
