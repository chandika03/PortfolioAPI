using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portfolioAPI.DTOs.WorkExperienceDTO;
using portfolioAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace portfolioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkExperiencesController : ControllerBase
    {
        private readonly PortfolioContext _context;
        private readonly IMapper _mapper;

        public WorkExperiencesController(PortfolioContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper; 
        }

        // GET: api/WorkExperiences
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkExperienceReadDTO>>> GetWorkExperience()
        {
            var workExperience = await _context.WorkExperience.ToListAsync();
            var workExperienceReadDTO = _mapper.Map<List<WorkExperienceReadDTO>>(workExperience);
            //return await _context.WorkExperiences.ToListAsync();
            return Ok(workExperienceReadDTO);
        }

        // GET: api/WorkExperiences/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkExperienceReadDTO>> GetWorkExperience(int id)
        {
            var workExperience = await _context.WorkExperience.FindAsync(id);
            var workExperienceReadDTO = _mapper.Map<WorkExperienceReadDTO>(workExperience);

            if (workExperience == null)
            {
                return NotFound();
            }

            return Ok(workExperienceReadDTO);
        }

        // PUT: api/WorkExperiences/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkExperience(int id, WorkExperienceUpdateDTO workExperienceUpdateDTO)
        {
            var workExperience = _mapper.Map<Models.WorkExperience>(workExperienceUpdateDTO);
            if (id != workExperience.WorkExperienceId)
            {
                return BadRequest();
            }

            _context.Entry(workExperience).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkExperienceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(workExperienceUpdateDTO);
        }

        // POST: api/WorkExperiences
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<WorkExperienceCreateDTO>> PostWorkExperience(WorkExperienceCreateDTO workExperienceCreateDTO)
        {
            var workExperience = _mapper.Map<Models.WorkExperience>(workExperienceCreateDTO);
            _context.WorkExperience.Add(workExperience);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkExperience", new { id = workExperienceCreateDTO.WorkExperienceId }, workExperienceCreateDTO);
        }

        // DELETE: api/WorkExperiences/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkExperience(int id)
        {
            var workExperience = await _context.WorkExperience.FindAsync(id);
            if (workExperience == null)
            {
                return NotFound();
            }

            _context.WorkExperience.Remove(workExperience);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkExperienceExists(int id)
        {
            return _context.WorkExperience.Any(e => e.WorkExperienceId == id);
        }
    }
}
