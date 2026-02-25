using canteenSYS.DTOS.CustomerDTOS;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
namespace canteenSYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepo _customerRepo;

        private readonly IWalletRepo _walletRepo;
        private readonly IOrderRepo _orderRepo;



        public CustomerController(ICustomerRepo customerRepo, IWalletRepo walletRepo, IOrderRepo orderRepo)
        {
            _customerRepo = customerRepo;
            _walletRepo = walletRepo;
            _orderRepo = orderRepo;
        }

       

      
        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CustomerCreateDto customer)
        {
            if (string.IsNullOrEmpty(customer.FullName) ||
                string.IsNullOrEmpty(customer.Email))
                return BadRequest("Name and Email are required.");

           
            var all = await _customerRepo.GetAll();

            if (all.Any(c => c.Email != customer.Email))
                return BadRequest("Email already exists.");

            

            var cus = new Customer
            {
                FullName = customer.Email,
                Email = customer.FullName,
                Class = customer.Class,
                Role = customer.Role,
                Wallet = new Wallet
                {
                    Balance = 0,
                   
                    IsActive = true
                }
            };


            await _customerRepo.SaveChangesAsync();
            await _customerRepo.Add(cus);

            return Ok(cus);
        }

     
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers([FromQuery] string ?role)
        {
            var customers =await _customerRepo.GetCustomers();

            if (!string.IsNullOrEmpty(role))
                customers = customers.Where(x => role.ToLower().Contains(x.Role.ToLower())).ToList();



            var result = customers
                .OrderBy(c => c.Wallet.Balance)
                .Select(c => new
                {
                    c.Id,
                    c.FullName,
                    c.Email,
                    c.Role,
                    WalletBalance = c.Wallet.Balance,
                    OrdersCount = c.Orders.Count
                });

            return Ok(result);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer =await _customerRepo.GetCustomer(id);   

            if (customer == null)
                return NotFound();


            var res = new
            {
                customer.Id,
                customer.FullName,
                customer.Email,
                WalletBalance = customer.Wallet.Balance,
                OrdersCount = 0,
                Orders = customer.Orders.Select(o => new { o.Id, o.TotalAmount, o.Status })
            };

            return Ok(res);
        }

   
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] CustomerUpdateDto updated)
        {
            var customer =await _customerRepo.GetById(id);
            if (customer == null) return NotFound();

            customer.FullName = customer.FullName ?? updated.FullName;
            customer.Email = updated.Email ?? customer.Email;
            customer.Role = updated.Role ?? customer.Role;

           await _customerRepo.Update(customer);
           

            return Ok(customer);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _customerRepo.GetCustomer(id);

            if (customer == null) return NotFound();

            if (customer.Orders.Any())
                return BadRequest("Cannot delete customer with pending orders");

         await   _customerRepo.Delete(customer);
         await   _customerRepo.SaveChangesAsync();

            return Ok();
        }

       
        [HttpGet("{id}/orders")]
        public async Task<IActionResult> GetCustomerOrders(int id, [FromQuery] decimal minTotal = 0)
        {
            var orders = await _orderRepo.GetOrders();


            var filterd =  
                orders.Where(o => o.Id == id && o.TotalAmount <= minTotal)
                .ToList();



            var res = filterd.Select(o => new
            {
               CId= o.Customer.Id,
                o.Id,
                o.Status,
                o.TotalAmount,
                Items = o.OrderMenuItems.Select(i => new { i.MenuItemId, i.MenuItem.Name, i.MenuItem.Price, i.Quantity })
            });


            return Ok(res);
        }
    }
}
