using System;

namespace NotesApp.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public PriorityLevel Priority { get; set; }
    }

    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }
}