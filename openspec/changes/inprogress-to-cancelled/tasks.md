## 1. Core Domain Command

- [ ] 1.1 Create `src/Core/Model/StateCommands/InProgressToCancelledCommand.cs` extending `StateCommandBase`
- [ ] 1.2 Implement `GetBeginStatus()` returning `WorkOrderStatus.InProgress`
- [ ] 1.3 Implement `GetEndStatus()` returning `WorkOrderStatus.Cancelled`
- [ ] 1.4 Implement `UserCanExecute()` returning `true` only when `currentUser == WorkOrder.Assignee`
- [ ] 1.5 Override `Execute()` to clear `WorkOrder.AssignedDate` and `WorkOrder.Assignee` before calling `base.Execute()`
- [ ] 1.6 Set `TransitionVerbPresentTense` to `"Cancel"` and `TransitionVerbPastTense` to `"Cancelled"`

## 2. State Command Registration

- [ ] 2.1 Add `InProgressToCancelledCommand` to `StateCommandList.GetAllStateCommands()` in `src/Core/Services/Impl/StateCommandList.cs`

## 3. Unit Tests

- [ ] 3.1 Create `src/UnitTests/Core/Model/StateCommands/InProgressToCancelledCommandTests.cs` extending `StateCommandBaseTests`
- [ ] 3.2 Test: `ShouldNotBeValidInWrongStatus` — command with status != InProgress returns `IsValid() == false`
- [ ] 3.3 Test: `ShouldNotBeValidWithWrongEmployee` — command where currentUser != Assignee returns `IsValid() == false`
- [ ] 3.4 Test: `ShouldBeValid` — command with InProgress status and currentUser == Assignee returns `IsValid() == true`
- [ ] 3.5 Test: `ShouldTransitionStateProperly` — executing command sets status to Cancelled and clears Assignee/AssignedDate

## 4. Integration Tests

- [ ] 4.1 Create `src/IntegrationTests/DataAccess/Handlers/StateCommandHandlerForInProgressCancelTests.cs` extending `IntegratedTestBase`
- [ ] 4.2 Test: `ShouldSaveWorkOrderWithNoAssigneeAfterCancel` — persist a cancel from InProgress and verify Assignee is null, AssignedDate is null, status is Cancelled

## 5. Architecture Diagram Update

- [ ] 5.1 Update `arch/arch-state-workorder.md` to include the `InProgress --> Cancelled` transition
