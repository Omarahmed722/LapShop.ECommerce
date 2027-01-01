using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace LapShop.APIControllor
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        Iitems items;
        public ItemsController(Iitems iitems)
        {
            items = iitems;
        }

        [HttpGet]
        public IActionResult GetAll() 
        {
            var item = items.GetALL();

            if (item == null)
            {
                return NotFound(new ApiResponse
                {
                    Data = null,
                    Errors = new[] { "Item not found" },
                    StatusCode = "404"
                });
            }
            return Ok(new ApiResponse
            {
                Data = item,
                Errors = null,
                StatusCode = "200"
            });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = items.GetById(id);

            if(item == null)
            {
                return NotFound(new ApiResponse {
                    Data = null,
                    Errors = new[] { "Item not found" },
                    StatusCode = "404"
                });
            }
            return Ok(new ApiResponse
            {
                Data = item,
                Errors = null,
                StatusCode = "200"
            });
        }
        //public IActionResult GetById2(int? id)
        //{
        //    ApiResponse response = new ApiResponse();
        //    response.Data = items.GetById(id);
        //    response.Errors = null;
        //    response.StatusCode = "200";
        //    return Ok(new object() { });
        //}
        

        [HttpGet("category/{categoryId}")]
        public IActionResult GetByCategory(int? categoryId)
        {
            var item = items.GetAllItemsData(categoryId);

            if (item == null)
            {
                return NotFound(new ApiResponse
                {
                    Data = null,
                    Errors = new[] { "Item not found" },
                    StatusCode = "404"
                });
            }
            return Ok(new ApiResponse
            {
                Data = item,
                Errors = null,
                StatusCode = "200"
            });
        }

        [HttpPost]
        public ApiResponse Post([FromBody] TbItem item)
        {
            try
            {
                items.Save(item);
                ApiResponse response = new ApiResponse();
                response.Data = "done";
                response.Errors = null;
                response.StatusCode = "200";
                return response;
            }
            catch (Exception ex)
            {
                items.Save(item);
                ApiResponse response = new ApiResponse();
                response.Data = null;
                response.Errors = ex.Message;
                response.StatusCode = "502";
                return response;
            }
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var item = items.Delete(id);

            if (item == null)
                return NotFound();

            return NoContent();
        }
    }
}
