using Microsoft.EntityFrameworkCore;
using portfolioAPI.Models;
using System.Threading.Tasks;

namespace portfolioAPI.Repositories.SpecificRepositories.ReferenceSpecificRepositories
{
    public class ReferenceSpecificRepositories: IReferenceSpecificRepositories
    {
        private readonly PortfolioContext _context;
        public ReferenceSpecificRepositories(PortfolioContext context)
        {
            _context = context;
        }
        public async Task<Reference> GetReferenceName(string referenceName)
        {
            //return await _context
            return await _context.Reference.Where(reference => reference.ReferenceName == referenceName).FirstOrDefaultAsync();

        }
    }
}
