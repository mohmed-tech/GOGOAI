
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace FixoraBackend.Models
{
    public class WorkProofUploadRequest
    {
        [Required]
        public Guid OrderId { get; set; }

        [Required]
        public IFormFile File { get; set; }

        public string Description { get; set; }
    }
}
