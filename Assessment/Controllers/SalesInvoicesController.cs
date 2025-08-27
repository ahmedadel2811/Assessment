using Assessment.DTOs;
using Assessment.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Assessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesInvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SalesInvoicesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSalesInvoiceDto dto)
        {
            var invoice = new SalesInvoice
            {
                CustomerId = dto.CustomerId,
                Paid = dto.Paid,
                Date = DateTime.Now,
                Details = new List<SalesInvoiceDetail>(),
                TotalPrice = 0
            };

            foreach (var detailDto in dto.Details)
            {
                var item = await _context.Items.FindAsync(detailDto.ItemId);
                if (item == null) return BadRequest($"Item not found: {detailDto.ItemId}");
                if (item.Balance < detailDto.Amount) return BadRequest($"Insufficient stock for item: {item.Name}");

                item.Balance -= detailDto.Amount;
                decimal profit = (detailDto.Price - item.CostPrice) * detailDto.Amount;

                invoice.TotalPrice += detailDto.Price * detailDto.Amount;

                invoice.Details.Add(new SalesInvoiceDetail
                {
                    ItemId = detailDto.ItemId,
                    Amount = detailDto.Amount,
                    Price = detailDto.Price,
                    Profit = profit
                });
            }

            _context.SalesInvoices.Add(invoice);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
