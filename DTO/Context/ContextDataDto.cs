namespace DTO.Context {
    public class ContextDataDto {
        public required string KeyName { get; set; }
        public string? Value { get; set; }
        public required ContextDataTypeDto ContextDataType { get; set; }
    }
}