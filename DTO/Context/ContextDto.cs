namespace DTO.Context {

    public class ContextDto {
        public required string Name { get; set; }
        public string? ReferenceLink { get; set; }
        public required ContextTypeDto ContextType { get; set; }
        public List<ContextDataDto> ContextData { get; set; } = new();
        public required DateTime LastUpdated { get; set; }
        public required DateTime CreatedAt { get; set; }
    }
}
