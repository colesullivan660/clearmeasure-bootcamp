## ADDED Requirements

### Requirement: Unit tests for InProgressToCancelledCommand
Unit tests SHALL exist in `src/UnitTests/Core/Model/StateCommands/InProgressToCancelledCommandTests.cs` following the established `StateCommandBaseTests` pattern.

#### Scenario: ShouldNotBeValidInWrongStatus
- **GIVEN** a work order with status `Draft` (or any status other than InProgress)
- **AND** the current user is the work order's Assignee
- **WHEN** a new `InProgressToCancelledCommand` is created and `IsValid()` is called
- **THEN** `IsValid()` SHALL return `false`

#### Scenario: ShouldNotBeValidWithWrongEmployee
- **GIVEN** a work order with status `InProgress`
- **AND** the current user is NOT the work order's Assignee (a different `Employee` instance)
- **WHEN** a new `InProgressToCancelledCommand` is created and `IsValid()` is called
- **THEN** `IsValid()` SHALL return `false`

#### Scenario: ShouldBeValid
- **GIVEN** a work order with status `InProgress`
- **AND** the current user IS the work order's Assignee
- **WHEN** a new `InProgressToCancelledCommand` is created and `IsValid()` is called
- **THEN** `IsValid()` SHALL return `true`

#### Scenario: ShouldTransitionStateProperly
- **GIVEN** a work order with status `InProgress` and a Number set
- **AND** the work order has an Assignee
- **WHEN** `Execute(new StateCommandContext())` is called
- **THEN** `WorkOrder.Status` SHALL equal `WorkOrderStatus.Cancelled`
- **AND** `WorkOrder.Assignee` SHALL be `null`
- **AND** `WorkOrder.AssignedDate` SHALL be `null`
