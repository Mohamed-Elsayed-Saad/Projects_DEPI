using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace AidAmena.BLL.Interfaces
{
    public interface IFileService
    {
        // Returns (success, error message, relative url like /uploads/certificates/xxx.pdf)
        (bool, string?, string?) Upload(IFormFile file, string folder, string[] allowedExtensions, long maxSizeInBytes);

    }
}
