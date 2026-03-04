## 1. Core Domain Changes

- [ ] 1.1 Create `CompleteToAssignedCommand` in `src/Core/Model/StateCommands/` following `StateCommandBase` pattern
- [ ] 1.2 Update `WorkOrder.CanReassign()` to return `true` for `Complete` status in addition to `Draft`
- [ ] 1.3 Register `CompleteToAssignedCommand` in `StateCommandList.GetAllStateCommands()`

## 2. Unit Tests

- [ ] 2.1 Test that `CompleteToAssignedCommand` transitions status from Complete to Assigned
- [ ] 2.2 Test that `CompleteToAssignedCommand` clears `CompletedDate` and sets `AssignedDate`
- [ ] 2.3 Test that only the creator can execute `CompleteToAssignedCommand`
- [ ] 2.4 Test that `CompleteToAssignedCommand.IsValid()` returns false for non-Complete statuses
- [ ] 2.5 Test that `WorkOrder.CanReassign()` returns `true` for Complete status
- [ ] 2.6 Test that `StateCommandList.GetAllStateCommands()` includes `CompleteToAssignedCommand`

## 3. Integration Tests

- [ ] 3.1 Test that reassigning a completed work order persists the new assignee, Assigned status, cleared CompletedDate, and new AssignedDate

## 4. Architecture Documentation

- [ ] 4.1 Update `arch/arch-state-workorder.md` to include the Complete -> Assigned transition
