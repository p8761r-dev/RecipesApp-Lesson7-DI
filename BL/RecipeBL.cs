using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Recipes.Entities;

namespace BL
{
    public class RecipeBL : IRecipeBL
    {
        private readonly IRecipeDAL _recipeDal;

        public RecipeBL(IRecipeDAL recipeDAL)
        {
            _recipeDal = recipeDAL;
        }

        public List<Recipe> GetAll() => _recipeDal.GetAll();

        public void AddNew(Recipe newRecipe) => _recipeDal.AddNew(newRecipe);

        public Recipe? GetById(int id) => _recipeDal.GetById(id);

        public bool Update(Recipe recipe) => _recipeDal.Update(recipe);

        public bool Delete(int id) => _recipeDal.Delete(id);
    }
}
