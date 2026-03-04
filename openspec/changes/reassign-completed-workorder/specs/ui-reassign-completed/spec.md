## MODIFIED Requirements

### Requirement: UI enables reassignment for completed work orders
The `WorkOrderManage` page SHALL enable the assignee dropdown and show a "Reassign" action button when the creator views a completed work order.

#### Scenario: Creator views a completed work order
- **GIVEN** a work order in Complete status
- **AND** the current user is the creator
- **WHEN** the `WorkOrderManage` page loads
- **THEN** the assignee dropdown is enabled (because `CanReassign()` returns true)
- **AND** a "Reassign" button is visible in the action buttons area

#### Scenario: Non-creator views a completed work order
- **GIVEN** a work order in Complete status
- **AND** the current user is NOT the creator
- **WHEN** the `WorkOrderManage` page loads
- **THEN** the page displays "This work order is read-only for you at this time."
- **AND** no action buttons are shown

#### Scenario: Creator reassigns via the UI
- **GIVEN** a work order in Complete status displayed on the `WorkOrderManage` page
- **AND** the current user is the creator
- **WHEN** the creator selects a new assignee from the dropdown and clicks "Reassign"
- **THEN** the work order transitions to Assigned status with the selected assignee
- **AND** the user is redirected to the work order search page
