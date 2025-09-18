using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using portfolioAPI.DTOs.CertificateDTO;
using portfolioAPI.DTOs.ProfileDTO;
using portfolioAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace portfolioAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CertificatesController : ControllerBase
    {
        private readonly PortfolioContext _context;
        private readonly IMapper _mapper;

        public CertificatesController(PortfolioContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/Certificates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CertificateReadDTO>>> GetCertificate()
        {
            var certificate = await _context.Certificate.ToListAsync();//fetching all data from database
            var certificateReadDTO = _mapper.Map<List<CertificateReadDTO>>(certificate);
            return Ok(certificateReadDTO);
            //return await _context.Certificate.ToListAsync();
        }

        // GET: api/Certificates/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CertificateReadDTO>> GetCertificate(int id)
        {
            var certificate = await _context.Certificate.FindAsync(id);
            var certificateReadDTO = _mapper.Map<CertificateReadDTO>(certificate);

            if (certificate == null)
            {
                return NotFound();
            }

            return Ok(certificateReadDTO);
        }

        // PUT: api/Certificates/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCertificate(int id, CertificateUpdateDTO certificateUpdateDTO)
        {
            var certificate = _mapper.Map<Models.Certificate>(certificateUpdateDTO);
            //var certificate = await _context.Certificate.FindAsync(id);
            if (id != certificate.CertificateId)
            {
                return BadRequest();
            }

            _context.Entry(certificate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CertificateExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return Ok(certificateUpdateDTO);
        }

        // POST: api/Certificates
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CertificateCreateDTO>> PostCertificate(CertificateCreateDTO certificateCreateDTO)
        {
            var certificate = _mapper.Map<Models.Certificate>(certificateCreateDTO);
            //var certificate = await _context.Certificate.FindAsync();
            _context.Certificate.Add(certificate);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCertificate", new { id = certificateCreateDTO.CertificateId }, certificateCreateDTO);
            //return Ok(certificateCreateDTO);
        }

        // DELETE: api/Certificates/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCertificate(int id)
        {
            var certificate = await _context.Certificate.FindAsync(id);
            if (certificate == null)
            {
                return NotFound();
            }

            _context.Certificate.Remove(certificate);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CertificateExists(int id)
        {
            return _context.Certificate.Any(e => e.CertificateId == id);
        }
    }
}
