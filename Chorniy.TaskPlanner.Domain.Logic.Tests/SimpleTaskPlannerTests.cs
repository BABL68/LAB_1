using Xunit;
using Moq;
using System;
using System.Linq;
using Chorniy.TaskPlanner.Domain.Logic;
using Chorniy.TaskPlanner.Domain.Models;
using Chorniy.TaskPlanner.Domain.Models.Enums;
using Chorniy.TaskPlanner.DataAccess.Abstractions;

public class SimpleTaskPlannerTests
{
    
    private static readonly Guid LowItemId = new Guid("10000000-0000-0000-0000-000000000001");
    private static readonly Guid HighItemId = new Guid("20000000-0000-0000-0000-000000000002");
    private static readonly Guid HighItemLaterId = new Guid("30000000-0000-0000-0000-000000000003");
    private static readonly Guid CompletedItemId = new Guid("40000000-0000-0000-0000-000000000004");


    [Fact]
    public void CreatePlan_ShouldSortByDueDateAndExcludeCompletedItems()
    {
        
        var completedItem = new WorkItem
        {
            Id = CompletedItemId,
            Title = "Completed Task",
            IsCompleted = true,
            Priority = Priority.Urgent
        };

        
        var highItem = new WorkItem
        {
            Id = HighItemId,
            Title = "B High Task (Due +5)",
            IsCompleted = false,
            Priority = Priority.High,
            DueDate = DateTime.Today.AddDays(5)
        };

        
        var lowItem = new WorkItem
        {
            Id = LowItemId,
            Title = "A Low Task (Due +1)",
            IsCompleted = false,
            Priority = Priority.Low,
            DueDate = DateTime.Today.AddDays(1)
        };

        
        var highItemLater = new WorkItem
        {
            Id = HighItemLaterId,
            Title = "C High Task (Due +10)",
            IsCompleted = false,
            Priority = Priority.High,
            DueDate = DateTime.Today.AddDays(10)
        };

        
        var testItems = new WorkItem[] { highItemLater, completedItem, lowItem, highItem };

        
        var expectedPlan = new WorkItem[] { lowItem, highItem, highItemLater };

        
        var mockRepository = new Mock<IWorkItemsRepository>();
        mockRepository.Setup(r => r.GetAll()).Returns(testItems);

      
        var planner = new SimpleTaskPlanner(mockRepository.Object);
        var plan = planner.CreatePlan().ToArray();

        
        Assert.DoesNotContain(completedItem, plan);

        
        Assert.Equal(3, plan.Length);

        
        Assert.Equal(expectedPlan[0].Id, plan[0].Id);
        Assert.Equal(expectedPlan[1].Id, plan[1].Id);
        Assert.Equal(expectedPlan[2].Id, plan[2].Id);
    }
}