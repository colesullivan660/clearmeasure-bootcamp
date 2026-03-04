## ADDED Requirements

### Requirement: InProgressToDraftCommand exists as a state command
The system SHALL include a state command `InProgressToDraftCommand` with transition verb "Unassign" that transitions a work order from InProgress to Draft status.

#### Scenario: Command is valid for assignee on InProgress work order
- **GIVEN** a work order in InProgress status with an assigned employee
- **WHEN** the assigned employee attempts to execute the Unassign command
- **THEN** the command `IsValid()` returns true

#### Scenario: Command is not valid for non-assignee
- **GIVEN** a work order in InProgress status
- **WHEN** an employee who is NOT the assignee attempts to execute the Unassign command
- **THEN** the command `IsValid()` returns false

#### Scenario: Command is not valid in wrong status
- **GIVEN** a work order in Draft status
- **WHEN** any employee attempts to execute the Unassign command
- **THEN** the command `IsValid()` returns false

#### Scenario: Command is not valid in Assigned status
- **GIVEN** a work order in Assigned status
- **WHEN** the assignee attempts to execute the Unassign command
- **THEN** the command `IsValid()` returns false

### Requirement: Unassign command clears assignment and returns to Draft
When the Unassign command is executed, the system SHALL set the work order status to Draft and clear the Assignee and AssignedDate fields.

#### Scenario: Successful unassign transition
- **GIVEN** a work order in InProgress status with Assignee set and AssignedDate set
- **WHEN** the assignee executes the Unassign command
- **THEN** the work order status is Draft
- **AND** the work order Assignee is null
- **AND** the work order AssignedDate is null

### Requirement: Unassign command is registered in StateCommandList
The `StateCommandList.GetAllStateCommands` method SHALL include `InProgressToDraftCommand` so that it appears as a valid action for eligible users on the WorkOrderManage page.

#### Scenario: Unassign appears in valid commands for assignee
- **GIVEN** a work order in InProgress status
- **AND** the current user is the assignee
- **WHEN** `GetValidStateCommands` is called
- **THEN** the returned commands include one with `TransitionVerbPresentTense` equal to "Unassign"

#### Scenario: Unassign does not appear for non-assignee
- **GIVEN** a work order in InProgress status
- **AND** the current user is NOT the assignee
- **WHEN** `GetValidStateCommands` is called
- **THEN** the returned commands do NOT include one with `TransitionVerbPresentTense` equal to "Unassign"
