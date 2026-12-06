namespace Scribo.Core.Dtos
{
    public record CourseSummaryDto
    {
        public string CourseName { get; init; } = string.Empty;
        public int Count { get; set; }
    }
}
