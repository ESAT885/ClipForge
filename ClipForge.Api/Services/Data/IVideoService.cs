using ClipForge.Api.Models.Entites;

namespace ClipForge.Api.Services.Data
{
    public interface IVideoService
    {
        public Task<List<Video>> GetList(Guid videoId);
        public Task<Video> Init(string fileName);
        public Task<Video> Get(Guid videoId);
        public Task<Video> UpdateVideoStatusandMergedPath(Video video, string updateVideoStatus, string mergedPath);
    }
}
