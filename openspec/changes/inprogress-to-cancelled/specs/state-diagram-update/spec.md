## MODIFIED Requirements

### Requirement: State machine diagram includes InProgress to Cancelled transition
The work order state machine diagram in `arch/arch-state-workorder.md` SHALL include the new transition from InProgress to Cancelled.

#### Scenario: Diagram shows InProgress to Cancelled transition
- **WHEN** the state machine diagram is examined
- **THEN** it SHALL include a transition from `InProgress` to `Cancelled` labeled `InProgressToCancelledCommand`
