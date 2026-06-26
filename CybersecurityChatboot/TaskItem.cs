using System;

public class TaskItem
{
    // Each property stores one piece of information about a task
    public int Id { get; set; }                  // unique number from database
    public string Title { get; set; }            // short task name
    public string Description { get; set; }      // task details
    public DateTime? ReminderDate { get; set; }  // optional date (? means can be empty)
    public bool IsCompleted { get; set; }        // true = done, false = not done
    public DateTime CreatedAt { get; set; }      // when task was created

    // This controls how the task looks when shown in a list
    public override string ToString()
    {
        string status = IsCompleted ? "✅" : "⏳"; // done or pending icon
        string reminder = ReminderDate.HasValue
            ? $" | Reminder: {ReminderDate.Value:yyyy-MM-dd}"
            : "";
        return $"{status} {Title}{reminder}";
    }
}