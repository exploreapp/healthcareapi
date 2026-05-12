using System;
using HealthCare.Models;

namespace HealthCare.Services
{
    public interface IPropertyService
    {
        Task<PagedResult<PropertyView>> GetPropertiesAsync(
        int? departmentId = 0,       // optional
        string search = "",             // optional
        string sortColumn = "",
        string sortDirection = "",
        int pageNumber = 1,
        int pageSize = 20);
    }
}

