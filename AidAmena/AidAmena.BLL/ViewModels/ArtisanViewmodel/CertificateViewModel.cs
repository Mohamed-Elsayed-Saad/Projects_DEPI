using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace AidAmena.BLL.ViewModels.ArtisanViewmodel
{
     public class CertificateViewModel
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string CertificateName { get; set; }

        public string? FileUrl { get; set; }

        public IFormFile? File { get; set; }

        public string? ArtisanId { get; set; }
    }
}
