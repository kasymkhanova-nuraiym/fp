namespace BlazorWasmProductiveApp.Models;

public class Habit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public int Streak { get; set; } = 0;
}
