using System.ComponentModel.DataAnnotations;

namespace Admin.Models
{
    public class Entries
    {
        [Key]
        public string Id { get; set; } = new Guid().ToString();
        public required string UserId { get; set; }
        public required string Name { get; set; }
        public required string Value { get; set; }
        public string? Description { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime Updated { get; set; } = DateTime.UtcNow;
    }
}
