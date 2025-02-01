using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using Quantum.API.Models.Request;
using Quantum.API.Models.Response;
using Quantum.API.Service;
using Quantum.API.Service.I;

namespace Quantum.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserActivityController : ControllerBase
    {
        private readonly IUserActivityService _userActivityService;
        public UserActivityController(IUserActivityService userActivityService)
        {
            _userActivityService=userActivityService;
        }
        [HttpGet("GetAllUserActivity")]
        public async Task<ActionResult<IEnumerable<UserActivityResponce>>> GetAllUserActivity()
        {
            var users = await _userActivityService.GetAllUserActivity();
            return Ok(users);
        }
        [HttpGet("GetAllUserActivityWithPagination")]
        public async Task<ActionResult<PagedResult<UserActivityResponce>>> GetAllUserActivityWithPagination([FromQuery] PaginationParams queryParams)
        {
            var result = await _userActivityService.GetAllUserActivityWithPagination(
                queryParams.Search, queryParams.SortColumn, queryParams.SortOrder, queryParams.PageNumber, queryParams.PageSize
            );
            return Ok(result);
        }

        [HttpGet("GetAllUserActivityByUserId/{id}")]
        public async Task<ActionResult<IEnumerable<UserActivityResponce>>> GetAllUserActivityByUserId(int id)
        {
            var user = await _userActivityService.GetAllUserActivityByUserId(id);
            if (user == null)
            {
                return NotFound();
            }

            return Ok(user);
        }
        [HttpGet("ExportUserActivityToExcelClosedXML/{id}")]
        public async Task<IActionResult> ExportUserActivityToExcelClosedXML(int id)
        {
            var activities = await _userActivityService.GetAllUserActivityByUserId(id);
            if (activities == null || !activities.Any())
            {
                return NotFound("No activities found for the given user ID.");
            }

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("User Activities");
                // Adding Headers
                worksheet.Cell(1, 1).Value = "Username";
                worksheet.Cell(1, 2).Value = "Activity Name";
                worksheet.Cell(1, 3).Value = "Price For Activity";
                worksheet.Cell(1, 4).Value = "Booked At";

                // Populating Data
                int row = 2;
                foreach (var activity in activities)
                {
                    worksheet.Cell(row, 1).Value = activity.Username;
                    worksheet.Cell(row, 2).Value = activity.ActivityName;
                    worksheet.Cell(row, 3).Value = activity.PriceForActivity;
                    worksheet.Cell(row, 4).Value = activity.BookedAt;
                    row++;
                }

                // Auto-fit columns for better readability
                worksheet.Columns().AdjustToContents();

                // Save to MemoryStream
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Seek(0, SeekOrigin.Begin);
                    string fileName = $"UserActivities_{id}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        [HttpGet("ExportUserActivityToExcelEPPLUS/{id}")]
        public async Task<IActionResult> ExportUserActivityToExcelEPPLUS(int id)
        {
            var activities = await _userActivityService.GetAllUserActivityByUserId(id);
            if (activities == null || !activities.Any())
            {
                return NotFound("No activities found for the given user ID.");
            }

            // Set EPPlus license context
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            using (var package = new ExcelPackage())
            {
                // Create a new worksheet
                var worksheet = package.Workbook.Worksheets.Add("User Activities");

                // Adding Headers
                worksheet.Cells[1, 1].Value = "Username";
                worksheet.Cells[1, 2].Value = "Activity Name";
                worksheet.Cells[1, 3].Value = "Price For Activity";
                worksheet.Cells[1, 4].Value = "Booked At";

                // Populating Data
                int row = 2;
                foreach (var activity in activities)
                {
                    worksheet.Cells[row, 1].Value = activity.Username;
                    worksheet.Cells[row, 2].Value = activity.ActivityName;
                    worksheet.Cells[row, 3].Value = activity.PriceForActivity;
                    worksheet.Cells[row, 4].Value = activity.BookedAt.ToString("yyyy-MM-dd HH:mm:ss");
                    row++;
                }

                // Apply formatting (optional)
                worksheet.Cells[1, 1, 1, 4].Style.Font.Bold = true; // Header bold
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns(); // Autofit columns

                // Convert to MemoryStream
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                // Return the file
                string fileName = $"UserActivities_{id}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }
        }


    }
}
