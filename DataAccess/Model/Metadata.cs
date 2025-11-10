namespace DataAccess.Model {
    public class Metadata {
        public required string FileKey { get; set; }
        public long? Size { get; set; }
        public DateTime? LastModified { get; set; }
        public required string CustomerId { get; set; }

    }

}