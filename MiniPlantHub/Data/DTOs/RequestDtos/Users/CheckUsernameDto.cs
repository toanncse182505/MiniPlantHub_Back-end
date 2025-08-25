using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs;

    public class CheckUsernameDto
    {
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
    }
