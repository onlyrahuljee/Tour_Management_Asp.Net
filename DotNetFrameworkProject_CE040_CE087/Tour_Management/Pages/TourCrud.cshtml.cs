using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class TourCrudModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<TourCrudModel> _logger;

        public TourCrudModel(IConfiguration configuration, ILogger<TourCrudModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public List<TourRow> Tours { get; } = new List<TourRow>();

        /// <summary>The TOUR_ID of the row shown in edit mode, if any.</summary>
        public string EditId { get; private set; }

        // SelectCommand: SELECT * FROM [Tour]; editId puts one row in edit mode (the GridView's Edit command).
        public async Task OnGetAsync(string editId)
        {
            EditId = editId;
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("SELECT * FROM [Tour]", conn);
            await using var reader = await com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Tours.Add(new TourRow
                {
                    TourId = Convert.ToString(reader["TOUR_ID"]),
                    TourName = Convert.ToString(reader["TOUR_NAME"]),
                    Place = Convert.ToString(reader["PLACE"]),
                    Days = Convert.ToString(reader["DAYS"]),
                    Price = Convert.ToString(reader["PRICE"]),
                    Locations = Convert.ToString(reader["LOCATIONS"]),
                    TourInfo = Convert.ToString(reader["TOUR_INFO"]),
                    Pic = Convert.ToString(reader["pic"])
                });
            }
        }

        // UpdateCommand of the old SqlDataSource.
        public async Task<IActionResult> OnPostUpdateAsync(string TOUR_ID, string TOUR_NAME, string PLACE, string DAYS, string PRICE, string LOCATIONS, string TOUR_INFO)
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("UPDATE [Tour] Set [TOUR_NAME]=@TOUR_NAME,[PLACE]=@PLACE,[DAYS]=@DAYS,[PRICE]=@PRICE,[LOCATIONS]=@LOCATIONS,[TOUR_INFO]=@TOUR_INFO Where [TOUR_ID]=@TOUR_ID", conn);
            com.Parameters.AddWithValue("@TOUR_NAME", (object)TOUR_NAME ?? DBNull.Value);
            com.Parameters.AddWithValue("@PLACE", (object)PLACE ?? DBNull.Value);
            com.Parameters.AddWithValue("@DAYS", (object)DAYS ?? DBNull.Value);
            com.Parameters.AddWithValue("@PRICE", (object)PRICE ?? DBNull.Value);
            com.Parameters.AddWithValue("@LOCATIONS", (object)LOCATIONS ?? DBNull.Value);
            com.Parameters.AddWithValue("@TOUR_INFO", (object)TOUR_INFO ?? DBNull.Value);
            com.Parameters.AddWithValue("@TOUR_ID", (object)TOUR_ID ?? DBNull.Value);
            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("Tour {TourId} was updated.", TOUR_ID);
            return RedirectToPage();
        }

        // DeleteCommand of the old SqlDataSource.
        public async Task<IActionResult> OnPostDeleteAsync(string TOUR_ID)
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("Delete from [Tour] Where [TOUR_ID]=@TOUR_ID", conn);
            com.Parameters.AddWithValue("@TOUR_ID", (object)TOUR_ID ?? DBNull.Value);
            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("Tour {TourId} was deleted.", TOUR_ID);
            return RedirectToPage();
        }

        public class TourRow
        {
            public string TourId { get; set; }
            public string TourName { get; set; }
            public string Place { get; set; }
            public string Days { get; set; }
            public string Price { get; set; }
            public string Locations { get; set; }
            public string TourInfo { get; set; }
            public string Pic { get; set; }
        }
    }
}
