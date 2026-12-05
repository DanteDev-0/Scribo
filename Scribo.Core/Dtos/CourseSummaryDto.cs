using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scribo.Core.Dtos
{
    public record CourseSummaryDto
    {
        public string CourseName { get; init; } = string.Empty;
        public int Count { get; set; }
    }
}
