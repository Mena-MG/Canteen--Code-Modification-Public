using canteenSYS.DTOS.MenuItemDTOs;
using canteenSYS.Models;
using canteenSYS.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace canteenSYS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMenuItemRepo _menuItemRepo;

        public MenuItemsController(IMenuItemRepo menuItemRepo)
        {
            _menuItemRepo = menuItemRepo;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMenuItem([FromBody] MenuItemCreateDto dto)
        {
            var all = await _menuItemRepo.GetAll();
            var exists = all.Any(x=> x.Name ==  dto.Name);
            if (exists) return BadRequest("Menu item name already exists");

            var item = new MenuItem
            {
                Name = dto.Name,
                Price = dto.Price,
                IsAvailable = dto.IsAvailable
            };

            await _menuItemRepo.Add(item);
            await _menuItemRepo.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMenuItemById), new { id = item.Id }, item);
        }

     
        [HttpGet]
        public async Task<IActionResult> GetMenuItems()
        {
            var items = await _menuItemRepo.GetMenuItems();

            var res = items.Select(i => new
            {
                i.Id,
                i.Name,
                i.Price,
                i.IsAvailable,
                OrderCount = i.OrderMenuItems.Count
            });

            return Ok(res);
        }

       
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMenuItemById(int id)
        {
            var item = await _menuItemRepo.GetMenuItem(id);
            if (item == null) return NotFound();

            var res = new
            {
                item.Id,
                item.Name,
                item.Price,
                item.IsAvailable,
                UsageCount = item.OrderMenuItems.Count
            };

            return Ok(res);
        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, [FromBody] MenuItemUpdateDto dto)
        {
            var item = await _menuItemRepo.GetById(id);
            if (item == null) return NotFound();

            item.Name = dto.Name ?? item.Name;
            item.Price = dto.Price ?? item.Price;
            item.IsAvailable = dto.IsAvailable;

            await _menuItemRepo.Update(item);
            await _menuItemRepo.SaveChangesAsync();

            return Ok(item);
        }

     
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            var item = await _menuItemRepo.GetMenuItem(id);
            if (item == null) return NotFound();

            if (item.OrderMenuItems.Any(oi => oi.Order.Status == "Pending"))
                return BadRequest("Cannot delete menu item used in pending orders");

            await _menuItemRepo.Delete(item);
            await _menuItemRepo.SaveChangesAsync();

            return Ok();
        }
    }
}