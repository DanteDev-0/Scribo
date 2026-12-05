namespace Scribo.Core.Models
{
    public class LectureRecord
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? FormattedNotes { get; set; } = null;
        public string? UserId { get; set; }
        public int DurationSeconds { get; set; }
        public LectureStatus Status { get; set; } = LectureStatus.Queued;
        public string? AudioPath { get; set; }
        public string? RawTranscript { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? ErrorMessage { get; set; }
        public bool IsDeleted { get; set; } = false;
        public int Progress { get; set; } = 0;
        public string? ProgressMessage { get; set; }
    }
}
