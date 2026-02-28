using ClipForge.Api.Services.Data;
using ClipForge.Api.Services.File;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClipForge.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideosController(IVideoService videoService, IVideoFileService videoFileService ) : ControllerBase
    {
        [HttpPost("init")]
        public async Task<IActionResult> Init([FromQuery] string fileName)
        {
            var video=await videoService.Init(fileName);
            if(video==null)
            {
                return BadRequest("Failed to initialize video.");
            }
            var fileinit=videoFileService.FileInit(fileName,video.Id);
            return Ok(fileinit);
        }
        [DisableRequestSizeLimit]
        [HttpPost("chunk")]
        public async Task<IActionResult> UploadChunk(
          [FromForm] Guid videoId,
          [FromForm] int index,
          [FromForm] IFormFile file)
        {
            var video = await videoService.Get(videoId);
            await videoFileService.UploadChunk(video, index, file);
            return Ok("Chunk Yüklendi");
        }
        [HttpPost("complete")]
        public async Task<IActionResult> Complete(Guid videoId)
        {
            var video = await videoService.Get(videoId);
            if (video == null)
            {
                return NotFound("Video not found.");
            }
          var mergedPath=  await videoFileService.CompleteMergeChunks(video);
            await videoService.UpdateVideoStatusandMergedPath(video, "Complete",mergedPath);
            return Ok("Yüklendi");
        }
    }
}
