using System;

namespace Projekt.Models;
//Create list of statuses and labels
public enum TodoStatus { Todo, Doing, Done }
public enum PriorityTier { Low, Medium, High }
//Give each task unique ID (guid) and avoid null string
public class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Category { get; set; } = "";
    public DateTime DueDate { get; set; }
    public float EstimatedHours { get; set; }
    public float Difficulty { get; set; } // 1–5
    public TodoStatus Status { get; set; } = TodoStatus.Todo;
    public PriorityTier Priority { get; set; } = PriorityTier.Medium;
}
