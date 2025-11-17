using DataAccess.Model;
using DTO.Context;

internal static class ContextDataTypeMapper {
    internal static ContextDataTypeDto ToDto(this ContextDataType dataType) {

        return dataType == null
            ? throw new ArgumentNullException(nameof(dataType))
            : new ContextDataTypeDto {
                Name = dataType.Name,
                Description = dataType.Description
            };
    }
}