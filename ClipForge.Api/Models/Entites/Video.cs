namespace ClipForge.Api.Models.Entites
{
    public class Video
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ChunkDir { get; set; } = string.Empty;
        public string MergedPath { get; set; } = string.Empty;
        public string Status { get; set; } = "Uploading";

    }
}
