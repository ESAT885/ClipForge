using AutoMapper;
using ClipForge.Api.Context;
using ClipForge.Api.Models.Entites;
using Microsoft.AspNetCore.StaticFiles;

namespace ClipForge.Api.Services.File
{
    public class VideoFileService(IWebHostEnvironment _env) : IVideoFileService
    {
        public string FileInit(string fileName,Guid fileguidId)
        {
            if (string.IsNullOrEmpty(fileName))
                throw new Exception("Dosya adı boş olamaz");

            string storedFilefileName = SetFileName(fileguidId,fileName);
            var chunkDir = Path.Combine(
                _env.ContentRootPath,
                "storage",
                "chunks",
                storedFilefileName
            );
            Directory.CreateDirectory(chunkDir);
            return chunkDir;
        }
        public async Task UploadChunk(Video video, int index, IFormFile file)
        {
           
            string storedFilefileName = SetFileName(video.Id, video?.Name ?? "");
            var chunkDir = Path.Combine(
                _env.ContentRootPath,
                "storage",
                "chunks",
                storedFilefileName
            );

            if (!Directory.Exists(chunkDir))
                throw new Exception("Upload init edilmemiş");

            var chunkPath = Path.Combine(chunkDir, $"{index}.part");

            await using var fs = new FileStream(chunkPath, FileMode.Create);
            await file.CopyToAsync(fs);
        }
        public async Task<string> CompleteMergeChunks(Video video)
        {
            
            string storedFilefileName = SetFileName(video.Id, video?.Name ?? "");

            var chunkDir = Path.Combine(_env.ContentRootPath, "storage", "chunks", storedFilefileName);

            if (!Directory.Exists(chunkDir))
                throw new Exception("Chunk klasörü yok");

            // ------------------------------------------------
            // 1️⃣ MERGE MP4 (kilit-safe, stream copy)
            // ------------------------------------------------
            var uploadDir = Path.Combine(
                _env.ContentRootPath,
                "storage",
                "uploads"
            );
            Directory.CreateDirectory(uploadDir);

            if (video == null || video?.Name == null)
                throw new Exception("Dosya bulunamadı");

            var mergedPath = Path.Combine(uploadDir, storedFilefileName);

            // Eğer daha önce complete çağrıldıysa
            if (System.IO.File.Exists(mergedPath))
                throw new Exception("Video zaten birleştirilmiş");

            var chunks = Directory.GetFiles(chunkDir)
                .OrderBy(f => int.Parse(Path.GetFileNameWithoutExtension(f)));

            await using (var output = new FileStream(
                mergedPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 1024 * 1024,
                useAsync: true))
            {
                foreach (var chunk in chunks)
                {
                    await using var input = new FileStream(
                        chunk,
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.Read,
                        bufferSize: 1024 * 1024,
                        useAsync: true
                    );

                    await input.CopyToAsync(output);
                }
            } // 🔥 burada dosya tamamen serbest
       
            
            DeleteChunks(chunkDir);
            return mergedPath;


        }
        private string SetFileName(Guid guid, string fileName)
        {
            return guid.ToString() + "_" + fileName;
        }
        private void DeleteChunks(string chunkDir)
        {
            if (!Directory.Exists(chunkDir))
                return;

            try
            {
                var files = Directory.GetFiles(chunkDir);

                foreach (var file in files)
                {
                    System.IO.File.Delete(file);
                }

                Directory.Delete(chunkDir);
            }
            catch (Exception ex)
            {
                // Logla ama sistemi durdurma
                Console.WriteLine($"Chunk silme hatası: {ex.Message}");
            }
        }
    }
}
