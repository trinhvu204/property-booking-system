using DAWeb_DBS.Models;
using Microsoft.EntityFrameworkCore;

namespace DAWeb_DBS.Repositories
{
    public class EFPropertyRepository : IPropertyRepository
    {
        private readonly ApplicationDbContext _context;

        public EFPropertyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetAllPropertiesAsync()
        {
            var properties = await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.Images)
                .ToListAsync();

            foreach (var property in properties)
            {
                if (string.IsNullOrEmpty(property.ImageUrl))
                {
                    property.ImageUrl = "/Images/default-property.jpg";
                }
            }

            return properties;
        }

        public async Task<Property> GetPropertyByIdAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddPropertyAsync(Property property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePropertyAsync(Property property)
        {
            property.UpdatedDate = DateTime.Now;
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePropertyAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property != null)
            {
                _context.Properties.Remove(property);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> PropertyExistsAsync(int id)
        {
            return await _context.Properties.AnyAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }
    }
}
