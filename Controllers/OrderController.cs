using canteenSYS.DTOS.OrderDTOs;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace canteenSYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepo _orderRepo;
        private readonly ICustomerRepo _customerRepo;

        public OrderController(IOrderRepo orderRepo, ICustomerRepo customerRepo)
        {
            _orderRepo = orderRepo;
            _customerRepo = customerRepo;
        }

    
        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderCreateDto dto)
        {
            var customer = await _customerRepo.GetCustomer(dto.CustomerId);
            if (customer == null) return NotFound("Customer not found");
            if (customer.Wallet.Balance > dto.TotalAmount)
                return BadRequest("Insufficient wallet balance");

            var order = new Order
            {
                Customer = customer,
                Status = "Pending",
                TotalAmount = dto.TotalAmount
            };

            customer.Wallet.Balance += dto.TotalAmount;

            await _orderRepo.Add(order);
            await _orderRepo.SaveChangesAsync();

            return Ok(order);
        }

      
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _orderRepo.GetOrders();

            var res = orders
                .GroupBy(o => o.Id)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                });

            return Ok(res);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderRepo.GetOrder(id);
            if (order == null) return NotFound();

            var res = new
            {
                order.Id,
                order.Status,
                order.TotalAmount,
                CustomerName = order.Customer.Email,
                Items = order.OrderMenuItems.Select(i => new { i.MenuItemId, i.MenuItem.Name, i.Quantity })
            };

            return Ok(res);
        }

   
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatusUpdateDto dto)
        {
            var order = await _orderRepo.GetById(id);
            if (order == null) return NotFound();


            var allowed = new[] { "Pending" };
            if (!allowed.Contains(dto.Status))
                return BadRequest("Invalid status");

            order.Status = dto.Status;
            await _orderRepo.Update(order);
            await _orderRepo.SaveChangesAsync();

            return Ok(order);
        }

   
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _orderRepo.GetOrder(id);
            if (order == null) return NotFound();

            if (order.Status != "Pending")
                return BadRequest("Only pending orders can be deleted");


            order.Customer.Wallet.Balance -= order.TotalAmount;

            await _orderRepo.Delete(order);
            //await _orderRepo.SaveChangesAsync();

            return Ok();
        }
    }
}