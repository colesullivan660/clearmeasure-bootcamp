## MODIFIED Requirements

### Requirement: StateCommandList includes InProgressToCancelledCommand
The `StateCommandList.GetAllStateCommands()` method SHALL include `InProgressToCancelledCommand` in the list of all state commands returned for a given work order and current user.

#### Scenario: InProgressToCancelledCommand is in the full command list
- **WHEN** `GetAllStateCommands(workOrder, currentUser)` is called
- **THEN** the returned array SHALL contain an instance of `InProgressToCancelledCommand`

#### Scenario: Cancel button appears for assignee on InProgress work order
- **GIVEN** a work order with status `InProgress`
- **AND** the current user is the work order's Assignee
- **WHEN** `GetValidStateCommands(workOrder, currentUser)` is called
- **THEN** the returned array SHALL contain a command with `TransitionVerbPresentTense` equal to `"Cancel"`

#### Scenario: Cancel button does not appear for non-assignee on InProgress work order
- **GIVEN** a work order with status `InProgress`
- **AND** the current user is NOT the work order's Assignee
- **WHEN** `GetValidStateCommands(workOrder, currentUser)` is called
- **THEN** the returned array SHALL NOT contain a command with `TransitionVerbPresentTense` equal to `"Cancel"`
