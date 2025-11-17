using DataAccess.Model;
using DTO.Context;

internal static class ContextDataMapper {
    internal static ContextDataDto ToDto(this ContextData data) {

        return data == null
            ? throw new ArgumentNullException(nameof(data))
            : new ContextDataDto {
                KeyName = data.KeyName,
                Value = data.Value,
                ContextDataType = data.ContextDataType.ToDto()!
            };
    }

    internal static List<ContextDataDto> ToDtoList(this IEnumerable<ContextData> dataList) {
        return dataList?.Select(d => d.ToDto()).ToList() ?? new List<ContextDataDto>();
    }
}
