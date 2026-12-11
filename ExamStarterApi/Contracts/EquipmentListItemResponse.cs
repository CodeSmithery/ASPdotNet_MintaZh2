using System.ComponentModel.DataAnnotations;

namespace MintaZh2.DTOs
{
    public class EquipmentListItemResponse
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Room { get; set; }
    }
}
