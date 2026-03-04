## ADDED Requirements

### Requirement: InProgressToCancelledCommand transitions work order from InProgress to Cancelled
The system SHALL include a state command `InProgressToCancelledCommand` that transitions a work order from InProgress status to Cancelled status.

#### Scenario: Command reports correct begin and end statuses
- **WHEN** the `InProgressToCancelledCommand` is inspected
- **THEN** `GetBeginStatus()` SHALL return `WorkOrderStatus.InProgress`
- **AND** `GetEndStatus()` SHALL return `WorkOrderStatus.Cancelled`

#### Scenario: Command is valid when status is InProgress and current user is Assignee
- **GIVEN** a work order with status `InProgress`
- **AND** the current user is the work order's Assignee
- **WHEN** `IsValid()` is called
- **THEN** it SHALL return `true`

#### Scenario: Command is not valid when status is not InProgress
- **GIVEN** a work order with status other than `InProgress` (e.g., `Draft`, `Assigned`, `Complete`)
- **WHEN** `IsValid()` is called
- **THEN** it SHALL return `false`

#### Scenario: Command is not valid when current user is not the Assignee
- **GIVEN** a work order with status `InProgress`
- **AND** the current user is NOT the work order's Assignee
- **WHEN** `IsValid()` is called
- **THEN** it SHALL return `false`

### Requirement: InProgressToCancelledCommand clears assignee data on execution
When executed, the command SHALL clear the assignee-related fields on the work order.

#### Scenario: Execute clears Assignee and AssignedDate
- **GIVEN** a work order in InProgress status with an Assignee and AssignedDate set
- **WHEN** `Execute()` is called
- **THEN** `WorkOrder.Assignee` SHALL be `null`
- **AND** `WorkOrder.AssignedDate` SHALL be `null`
- **AND** `WorkOrder.Status` SHALL be `WorkOrderStatus.Cancelled`

### Requirement: InProgressToCancelledCommand uses "Cancel" verb
The command SHALL use "Cancel" as the present tense verb and "Cancelled" as the past tense verb.

#### Scenario: Verb values
- **WHEN** the command's verb properties are inspected
- **THEN** `TransitionVerbPresentTense` SHALL be `"Cancel"`
- **AND** `TransitionVerbPastTense` SHALL be `"Cancelled"`
