using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class allbookingModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public allbookingModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<BookingRow> Bookings { get; } = new List<BookingRow>();

        public async Task OnGetAsync()
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("SELECT * FROM [booking]", conn);
            await using var reader = await com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Bookings.Add(new BookingRow
                {
                    TourId = Convert.ToString(reader["TOUR_ID"]),
                    TourName = Convert.ToString(reader["TOUR_NAME"]),
                    Place = Convert.ToString(reader["PLACE"]),
                    Email = Convert.ToString(reader["Email"]),
                    FirstName = Convert.ToString(reader["FirstName"])
                });
            }
        }

        public class BookingRow
        {
            public string TourId { get; set; }
            public string TourName { get; set; }
            public string Place { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
        }
    }
}
