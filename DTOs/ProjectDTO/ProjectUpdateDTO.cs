namespace portfolioAPI.DTOs.ProjectDTO
{
    public class ProjectUpdateDTO
    {
        public int ProjectId { get; set; }

        public required string ProjectName { get; set; }

        public string? ProjectDescription { get; set; }

        public string? GithubLink { get; set; }

        public int ProfileId { get; set; }
    }
}
