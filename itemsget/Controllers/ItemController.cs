    using Microsoft.AspNetCore.Mvc;
    using System.Collections.Generic;
    using itemsget.Models;
namespace itemsget.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private static List<Item> items = new List<Item>
            {
     new Item{Id=1,Name="Iphone12promax",price=35000},
     new Item{Id=2,Name="Iphone12pro",price=30000},
     new Item{Id=3,Name="Iphone13mini",price=50000},
     new Item{Id=4,Name="IphoneSe2020",price=25000},
            };
        [HttpGet]   
        public ActionResult<List<Item>> GetAllitems()
        {
            return Ok(items);
        }
        [HttpPost]
        public ActionResult<Item> AddItem(Item item)
        {
            items.Add(item);
            return Ok(item);
        }
        [HttpPut("{id}")]
        public ActionResult<Item> UpdateItem(int id, Item Updateditem)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null)
            {
                return NotFound();
            }
            else
            {
                item.Name = Updateditem.Name;
                item.price = Updateditem.price;
                return Ok(item);
            }

        }

        public ActionResult<Item> DeleteItem(int id)
        {
             var item=items.FirstOrDefault(x => x.Id == id);
            if (item==null)
            {
                return NotFound("item not found");
            }

            else
            {
                items.Remove(item);
            }
            return Ok("item deleted successfully");
        }
    }
}
