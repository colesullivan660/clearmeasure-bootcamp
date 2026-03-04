using ClearMeasure.Bootcamp.Core.Services;

namespace ClearMeasure.Bootcamp.Core.Model.StateCommands;

public record InProgressToDraftCommand(WorkOrder WorkOrder, Employee CurrentUser)
    : StateCommandBase(WorkOrder, CurrentUser)
{
    public const string Name = "Unassign";

    public override WorkOrderStatus GetBeginStatus() => WorkOrderStatus.InProgress;

    public override WorkOrderStatus GetEndStatus() => WorkOrderStatus.Draft;

    protected override bool UserCanExecute(Employee currentUser) => currentUser == WorkOrder.Assignee;

    public override string TransitionVerbPresentTense => Name;

    public override string TransitionVerbPastTense => "Unassigned";

    public override void Execute(StateCommandContext context)
    {
        WorkOrder.Assignee = null;
        WorkOrder.AssignedDate = null;
        base.Execute(context);
    }
}
