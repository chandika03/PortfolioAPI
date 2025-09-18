using Microsoft.EntityFrameworkCore;
using portfolioAPI.Models;

namespace portfolioAPI.DTOs.PortfolioContextDTO
{
    public class PortfolioContextUpdateDTO
    {
        public virtual DbSet<Certificate> Certificate { get; set; }

        public virtual DbSet<Education> Education { get; set; }

        public virtual DbSet<Profile> Profile { get; set; }

        public virtual DbSet<Project> Project { get; set; }

        public virtual DbSet<Reference> Reference { get; set; }

        public virtual DbSet<Skill> Skill { get; set; }

        public virtual DbSet<WorkExperience> WorkExperiences { get; set; }
    }
}
