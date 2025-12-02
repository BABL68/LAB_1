using System;
using System.Linq;
using System.Collections.Generic;
using Chorniy.TaskPlanner.Domain.Models;
using Chorniy.TaskPlanner.Domain.Models.Enums;
using Chorniy.TaskPlanner.DataAccess.Abstractions;

namespace Chorniy.TaskPlanner.Domain.Logic
{
    public class SimpleTaskPlanner
    {
        private readonly IWorkItemsRepository _repository;

        public SimpleTaskPlanner(IWorkItemsRepository repository)
        {
            _repository = repository;
        }

        public WorkItem[] CreatePlan()
        {
            return _repository.GetAll()
                .Where(item => !item.IsCompleted)
                .OrderBy(item => item.DueDate)                
                .ThenByDescending(item => item.Priority)       
                .ToArray();
        }
    }
}
