using BL;
using Microsoft.AspNetCore.Mvc;
using Recipes.Entities;

namespace Recipes.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipeBL _recipeBL;

        public RecipesController(IRecipeBL recipeBL)
        {
            _recipeBL = recipeBL;
        }

        [HttpGet]
        public ActionResult<List<Recipe>> GetAll() => Ok(_recipeBL.GetAll());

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
            if (recipe == null)
                return BadRequest("נתוני מתכון לא תקינים.");

            _recipeBL.AddNew(recipe);
            return CreatedAtAction(nameof(GetById), new {id = recipe.Id}, recipe);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _recipeBL.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromBody] Recipe updateRecipe)
        {
            if (updateRecipe == null || updateRecipe.Id <= 0)
                return BadRequest("נתוני מתכון או מזהה לא תקינים.");

            var isUpdated = _recipeBL.Update(updateRecipe);
            if (!isUpdated)
                return NotFound($"לא נמצא מתכון עם מזהה {updateRecipe.Id}.");

            return NoContent();
        }
    }
}
