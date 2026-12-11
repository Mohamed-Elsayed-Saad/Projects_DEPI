using AidAmena.BLL.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Hosting;

namespace AidAmena.BLL.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public (bool, string?, string?) Upload(IFormFile file, string folder,
            string[] allowedExtensions, long maxSizeInBytes)
        {
            if (file == null || file.Length == 0)
                return (false, "No file was selected.", null);

            if (file.Length > maxSizeInBytes)
                return (false, $"File size cannot exceed {maxSizeInBytes / (1024 * 1024)} MB.", null);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return (false, $"Allowed file types: {string.Join(", ", allowedExtensions)}", null);

            try
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads", folder);
                Directory.CreateDirectory(uploadsPath);

                // Random name: avoids duplicates and unsafe user-provided names
                var fileName = $"{Guid.NewGuid()}{extension}";
                var fullPath = Path.Combine(uploadsPath, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                return (true, null, $"/uploads/{folder}/{fileName}");
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }
    }
}
