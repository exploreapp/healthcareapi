using HealthCare.Models;
using HealthCare.Models.Context;
using Microsoft.EntityFrameworkCore;


namespace HealthCare.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly ApplicationDbContext _context;

        public PropertyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<PropertyView>> GetPropertiesAsync(
        int? departmentId = 0,       // optional
        string search = "",             // optional
        string sortColumn = "",
        string sortDirection = "",
        int pageNumber = 1,
        int pageSize = 20)
        {

            var query = _context.PropertyViews.AsQueryable();

            // --- Optional Department filter ---
            if (departmentId.HasValue && departmentId.Value != 0)
                query = query.Where(p => p.DepartmentId == departmentId.Value);

            // --- Optional search filter ---
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.OrgEduNameEn!.Contains(search) || p.OrgEduNameKh!.Contains(search) || p.Address!.Contains(search));

            // --- Validate sort column ---
            var propertyNames = typeof(PropertyView).GetProperties()
                                                   .Select(p => p.Name)
                                                   .ToList();
            if (!propertyNames.Contains(sortColumn, StringComparer.OrdinalIgnoreCase))
                sortColumn = ""; // fallback default

            string orderByString = $"{sortColumn} {sortDirection}";
            query = query.ApplyOrder(orderByString);

 
            // --- Get total count before pagination ---
            var totalCount = await query.CountAsync();

            // --- Apply pagination ---
            var items = await query.Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync();

            return new PagedResult<PropertyView>
            {
                TotalCount = totalCount,
                Items = items
            };
        }

        
    }
}

