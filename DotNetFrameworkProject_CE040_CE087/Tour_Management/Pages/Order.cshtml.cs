using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class OrderModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrderModel> _logger;

        public OrderModel(IConfiguration configuration, ILogger<OrderModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [BindProperty] public string name { get; set; }
        [BindProperty] public string city { get; set; }
        [BindProperty] public string tour_name { get; set; }
        [BindProperty] public string number { get; set; }

        public void OnGet()
        {
        }

        // btn_click: inserts the booking (the mobile number is stored in booking.Email, as before).
        public async Task<IActionResult> OnPostAsync()
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            const string insertQuery = "insert into booking(TOUR_NAME,PLACE,Email,FirstName) values(@TOUR_NAME,@PLACE,@Email,@FirstName)";
            await using var com = new SqlCommand(insertQuery, conn);
            com.Parameters.AddWithValue("@TOUR_NAME", tour_name ?? string.Empty);
            com.Parameters.AddWithValue("@PLACE", city ?? string.Empty);
            com.Parameters.AddWithValue("@Email", number ?? string.Empty);
            com.Parameters.AddWithValue("@FirstName", name ?? string.Empty);

            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("A booking was registered.");
            return Redirect("/mybooking.aspx");
        }
    }
}
