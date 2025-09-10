namespace ToDoApp.Models
{
    // This class represents a single To-Do item.
    public class ToDoItem
    {
        public int Id { get; set; }
        public required string Description { get; set; }
        public bool IsDone { get; set; }
        public bool IsFavorite { get; set; }
    }
}
