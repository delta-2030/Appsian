namespace TaskApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }                // Unique ID
        public string Description { get; set; }    // Task text
        public bool IsCompleted { get; set; }      // Completion flag
    }
}
