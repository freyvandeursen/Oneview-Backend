using DTO.Label;

namespace DataAccess.Interface
{
    public interface ILabelRepository
    {
        Task<bool> CreateNewLabelAsync(LabelDTO labelDto);
        Task<bool> DeleteLabelAsync(LabelDTO labelDto);
        Task<bool> UpdateLabelAsync(LabelDTO originalLabel, LabelDTO newLabel);
        Task<bool> AddLabelRelationAsync(LabelDTO labelDto, int contextId);
        Task<bool> RemoveLabelRelationAsync(LabelDTO labelDto, int contextId);
        Task<List<LabelDTO>> GetAllLabelsByContextId(int contextId);
        Task<List<LabelDTO>> GetAllLabelsByCustomerId(string customerId);
        Task<bool> AddLabelToCustomerAsync(LabelDTO labelDto, string customerId);
        Task<bool> RemoveLabelFromCustomerAsync(LabelDTO labelDto, string customerId);
    }
}