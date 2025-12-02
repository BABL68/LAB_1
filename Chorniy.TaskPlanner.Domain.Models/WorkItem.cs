using Chorniy.TaskPlanner.Domain.Models.Enums;
using System;

namespace Chorniy.TaskPlanner.Domain.Models
{
    public class WorkItem
    {
        public Guid Id { get; set; }

        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(7);
        public Priority Priority { get; set; } = Priority.None;
        public Complexity Complexity { get; set; } = Complexity.Hours;

        public required string Title { get; set; }

        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public WorkItem Clone()
        {
            return new WorkItem
            {
               
                Id = this.Id,
                CreationDate = this.CreationDate,
                DueDate = this.DueDate,
                Priority = this.Priority,
                Complexity = this.Complexity,
                Title = this.Title,
                Description = this.Description,
                IsCompleted = this.IsCompleted
            };
        }

        public override string ToString()
        {
            
            return $" {Title} : due {DueDate:dd.MM.yyyy}, {Priority.ToString().ToLower()} priority. Description: {Description}";
        }
    }
}