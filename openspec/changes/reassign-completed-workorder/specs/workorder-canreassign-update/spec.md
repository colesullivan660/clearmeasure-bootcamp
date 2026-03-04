## MODIFIED Requirements

### Requirement: CanReassign includes Complete status
The `WorkOrder.CanReassign()` method SHALL return `true` when the work order status is **Complete**, in addition to the existing **Draft** status.

#### Scenario: CanReassign returns true for Draft
- **GIVEN** a work order in Draft status
- **WHEN** `CanReassign()` is called
- **THEN** it returns true

#### Scenario: CanReassign returns true for Complete
- **GIVEN** a work order in Complete status
- **WHEN** `CanReassign()` is called
- **THEN** it returns true

#### Scenario: CanReassign returns false for Assigned
- **GIVEN** a work order in Assigned status
- **WHEN** `CanReassign()` is called
- **THEN** it returns false

#### Scenario: CanReassign returns false for InProgress
- **GIVEN** a work order in InProgress status
- **WHEN** `CanReassign()` is called
- **THEN** it returns false

#### Scenario: CanReassign returns false for Cancelled
- **GIVEN** a work order in Cancelled status
- **WHEN** `CanReassign()` is called
- **THEN** it returns false
