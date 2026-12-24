using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class mybookingModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<mybookingModel> _logger;

        public mybookingModel(IConfiguration configuration, ILogger<mybookingModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public List<BookingRow> Bookings { get; } = new List<BookingRow>();

        public async Task OnGetAsync()
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("SELECT [TOUR_NAME], [TOUR_ID] FROM [booking]", conn);
            await using var reader = await com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Bookings.Add(new BookingRow
                {
                    TourName = Convert.ToString(reader["TOUR_NAME"]),
                    TourId = Convert.ToString(reader["TOUR_ID"])
                });
            }
        }

        // The GridView's Delete command.
        public async Task<IActionResult> OnPostDeleteAsync(int TOUR_ID)
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("Delete from [booking] Where [TOUR_ID]=@TOUR_ID", conn);
            com.Parameters.AddWithValue("@TOUR_ID", TOUR_ID);
            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("Booking {TourId} was deleted.", TOUR_ID);
            return RedirectToPage();
        }

        public class BookingRow
        {
            public string TourName { get; set; }
            public string TourId { get; set; }
        }
    }
}
