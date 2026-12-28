using Recipes.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public interface IRecipeBL
    {
        List<Recipe> GetAll();
        void AddNew(Recipe newRecipe);
        Recipe? GetById(int id);
        
        bool Update(Recipe updatedRecipe);
        bool Delete(int id);
    }
}
