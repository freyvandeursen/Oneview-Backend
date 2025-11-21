using DataAccess.Context;
using DataAccess.Interface;
using DataAccess.Mapper;
using DTO.Context;
using DTO.Label;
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
            _logger.LogInformation("Finding context for customer {customerId}", customerId);

            var customer = await _db.Customers
                .FirstOrDefaultAsync(c => c.CustomerId.ToUpper().Equals(customerId.ToUpper()));

            if (customer == null) {
                _logger.LogInformation("Customer: {customerId} not found", customerId);
                return new List<ContextDto>();
            }

            var contexts = await _db.Context
                .Where(cx => cx.CustomerId == customer.Id)
                .Include(cx => cx.ContextType)
                .Include(cx => cx.ContextData)
                    .ThenInclude(cd => cd.ContextDataType)
                .ToListAsync();

            _logger.LogInformation(contexts[0].Id.ToString());

            return contexts.ToDtoList();
        }

        public Task<bool> AddLabelToContextAsync(string contextId, LabelDTO labelDto) {
            throw new NotImplementedException();
        }

        public Task<List<LabelDTO>> GetAllLabelsByContextIdAsync(string contextId) {
            throw new NotImplementedException();
        }

        public Task<bool> RemoveLabelFromContextAsync(string contextId, LabelDTO labelDto) {
            throw new NotImplementedException();
        }
    }
}
