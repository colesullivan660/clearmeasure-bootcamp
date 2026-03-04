using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.StateCommands;
using ClearMeasure.Bootcamp.Core.Services;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model.StateCommands;

[TestFixture]
public class CompleteToAssignedCommandTests
{
    [Test]
    public void ShouldTransitionFromCompleteToAssigned()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var assignee = new Employee { Id = Guid.NewGuid(), UserName = "assignee" };
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Complete,
            Creator = creator,
            Assignee = assignee,
            CompletedDate = new DateTime(2026, 1, 15)
        };

        var command = new CompleteToAssignedCommand(workOrder, creator);
        var context = new StateCommandContext { CurrentDateTime = new DateTime(2026, 3, 4) };

        command.Execute(context);

        workOrder.Status.ShouldBe(WorkOrderStatus.Assigned);
    }

    [Test]
    public void ShouldClearCompletedDate()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Complete,
            Creator = creator,
            Assignee = new Employee { Id = Guid.NewGuid() },
            CompletedDate = new DateTime(2026, 1, 15)
        };

        var command = new CompleteToAssignedCommand(workOrder, creator);
        var context = new StateCommandContext { CurrentDateTime = new DateTime(2026, 3, 4) };

        command.Execute(context);

        workOrder.CompletedDate.ShouldBeNull();
    }

    [Test]
    public void ShouldSetAssignedDate()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var expectedDate = new DateTime(2026, 3, 4, 10, 30, 0);
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Complete,
            Creator = creator,
            Assignee = new Employee { Id = Guid.NewGuid() },
            CompletedDate = new DateTime(2026, 1, 15)
        };

        var command = new CompleteToAssignedCommand(workOrder, creator);
        var context = new StateCommandContext { CurrentDateTime = expectedDate };

        command.Execute(context);

        workOrder.AssignedDate.ShouldBe(expectedDate);
    }

    [Test]
    public void ShouldBeValidWhenCreatorExecutesOnCompleteWorkOrder()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Complete,
            Creator = creator,
            Assignee = new Employee { Id = Guid.NewGuid() }
        };

        var command = new CompleteToAssignedCommand(workOrder, creator);

        command.IsValid().ShouldBeTrue();
    }

    [Test]
    public void ShouldBeInvalidWhenNonCreatorExecutes()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var nonCreator = new Employee { Id = Guid.NewGuid(), UserName = "other" };
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Complete,
            Creator = creator,
            Assignee = nonCreator
        };

        var command = new CompleteToAssignedCommand(workOrder, nonCreator);

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldBeInvalidWhenStatusIsNotComplete()
    {
        var creator = new Employee { Id = Guid.NewGuid(), UserName = "creator" };
        var workOrder = new WorkOrder
        {
            Id = Guid.NewGuid(),
            Status = WorkOrderStatus.Assigned,
            Creator = creator,
            Assignee = new Employee { Id = Guid.NewGuid() }
        };

        var command = new CompleteToAssignedCommand(workOrder, creator);

        command.IsValid().ShouldBeFalse();
    }

    [Test]
    public void ShouldHaveCorrectTransitionVerbs()
    {
        var creator = new Employee { Id = Guid.NewGuid() };
        var workOrder = new WorkOrder { Creator = creator };

        var command = new CompleteToAssignedCommand(workOrder, creator);

        command.TransitionVerbPresentTense.ShouldBe("Reassign");
        command.TransitionVerbPastTense.ShouldBe("Reassigned");
    }

    [Test]
    public void ShouldMatchOnReassignName()
    {
        var creator = new Employee { Id = Guid.NewGuid() };
        var workOrder = new WorkOrder { Creator = creator };

        var command = new CompleteToAssignedCommand(workOrder, creator);

        command.Matches("Reassign").ShouldBeTrue();
        command.Matches("Complete").ShouldBeFalse();
    }

    [Test]
    public void ShouldReturnCorrectBeginAndEndStatuses()
    {
        var creator = new Employee { Id = Guid.NewGuid() };
        var workOrder = new WorkOrder { Creator = creator };

        var command = new CompleteToAssignedCommand(workOrder, creator);

        command.GetBeginStatus().ShouldBe(WorkOrderStatus.Complete);
        command.GetEndStatus().ShouldBe(WorkOrderStatus.Assigned);
    }
}
