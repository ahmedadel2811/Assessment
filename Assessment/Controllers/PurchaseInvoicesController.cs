using Assessment.DTOs;
using Assessment.Models;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace Assessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseInvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PurchaseInvoicesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreatePurchaseInvoiceDto dto)
        {
            var invoice = new PurchaseInvoice
            {
                VendorId = dto.VendorId,
                Paid = dto.Paid,
                Date = DateTime.Now,
                Details = new List<PurchaseInvoiceDetail>(),
                TotalPrice = 0
            };

            foreach (var detailDto in dto.Details)
            {
                var item = await _context.Items.FindAsync(detailDto.ItemId);
                if (item == null) return BadRequest($"Item not found: {detailDto.ItemId}");

                item.Balance += detailDto.Amount;
                invoice.TotalPrice += detailDto.Price * detailDto.Amount;

                invoice.Details.Add(new PurchaseInvoiceDetail
                {
                    ItemId = detailDto.ItemId,
                    Amount = detailDto.Amount,
                    Price = detailDto.Price
                });
            }

            _context.PurchaseInvoices.Add(invoice);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
