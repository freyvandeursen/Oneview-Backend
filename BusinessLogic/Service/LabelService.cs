using BusinessLogic.Interface;
using DataAccess.Interface;
using DTO.Label;

namespace BusinessLogic.Service
{
    public class LabelService : ILabelService
    {
        private readonly ILabelRepository _labelRepository;

        public LabelService(ILabelRepository labelRepository)
        {
            _labelRepository = labelRepository;
        }

        public Task<List<LabelDTO>> GetAllLabelsByContextIdAsync(int contextId)
        {
            return _labelRepository.GetAllLabelsByContextId(contextId);
        }

        public Task<List<LabelDTO>> GetAllLabelsByCustomerIdAsync(string customerId)
        {
            return _labelRepository.GetAllLabelsByCustomerId(customerId);
        }

        public Task<bool> CreateNewLabelAsync(LabelDTO labelDTO)
        {
            return _labelRepository.CreateNewLabelAsync(labelDTO);
        }

        public Task<bool> DeleteLabelAsync(LabelDTO labelDTO)
        {
            return _labelRepository.DeleteLabelAsync(labelDTO);
        }

        public Task<bool> UpdateLabelAsync(LabelDTO originalLabel, LabelDTO newLabel)
        {
            return _labelRepository.UpdateLabelAsync(originalLabel, newLabel);
        }

        public Task<bool> RemoveLabelRelationAsync(LabelDTO labelDTO, int contextId)
        {
            return _labelRepository.RemoveLabelRelationAsync(labelDTO, contextId);
        }

        public Task<bool> AddLabelRelationAsync(LabelDTO labelDTO, int contextId)
        {
            return _labelRepository.AddLabelRelationAsync(labelDTO, contextId);
        }

        public Task<bool> AddLabelToCustomerAsync(LabelDTO labelDTO, string customerId)
        {
            return _labelRepository.AddLabelToCustomerAsync(labelDTO, customerId);
        }

        public Task<bool> RemoveLabelFromCustomerAsync(LabelDTO labelDTO, string customerId)
        {
            return _labelRepository.RemoveLabelFromCustomerAsync(labelDTO, customerId);
        }
    }
}
