namespace SoftLanding.Models
{
    public class Team:BaseEntity
    {
        public string Image { get; set; }
        public string Name { get; set; }
        public string Descriptiom { get; set; }
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; }


    }
}
