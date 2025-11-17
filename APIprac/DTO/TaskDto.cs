namespace APIprac.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? Deadline { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int? AssignedToId { get; set; }
        public string? AssignedToName { get; set; }
    }

    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Priority { get; set; } = "Medium";
        public string Status { get; set; } = "New";
        public DateTime? Deadline { get; set; }
        public int ProjectId { get; set; }
        public int? AssignedToId { get; set; }
    }

    public class UpdateTaskDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Priority { get; set; }
        public string? Status { get; set; }
        public DateTime? Deadline { get; set; }
        public int? AssignedToId { get; set; }
    }

    public class TaskQueryParams
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? AssigneeId { get; set; }
        public int? ProjectId { get; set; }
    }
}