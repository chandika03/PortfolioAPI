using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace portfolioAPI.Models;

public class Profile
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)] //to hide from api and user - only in the database
    public int ProfileId { get; set; }

    public required string ProfileName { get; set; }

    public required string Address { get; set; }

    public required string ProfileContactNumber { get; set; } //! is used to denote that given is required but will be made on code logic by developer

    public string? Title { get; set; } //optional ho vaney ? use hunxa

    public DateTime Dob { get; set; }

    public string? GithubLink { get; set; }

    public required string Email { get; set; } 

    public required string LinkedInLink { get; set; } 

    //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public bool IsDeleted { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]

    public DateTime CreatedDate { get; set; }
    
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public Guid RowStamp { get; set; }

    //public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();

    //public virtual ICollection<Education> Educations { get; set; } = new List<Education>();

    //public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    //public virtual ICollection<Reference> References { get; set; } = new List<Reference>();

    //public virtual ICollection<Skill> Skills { get; set; } = new List<Skill>();

    //public virtual ICollection<WorkExperience> WorkExperiences { get; set; } = new List<WorkExperience>();
}
