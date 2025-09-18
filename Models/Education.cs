using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace portfolioAPI.Models;

public class Education 
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int EducationId { get; set; }

    public required string InstututionName { get; set; }

    public required string Degree { get; set; }

    public DateTime StartingDate { get; set; }

    public DateTime? EndingDate { get; set; }
    
    public int ProfileId { get; set; }

    //public virtual Profile Profile { get; set; } = null!;
}
