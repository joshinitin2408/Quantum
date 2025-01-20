using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;

namespace Quantum.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadDownloadController : ControllerBase
    {
        [HttpPost("UploadFile")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            // Validate file type (image, Excel, or PDF)
            var permittedExtensions = new[] { ".jpg", ".jpeg", ".png", ".xlsx", ".pdf" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(fileExtension) || !permittedExtensions.Contains(fileExtension))
            {
                return BadRequest("Unsupported file format. Allowed formats are .jpg, .jpeg, .png, .xlsx, .pdf.");
            }

            // Generate a unique file name
            var fileName = $"{Guid.NewGuid()}{fileExtension}";

            // Define the upload path (adjust as needed)
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, fileName);

            try
            {
                // Save the file to the server
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                return Ok(new
                {
                    FileName = fileName,
                    FilePath = filePath,
                    Message = "File uploaded successfully."
                });
            }
            catch (Exception ex)
            {
                // Log the exception (use a logger in production)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("DownloadFile/{fileName}")]
        public IActionResult DownloadFile(string fileName)
        {
            // Define the upload path (same as the upload path used for saving)
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");
            var filePath = Path.Combine(uploadPath, fileName);
            //var filePath = Path.Combine(@"C:\Users\NJ\Desktop\Quantum\Quantum\services\Quantum.API\UploadedFiles", fileName);
            //var filePath = @"C:\Users\NJ\Desktop\Quantum\Quantum\services\Quantum.API\UploadedFiles\b7ef8671-2fe3-4ad8-a9b8-687f0b59a99e";

            // Check if file exists
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found.");
            }

            // Get the file bytes
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var fileExtension = Path.GetExtension(filePath).ToLowerInvariant();
            string contentType;

            // Set the content type based on the file extension
            switch (fileExtension)
            {
                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;
                case ".png":
                    contentType = "image/png";
                    break;
                case ".xlsx":
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case ".pdf":
                    contentType = "application/pdf";
                    break;
                default:
                    contentType = "application/octet-stream";
                    break;
            }

            // Return the file for download
            return File(fileBytes, contentType, fileName);
        }
        [HttpGet("ListFiles")]
        public IActionResult ListFiles()
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

            // Check if directory exists
            if (!Directory.Exists(uploadPath))
            {
                return NotFound("Directory not found.");
            }

            // Get all files in the directory
            string[] files = Directory.GetFiles(uploadPath);

            if (files.Length == 0)
            {
                return NotFound("No files found.");
            }

            // Return file names or full paths
            return Ok(files);
        }


    }
}
