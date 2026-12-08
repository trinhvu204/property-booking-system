using DAWeb_DBS.Models;

namespace DAWeb_DBS.Repositories
{
    public interface IPropertyRepository
    {
        Task<List<Property>> GetAllPropertiesAsync();
        Task<Property> GetPropertyByIdAsync(int id);
        Task AddPropertyAsync(Property property);
        Task UpdatePropertyAsync(Property property);
        Task DeletePropertyAsync(int id);
        Task<bool> PropertyExistsAsync(int id);
        Task<IEnumerable<Category>> GetCategoriesAsync();
    }
}
