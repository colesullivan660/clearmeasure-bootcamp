## 1. State Command Implementation

- [x] 1.1 Create `src/Core/Model/StateCommands/InProgressToDraftCommand.cs` — new state command record transitioning InProgress to Draft, clearing Assignee and AssignedDate, authorized for assignee only
- [x] 1.2 Register `InProgressToDraftCommand` in `src/Core/Services/Impl/StateCommandList.cs`

## 2. Unit Tests

- [x] 2.1 Create `src/UnitTests/Core/Model/StateCommands/InProgressToDraftCommandTests.cs` with tests:
  - Should not be valid in wrong status (e.g., Draft)
  - Should not be valid in Assigned status
  - Should not be valid with wrong employee (non-assignee)
  - Should be valid when InProgress and current user is assignee
  - Should transition status to Draft
  - Should clear Assignee
  - Should clear AssignedDate
- [x] 2.2 Update `src/UnitTests/Core/Services/StateCommandListTests.cs` to expect 7 commands (was 6)

## 3. Build and Verify

- [x] 3.1 Build the solution with `dotnet build src/UnitTests/UnitTests.csproj`
- [x] 3.2 Run unit tests with `dotnet test src/UnitTests/UnitTests.csproj` — all 136 tests pass
