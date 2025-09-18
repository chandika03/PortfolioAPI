using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portfolioAPI.DTOs.EducationDTO;
using portfolioAPI.Models;

namespace portfolioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationsController : ControllerBase
    {
        private readonly PortfolioContext _context;
        private readonly IMapper _mapper;

        public EducationsController(PortfolioContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Educations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EducationReadDTO>>> GetEducation()
        {
            //return await _context.Education.ToListAsync();
            var education = await _context.Education.ToListAsync();
            var educationReadDTO = _mapper.Map<List<EducationReadDTO>>(education);
            return Ok(educationReadDTO);
        }

        // GET: api/Educations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EducationReadDTO>> GetEducation(int id)
        {
            var education = await _context.Education.FindAsync(id);
            var educationReadDTO = _mapper.Map<EducationReadDTO>(education);

            if (education == null)
            {
                return NotFound();
            }

            //return education;
            return Ok(educationReadDTO);
        }

        // PUT: api/Educations/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEducation(int id, EducationUpdateDTO educationUpdateDTO)
        {
            //var education = await _context.Education.FindAsync(id);
            var education = _mapper.Map<Models.Education>(educationUpdateDTO);
            if (id != education.EducationId)
            {
                return BadRequest();
            }

            _context.Entry(education).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EducationExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            //return NoContent();
            return Ok(educationUpdateDTO);
        }

        // POST: api/Educations
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Education>> PostEducation(EducationCreateDTO educationCreateDTO)
        {
            var education = _mapper.Map<Models.Education>(educationCreateDTO);
            //var education = await _context.Education.FindAsync();
            _context.Education.Add(education);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEducation", new { id = educationCreateDTO.EducationId }, educationCreateDTO);
            //return Ok(educationCreateDTO);
        }

        // DELETE: api/Educations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEducation(int id)
        {
            var education = await _context.Education.FindAsync(id);
            if (education == null)
            {
                return NotFound();
            }

            _context.Education.Remove(education);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EducationExists(int id)
        {
            return _context.Education.Any(e => e.EducationId == id);
        }
    }
}
