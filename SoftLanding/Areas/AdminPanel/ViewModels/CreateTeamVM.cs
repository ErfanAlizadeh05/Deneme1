using SoftLanding.Models;

namespace SoftLanding.Areas.AdminPanel.ViewModels
{
    public class CreateTeamVM
    {
        public IFormFile? Photo { get; set; }
        public string Name { get; set; }
        public string Descriptiom { get; set; }
        public int? ProfessionID { get; set; }
        public List<Profession>? professions { get; set; }
    }
}
