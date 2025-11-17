using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Mapper;
using DTO.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DataAccess.Repository {
    internal class ContextRepository : IContextRepository {

        private readonly Database _db;
        private readonly ILogger<ContextRepository> _logger;

        public ContextRepository(Database db, ILogger<ContextRepository> logger) {
            _db = db;
            _logger = logger;
        }

        public async Task<List<ContextDto>> GetAllContextByCustomerIdAsync(string customerId) {

            _logger.LogInformation($"Finding context for customer {customerId}");

            var contexts = await _db.Customers
                .Where(c => c.CustomerId.ToUpper().Trim() == customerId.ToUpper().Trim())
                .SelectMany(c => c.Contexts) // flatten to contexts
                .Include(cx => cx.ContextType)
                .Include(cx => cx.ContextData)
                    .ThenInclude(cd => cd.ContextDataType)
                .ToListAsync();

            if (!contexts.Any()) {
                _logger.LogInformation("Customer or contexts not found");
                return new List<ContextDto>();
            }

            return contexts.ToDtoList();
        }
    }
}