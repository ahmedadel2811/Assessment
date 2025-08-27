using Assessment.DTOs;
using Assessment.Models;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorsController : ControllerBase
    {


        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public VendorsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize]

        public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll()
        {

            var Vendors = await _context.Vendors.ToListAsync();
            var mapper = _mapper.Map<List<VendorDto>>(Vendors);
            return Ok(mapper);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateVendorDto dto)
        {
            var vendor = _mapper.Map<Vendor>(dto);
            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();
            return Ok(_mapper.Map<VendorDto>(vendor));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateVendorDto dto)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null) return NotFound();
            _mapper.Map(dto, vendor);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var vendor = await _context.Vendors.FindAsync(id);
            if (vendor == null) return NotFound();
            _context.Vendors.Remove(vendor);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
