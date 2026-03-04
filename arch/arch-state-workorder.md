# Work Order State Transitions

```mermaid
stateDiagram-v2
    direction LR

    [*] --> Draft : Create

    Draft --> Draft : SaveDraftCommand
    Draft --> Assigned : DraftToAssignedCommand

    Assigned --> InProgress : AssignedToInProgressCommand
    Assigned --> Cancelled : AssignedToCancelledCommand

    InProgress --> Assigned : InProgressToAssignedCommand
    InProgress --> Complete : InProgressToCompleteCommand
    InProgress --> Cancelled : InProgressToCancelledCommand

    Complete --> [*]
    Cancelled --> [*]
```