using canteenSYS.DTOS.WalletDTOs;

using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace canteenSYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {
        private readonly IWalletRepo _walletRepo;
        private readonly ICustomerRepo _customerRepo;

        public WalletController(IWalletRepo walletRepo, ICustomerRepo customerRepo)
        {
            _walletRepo = walletRepo;
            _customerRepo = customerRepo;
        }

    
        [HttpPost]
        public async Task<IActionResult> CreateWallet([FromBody] WalletCreateDto dto)
        {
            var customer = await _customerRepo.GetById(dto.CustomerId);
            if (customer == null) return NotFound("Customer not found");

            if (customer.Wallet != null)
                return BadRequest("Wallet already exists for this customer");

            var wallet = new Wallet
            {
                Balance = 0,
                IsActive = true,
                Customer = customer
            };

            await _walletRepo.Add(wallet);
            await _walletRepo.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWalletById), new { id = wallet.Id }, wallet);
        }

    
        [HttpGet]
        public async Task<IActionResult> GetWallets()
        {
            var wallets = await _walletRepo.GetWallets();

            var res = wallets
                .OrderByDescending(w => w.Balance)
                .Select(w => new
                {
                    w.Id,
                    CustomerName = w.Customer.FullName,
                    w.Balance,
                    w.IsActive
                });

            return Ok(res);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWalletById(int id)
        {
            var wallet = await _walletRepo.GetWallet(id);
            if (wallet == null) return NotFound();

            var res = new
            {
                wallet.Id,
                CustomerName = wallet.Customer.FullName,
                wallet.Balance,
                wallet.IsActive
            };

            return Ok(res);
        }

        
        [HttpPut("{customerId}/top-up")]
        public async Task<IActionResult> TopUpWallet(int customerId, [FromBody] WalletTopUpDto dto)
        {
            var wallet = await _walletRepo.GetWalletByCustomerId(customerId);
            if (wallet == null) return NotFound();

            if (!wallet.IsActive)
                return BadRequest("Wallet is not active");

            
            decimal maxBalance = 1000;
            if (wallet.Balance + dto.Amount > maxBalance)
                return BadRequest($"Cannot top-up beyond {maxBalance}");

            wallet.Balance += dto.Amount;
            wallet.LastTopUp = DateTime.UtcNow;

            await _walletRepo.Update(wallet);
            await _walletRepo.SaveChangesAsync();

            return Ok(new
            { 
            wallet.Id ,
            wallet.Balance,
            wallet.IsActive,
            wallet.LastTopUp
            }


                );
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWalletStatus(int id, [FromBody] WalletUpdateDto dto)
        {
            var wallet = await _walletRepo.GetById(id);
            if (wallet == null) return NotFound();

            wallet.IsActive = dto.IsActive;

            await _walletRepo.Update(wallet);
            await _walletRepo.SaveChangesAsync();

            return Ok(wallet);
        }

      
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWallet(int id)
        {
            var wallet = await _walletRepo.GetById(id);
            if (wallet == null) return NotFound();

            if (wallet.Balance > 0)
                return BadRequest("Cannot delete wallet with balance");

            await _walletRepo.Delete(wallet);
            await _walletRepo.SaveChangesAsync();

            return Ok();
        }
    }
}