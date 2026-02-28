using ClipForge.Api.Models.Entites;

namespace ClipForge.Api.Services.File
{
    public interface IVideoFileService
    {
        public string FileInit(string fileName, Guid fileguidId);
        public Task UploadChunk(Video video, int index, IFormFile file);
        public Task<string> CompleteMergeChunks(Video video);
    }
}
