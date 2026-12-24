using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class DisplayToursModel : PageModel
    {
        private readonly IConfiguration _configuration;

        public DisplayToursModel(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public List<TourRow> Tours { get; } = new List<TourRow>();

        public async Task OnGetAsync()
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("SELECT [TOUR_NAME], [pic], [PRICE], [DAYS], [LOCATIONS], [TOUR_ID] FROM [Tour]", conn);
            await using var reader = await com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Tours.Add(new TourRow
                {
                    TourName = Convert.ToString(reader["TOUR_NAME"]),
                    Pic = Convert.ToString(reader["pic"]),
                    Price = Convert.ToString(reader["PRICE"]),
                    Days = Convert.ToString(reader["DAYS"]),
                    Locations = Convert.ToString(reader["LOCATIONS"]),
                    TourId = Convert.ToString(reader["TOUR_ID"])
                });
            }
        }

        public class TourRow
        {
            public string TourName { get; set; }
            public string Pic { get; set; }
            public string Price { get; set; }
            public string Days { get; set; }
            public string Locations { get; set; }
            public string TourId { get; set; }
        }
    }
}
