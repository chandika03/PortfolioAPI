namespace portfolioAPI.DTOs.SkillDTO
{
    public class SkillUpdateDTO
    {
        public int SkillId { get; set; }

        public required string SkillName { get; set; }

        public string? SkillDescription { get; set; }

        public int ProfileId { get; set; }

    }
}
