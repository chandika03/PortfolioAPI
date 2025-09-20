//using System.Security.Cryptography.Xml;
using portfolioAPI.Models;

namespace portfolioAPI.Repositories.SpecificRepositories.ReferenceSpecificRepositories
{
    public interface IReferenceSpecificRepositories
    {
        Task<Reference> GetReferenceName(string referenceName);
    }
}
