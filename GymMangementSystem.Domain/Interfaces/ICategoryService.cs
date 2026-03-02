using GymMangementSystem.Domain.Common;

namespace GymMangementSystem.Domain.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryViewModel>> GetAllCategoriesAsync();
}
