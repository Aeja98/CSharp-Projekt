using System;
using System.Collections.Generic;
using System.Linq;
using Projekt.Models;

namespace Projekt.Services;

//Class to add task with input, sort them and option to mark done
public class TodoService : ITodoService
{
    //Grabs items in current storage and priority predictor
    private readonly List<TodoItem> _items = new();
    private readonly IPriorityService _priorityService;

    //Priority necessary with task
    public TodoService(IPriorityService priorityService)
    {
        _priorityService = priorityService;
    }

    //Create task item with the user input
    public TodoItem AddTask(string title, string category, DateTime dueDate, float hours, float difficulty)
    {
        var item = new TodoItem
        {
            Title = title,
            Category = category,
            DueDate = dueDate,
            EstimatedHours = hours,
            Difficulty = difficulty,
            //Calls ML to predict priority and store
            Priority = _priorityService.PredictPriority(hours, difficulty, dueDate, category)
        };

        //Adds task and returns item
        _items.Add(item);
        return item;
    }

    //Sorts the tasks first by prio Low <- Med <- High
    //If same prio, earliest due date first
    public List<TodoItem> GetAll()
        => _items
            .OrderByDescending(i => i.Priority) 
            .ThenBy(i => i.DueDate)
            .ToList();

    //Mark done - Looks for task via id
    //If not found return false ("Task not found")
    public bool MarkDone(Guid id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;
        item.Status = TodoStatus.Done;
        return true;
    }
    //Remove task from list via id (same idea as above)
    public bool Remove(Guid id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;
        _items.Remove(item);
        return true;
    }
}