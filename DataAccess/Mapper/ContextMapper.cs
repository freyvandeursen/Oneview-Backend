using DTO.Context;

namespace DataAccess.Mapper
{
    internal static class ContextMapper
    {
        internal static DTOContext ToDto(this Model.Context context)
        {
            return context == null
                ? throw new ArgumentException(nameof(context))
                : new DTOContext
                {
                    Name = context.Name,
                    ReferenceLink = context.ReferenceLink,
                    CreatedAt = context.CreatedAt,
                    LastUpdated = context.LastUpdated,
                    ContextType = context.ContextType.ToDto(),
                    ContextData = context.ContextData.ToDtoList(),
                    CustomerId = context.CustomerId
                };
        }

        internal static List<DTOContext> ToDtoList(this IEnumerable<Model.Context> contexts)
        {
            return contexts.Select(c => c.ToDto()).ToList();
        }
    }
}
