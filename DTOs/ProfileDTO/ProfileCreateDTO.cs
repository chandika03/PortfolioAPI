namespace portfolioAPI.DTOs.ProfileDTO
{
    public class ProfileCreateDTO
    {
        public int ProfileId { get; set; }

        public required string ProfileName { get; set; } 

        public required string Address { get; set; }

        public required string ProfileContactNumber { get; set; } 

        public string? Title { get; set; }

        public DateTime Dob { get; set; }

        public string? GithubLink { get; set; }

        public required string Email { get; set; } 
        public required string LinkedInLink { get; set; } 
    }
}
