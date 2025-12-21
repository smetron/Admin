using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class Logs
    {
        [Key]
        public string Id { get; set; } = new Guid().ToString();
        public required string UserId { get; set; }
        public string? Name { get; set; }
        public required string Message { get; set; }
        public int Type { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
    }
}
