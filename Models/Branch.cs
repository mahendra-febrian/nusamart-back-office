namespace NusaMartBackOfice.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string City { get; set; }

        public string DisplayName => Id == 0 ? Name : $"{Code} - {Name}";
    }
}