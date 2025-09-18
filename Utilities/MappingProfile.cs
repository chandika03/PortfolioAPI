using AutoMapper;
using portfolioAPI.DTOs.CertificateDTO;
using portfolioAPI.DTOs.EducationDTO;
using portfolioAPI.DTOs.ProfileDTO;
using portfolioAPI.DTOs.ProjectDTO;
using portfolioAPI.DTOs.ReferenceDTO;
using portfolioAPI.DTOs.SkillDTO;
using portfolioAPI.DTOs.WorkExperienceDTO;
using portfolioAPI.Models;
namespace portfolioAPI.Utilities
{
    public class MappingProfile : AutoMapper.Profile
    {
         public MappingProfile()
        {
            //Profile Mapping
            CreateMap<ProfileCreateDTO, Models.Profile>();
            CreateMap<Models.Profile, ProfileReadDTO>();
            CreateMap<Models.Profile, ProfileUpdateDTO>();
            CreateMap<ProfileUpdateDTO, Models.Profile>();
            //Certificate Mapping
            CreateMap<CertificateCreateDTO, Certificate>();
            CreateMap<Certificate, CertificateReadDTO>();
            CreateMap<Certificate, CertificateUpdateDTO>();
            CreateMap<CertificateUpdateDTO, Certificate>();
            //Education Mapping
            CreateMap<EducationCreateDTO, Education>();
            CreateMap<Education, EducationReadDTO>();
            CreateMap<Education, EducationUpdateDTO>();
            CreateMap<EducationUpdateDTO, Education>();
            //Project Mapping
            CreateMap<ProjectCreateDTO, Project>();
            CreateMap<Project, ProjectReadDTO>();
            CreateMap<Project, ProjectUpdateDTO>();
            CreateMap<ProjectUpdateDTO, Project>();
            //Reference Mapping
            CreateMap<ReferenceCreateDTO, Reference>();
            CreateMap<Reference, ReferenceReadDTO>();
            CreateMap<Reference, ReferenceUpdateDTO>();
            CreateMap<ReferenceUpdateDTO, Reference>();
            //Skill Mapping
            CreateMap<SkillCreateDTO, Skill>();
            CreateMap<Skill, SkillReadDTO>();
            CreateMap<Skill, SkillUpdateDTO>();
            CreateMap<SkillUpdateDTO, Skill>();
            //WorkExperience Mapping
            CreateMap<WorkExperienceCreateDTO, WorkExperience>();
            CreateMap<WorkExperience, WorkExperienceReadDTO>();
            CreateMap<WorkExperience, WorkExperienceUpdateDTO>();
            CreateMap<WorkExperienceUpdateDTO, WorkExperience>();

        }

    }
}
