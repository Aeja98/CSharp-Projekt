using System;
using System.Collections.Generic;
using Projekt.Models;

namespace Projekt.Services;
//Defines what app can do: add task, list tasks, mark finsihed, remove
public interface ITodoService
{
    TodoItem AddTask(string title, string category, DateTime dueDate, float hours, float difficulty);
    List<TodoItem> GetAll();
    bool MarkDone(Guid id);
    bool Remove(Guid id);
}