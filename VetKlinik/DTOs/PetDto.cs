namespace VetKlinik.DTOs
{
    public class PetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string? Breed { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Yas { get; set; } = string.Empty;   // "3 yaş 2 ay"
        public decimal Weight { get; set; }
        public string? PhotoUrl { get; set; }
    }
}
