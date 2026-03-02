using GymManagementSysytem.InfraStructure.UOW;
using GymMangementSystem.Domain.Common;
using GymMangementSystem.Domain.Interfaces;

namespace GymMangementSystem.Domain.Services;

public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
{
    public async Task<IEnumerable<CategoryViewModel>> GetAllCategoriesAsync()
    {
        var categories = await unitOfWork.Categories.GetAllAsync();
        return categories.Select(c => new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name
        });
    }
}
