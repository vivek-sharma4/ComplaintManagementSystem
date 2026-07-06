using Microsoft.AspNetCore.Hosting;

namespace ComplaintManagementSystem.Services
{
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _environment;

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string?> UploadFileAsync(IFormFile file)
        {
            if (file == null ||
                file.Length == 0)
                return null;

            var allowed =
                new[]
                {".jpg", ".jpeg", ".png"
                };

            string extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowed.Contains(extension))
                return null;

            if (file.Length >
                5 * 1024 * 1024)
                return null;

            string uploadFolder =Path.Combine(_environment.WebRootPath, "uploads", "complaints");

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(
                    uploadFolder);

            string fileName = Guid.NewGuid() + extension;

            string filePath = Path.Combine(uploadFolder, fileName);

            using var stream =new FileStream(filePath, FileMode.Create);

            await file.CopyToAsync(stream);

            return "/uploads/complaints/" + fileName;
        }
    }
}