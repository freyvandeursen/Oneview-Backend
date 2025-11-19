using DTO.Label;

namespace BusinessLogic.Interface
{
    public interface ILabelService
    {
        Task<bool> CreateNewLabelAsync(LabelDTO labelDto);
        Task<bool> DeleteLabelAsync(LabelDTO labelDto);
        Task<bool> UpdateLabelAsync(LabelDTO originalLabel, LabelDTO newLabel);
        Task<bool> RemoveLabelRelationAsync(LabelDTO labelDto, int contextId);
        Task<bool> AddLabelRelationAsync(LabelDTO labelDto, int contextId);
        Task<List<LabelDTO>> GetAllLabelsByContextIdAsync(int contextId);
        Task<List<LabelDTO>> GetAllLabelsByCustomerIdAsync(string customerId);
        Task<bool> AddLabelToCustomerAsync(LabelDTO label, string customerId);
        Task<bool> RemoveLabelFromCustomerAsync(LabelDTO label, string customerId);
    }
}