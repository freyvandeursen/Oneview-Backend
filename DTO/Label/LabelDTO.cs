namespace DTO.Label
{
    public class LabelDTO
    {
        public required string CustomerId { get; set; }
        public required int ContextId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Value { get; set; }
    }
}