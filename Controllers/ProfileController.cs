using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portfolioAPI.DTOs.ProfileDTO;
using portfolioAPI.Models;

namespace portfolioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly PortfolioContext _context;
        private readonly IMapper _mapper;
        public ProfileController(PortfolioContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Profiles
        [HttpGet]

        public async Task<ActionResult<IEnumerable<ProfileReadDTO>>> GetProfile()

        {
            var profile = await _context.Profile.ToListAsync();//fetching all data from database
            var profileReadDTO = _mapper.Map<List<ProfileReadDTO>>(profile);  
            return Ok(profileReadDTO);
        }

        // GET: api/Profiles/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProfileReadDTO>> GetProfile(int id)
        {
            var profile = await _context.Profile.FindAsync(id);
            var profileReadDTO = _mapper.Map<ProfileReadDTO>(profile);  

            if (profile == null)
            {
                return NotFound();
            }

            return Ok(profileReadDTO);
        }

        // PUT: api/Profiles/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProfile(int id, ProfileUpdateDTO profileUpdateDTO)
        {
            var profile = _mapper.Map<Models.Profile>(profileUpdateDTO);

            if (id != profile.ProfileId)
            {
                return BadRequest();
            }

            _context.Entry(profile).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProfileExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(profileUpdateDTO);
        }

        // POST: api/Profiles
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Models.Profile>> PostProfile(ProfileCreateDTO profileCreateDTO)
        {
            var profile = _mapper.Map<Models.Profile>(profileCreateDTO);
            _context.Profile.Add(profile);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (ProfileExists(profile.ProfileId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetProfile", new { id = profileCreateDTO.ProfileId }, profileCreateDTO);
            //return Ok(profileCreateDTO);
        }
        
        // DELETE: api/Profiles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfile(int id)
        {
            var profile = await _context.Profile.FindAsync(id);
            if (profile == null)
            {
                return NotFound();
            }

            _context.Profile.Remove(profile);
            //profile.IsDeleted = true;
            await _context.SaveChangesAsync();
            //await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProfileExists(int id)
        {
            return _context.Profile.Any(e => e.ProfileId == id);
        }
    }
}
