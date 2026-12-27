using BL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Recipes.Entities;

namespace Recipes.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly RecipeBL _recipeBL = new RecipeBL();

        [HttpGet]
        public ActionResult<List<Recipe>> GetAll()
        {
            return Ok(_recipeBL.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Recipe> GetById(int id)
        {
            var recipe = _recipeBL.GetById(id);
            if (recipe == null)
                return NotFound();
            return Ok(recipe);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Recipe recipe)
        {
            _recipeBL.AddNew(recipe);
            return Ok(recipe);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _recipeBL.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
