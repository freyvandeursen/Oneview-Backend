
using DTO.Context;

namespace DataAccess.Mapper {

    internal static class ContextMapper {

        internal static ContextDto ToDto(this Model.Context context) {
            return context == null
                ? throw new ArgumentException(nameof(context))
                : new ContextDto {
                    Name = context.Name,
                    ReferenceLink = context.ReferenceLink,
                    CreatedAt = context.CreatedAt,
                    LastUpdated = context.LastUpdated,
                    ContextType = context.ContextType.ToDto(),
                    ContextData = context.ContextData.ToDtoList()
                };
        }

        internal static List<ContextDto> ToDtoList(this IEnumerable<Model.Context> contexts) {
            return contexts.Select(c => c.ToDto()).ToList();
        }
    }
}