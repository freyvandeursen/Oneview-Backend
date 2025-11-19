using DTO.Context;
using DTO.Label;

namespace DataAccess.Interface
{
    public interface IContextRepository
    {
        Task<List<ContextDto>> GetAllContextByCustomerIdAsync(string CustomerId);
        Task<List<LabelDTO>> GetAllLabelsByContextIdAsync(string contextId);
        Task<bool> AddLabelToContextAsync(string contextId, LabelDTO labelDto);
        Task<bool> RemoveLabelFromContextAsync(string contextId, LabelDTO labelDto);
    }
}