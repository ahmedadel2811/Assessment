using Assessment.DTOs;
using Assessment.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ItemsController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemDto>>> GetAll()
        {
            var items = await _context.Items.ToListAsync();
            var mapper = _mapper.Map<List<ItemDto>>(items);

            return Ok(mapper);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateItemDto dto)
        {
            var item = _mapper.Map<Item>(dto);
            _context.Items.Add(item);
            await _context.SaveChangesAsync();
            return Ok(_mapper.Map<ItemDto>(item));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateItemDto dto)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return NotFound();
            _mapper.Map(dto, item);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null) return NotFound();
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
