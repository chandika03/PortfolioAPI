namespace portfolioAPI.DTOs.ReferenceDTO
{
    public class ReferenceUpdateDTO
    {
        public int ReferenceId { get; set; }

        public required string ReferenceName { get; set; }

        public string? ReferenceDescription { get; set; }

        public string Email { get; set; } = null!;

        public required string ContactNumber { get; set; }

        public required string Position { get; set; }

        public int ProfileId { get; set; }
    }
}
