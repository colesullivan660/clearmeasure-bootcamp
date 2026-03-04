## ADDED Requirements

### Requirement: Complete to Assigned state transition
The system SHALL provide a `CompleteToAssignedCommand` state command that transitions a work order from **Complete** to **Assigned** status with a new assignee.

#### Scenario: Creator reassigns a completed work order
- **GIVEN** a work order in Complete status
- **AND** the current user is the work order's creator
- **WHEN** the `CompleteToAssignedCommand` is executed
- **THEN** the work order status changes to Assigned
- **AND** the `CompletedDate` is cleared (set to null)
- **AND** the `AssignedDate` is set to the current date/time

#### Scenario: Non-creator cannot reassign a completed work order
- **GIVEN** a work order in Complete status
- **AND** the current user is NOT the work order's creator (e.g., the assignee)
- **WHEN** `CompleteToAssignedCommand.IsValid()` is evaluated
- **THEN** it returns false

#### Scenario: Command is invalid for non-Complete statuses
- **GIVEN** a work order in a status other than Complete (e.g., Draft, Assigned, InProgress, Cancelled)
- **WHEN** `CompleteToAssignedCommand.IsValid()` is evaluated
- **THEN** it returns false regardless of the current user

#### Scenario: Command is registered in the state command list
- **GIVEN** the `StateCommandList`
- **WHEN** `GetAllStateCommands()` is called
- **THEN** the returned list includes a `CompleteToAssignedCommand` instance

#### Scenario: Persistence of reassigned work order
- **GIVEN** a completed work order persisted in the database
- **AND** the current user is the creator
- **WHEN** the `CompleteToAssignedCommand` is executed and persisted via `StateCommandHandler`
- **THEN** the database record shows status Assigned, the new assignee, cleared CompletedDate, and updated AssignedDate
