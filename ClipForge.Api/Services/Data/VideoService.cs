using ClipForge.Api.Context;
using ClipForge.Api.Models.Entites;
using Microsoft.EntityFrameworkCore;

namespace ClipForge.Api.Services.Data
{
    public class VideoService(ApplicationDbContext applicationDbContext) : IVideoService
    {
        public async Task<Video?> Get(Guid videoId)
        {
            return await applicationDbContext.Video.FindAsync(videoId);
        }
        public async Task<List<Video>> GetList(Guid videoId)
        {
            return await applicationDbContext.Video.ToListAsync();
        }
        public async Task<Video> Init(string fileName)
        {
            var video = new Video()
            {
                Id = new Guid(),
                Name = "test",

            };
            await applicationDbContext.Video.AddAsync(video);
            await applicationDbContext.SaveChangesAsync();
            return video;
        }
        public async Task<Video> UpdateVideoChunkDir(Video video, string updateVideoChunkDir)
        {
            video.ChunkDir = updateVideoChunkDir;
            applicationDbContext.Video.Update(video);
            await applicationDbContext.SaveChangesAsync();
            return video;
        }
        public async Task<Video> UpdateVideoStatusandMergedPath(Video video, string updateVideoStatus,string mergedPath)
        {
            video.Status = updateVideoStatus;
            video.MergedPath = mergedPath;
            applicationDbContext.Video.Update(video);
            await applicationDbContext.SaveChangesAsync();
            return video;
        }
    }
}
