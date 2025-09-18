namespace portfolioAPI.DTOs.EducationDTO
{
    public class EducationUpdateDTO
    {
        public int EducationId { get; set; }

        public required string InstututionName { get; set; } 

        public required string Degree { get; set; } 

        public DateTime StartingDate { get; set; }

        public DateTime? EndingDate { get; set; }

        public int ProfileId { get; set; }
    }
}
