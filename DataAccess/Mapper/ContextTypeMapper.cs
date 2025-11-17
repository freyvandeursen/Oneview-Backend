using DTO.Context;

namespace DataAccess.Mapper {

    internal static class ContextTypeMapper {
        internal static ContextTypeDto ToDto(this Model.ContextType contextType) {

            return contextType == null
                ? throw new ArgumentNullException(nameof(contextType))
                : new ContextTypeDto {
                    TypeName = contextType.TypeName,
                    Description = contextType.Description
                };
        }
    }
}