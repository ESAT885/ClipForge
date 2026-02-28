using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClipForge.Api.Background
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideosController : ControllerBase
    {
        [HttpGet]
        public IActionResult Videos()
        {
            return Ok("Hello World");
        }
        [HttpPost("init")]
        public async Task<IActionResult> Init([FromQuery] string fileName)
        {
            return Ok($"Hello World {fileName}");
        }
        [DisableRequestSizeLimit]
        [HttpPost("chunk")]
        public async Task<IActionResult> UploadChunk(
            [FromForm] Guid videoId,
            [FromForm] int index,
            [FromForm] IFormFile file)
        {
            return Ok("chunk yüklendi");
        }
        [HttpPost("complete")]
        public async Task<IActionResult> Complete(Guid videoId)
        {
           return Ok("video tamamlandı");

        }

    }
}
