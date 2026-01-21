using SoftLanding.Models;
using System.ComponentModel.DataAnnotations;

namespace SoftLanding.Areas.AdminPanel.ViewModels
{
    public class UpdateTeamVM
    {
        public IFormFile? Photo { get; set; }
        public string? Image { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        public int ProfessionID { get; set; }
        public List<Profession>? professions { get; set; }  
    }
}
