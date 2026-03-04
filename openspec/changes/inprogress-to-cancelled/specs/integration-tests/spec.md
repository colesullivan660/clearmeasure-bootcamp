## ADDED Requirements

### Requirement: Integration tests for InProgressToCancelledCommand persistence
Integration tests SHALL exist in `src/IntegrationTests/DataAccess/Handlers/StateCommandHandlerForInProgressCancelTests.cs` following the established `IntegratedTestBase` pattern.

#### Scenario: ShouldSaveWorkOrderWithNoAssigneeAfterCancel
- **GIVEN** a work order persisted in the database with status `InProgress`, a Creator, and an Assignee
- **WHEN** `InProgressToCancelledCommand` is executed through the `StateCommandHandler`
- **THEN** the persisted work order SHALL have status `Cancelled`
- **AND** `Assignee` SHALL be `null`
- **AND** `AssignedDate` SHALL be `null`
- **AND** `Creator` SHALL still reference the original creator
- **AND** `Title` and `Description` SHALL be unchanged
