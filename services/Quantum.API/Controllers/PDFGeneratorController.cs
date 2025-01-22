using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Quantum.API.Models.Response;
using Quantum.API.Service.I;

namespace Quantum.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PDFGeneratorController : ControllerBase
    {
        private readonly IActivityService _activityService;
        public PDFGeneratorController(IActivityService activityService)
        {
            _activityService = activityService;
        }

        [HttpGet("ExportActivitiesToPdf")]
        public async Task<IActionResult> ExportActivitiesToPdf()
        {
            var activities = await _activityService.GetAllActivity();

            if (activities == null || !activities.Any())
            {
                return NotFound("No activities available to export.");
            }

            // Generate HTML for the PDF
            var htmlContent = GenerateActivityHtml(activities);

            // Generate PDF using IronPDF
            var renderer = new IronPdf.ChromePdfRenderer();
            var pdfDocument = renderer.RenderHtmlAsPdf(htmlContent);

            // Set file name
            var pdfFileName = $"Activities_{DateTime.Now:yyyyMMddHHmmss}.pdf";

            // Return the PDF as a file
            return File(pdfDocument.BinaryData, "application/pdf", pdfFileName);
        }

        // Helper Method to Generate HTML
        private string GenerateActivityHtml(IEnumerable<ActivityResponce> activities)
        {
            var html = @"
    <html>
        <head>
            <style>
                table {
                    width: 100%;
                    border-collapse: collapse;
                }
                th, td {
                    border: 1px solid black;
                    padding: 8px;
                    text-align: left;
                }
                th {
                    background-color: #f2f2f2;
                }
                h2 {
                    text-align: center;
                }
            </style>
        </head>
        <body>
            <h2>Activity List</h2>
            <table>
                <thead>
                    <tr>
                        <th>ID</th>
                        <th>Name</th>
                        <th>Price</th>
                        <th>Created By</th>
                    </tr>
                </thead>
                <tbody>";

            foreach (var activity in activities)
            {
                html += $@"
                    <tr>
                        <td>{activity.ActivityID}</td>
                        <td>{activity.ActivityName}</td>
                        <td>{activity.PriceForActivity}</td>
                    </tr>";
            }

            html += @"
                </tbody>
            </table>
        </body>
    </html>";

            return html;
        }
    }
}
