using System.ComponentModel.DataAnnotations;

namespace MintaZh2.Domain
{
    public class Equipment
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Room { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}
