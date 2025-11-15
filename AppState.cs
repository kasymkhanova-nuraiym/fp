using BlazorWasmProductiveApp.Models;

namespace BlazorWasmProductiveApp.Shared;

public class AppState
{
    public List<TodoItem> Todos { get; set; } = new();
    public List<Habit> Habits { get; set; } = new();

    public event Action? OnChange;

    public void AddTodo(string title)
    {
        Todos.Add(new TodoItem { Title = title });
        Notify();
    }

    public void ToggleTodo(Guid id)
    {
        var todo = Todos.FirstOrDefault(t => t.Id == id);
        if (todo != null)
        {
            todo.IsDone = !todo.IsDone;
            Notify();
        }
    }

    public void AddHabit(string name)
    {
        Habits.Add(new Habit { Name = name });
        Notify();
    }

    public void IncreaseStreak(Guid id)
    {
        var h = Habits.FirstOrDefault(x => x.Id == id);
        if (h != null)
        {
            h.Streak++;
            Notify();
        }
    }

    private void Notify() => OnChange?.Invoke();
}
