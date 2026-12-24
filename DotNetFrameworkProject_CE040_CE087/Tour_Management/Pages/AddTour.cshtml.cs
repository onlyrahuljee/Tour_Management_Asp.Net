using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class AddTourModel : PageModel
    {
        // Same expression as the old RegularExpressionValidator on tour_info.
        private static readonly Regex TourInfoPattern = new Regex(@"^[\s\S]{0,250}$", RegexOptions.Compiled);

        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AddTourModel> _logger;

        public AddTourModel(IConfiguration configuration, IWebHostEnvironment environment, ILogger<AddTourModel> logger)
        {
            _configuration = configuration;
            _environment = environment;
            _logger = logger;
        }

        [BindProperty] public string tour_name { get; set; }
        [BindProperty] public string place { get; set; }
        [BindProperty] public string days { get; set; }
        [BindProperty] public string locations { get; set; }
        [BindProperty] public string price { get; set; }
        [BindProperty] public string tour_info { get; set; }

        // The uploaded picture (the old FileUpload1 control).
        [BindProperty] public IFormFile FileUpload1 { get; set; }

        public string Message { get; private set; }

        public bool TourInfoTooLong { get; private set; }

        public void OnGet()
        {
        }

        // Register_Click: saves the picture under wwwroot/Tour_pics and inserts the tour.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!TourInfoPattern.IsMatch(tour_info ?? string.Empty))
            {
                TourInfoTooLong = true;
                return Page();
            }

            string picName = null;
            if (FileUpload1 != null && FileUpload1.Length > 0)
            {
                picName = Path.GetFileName(FileUpload1.FileName);
                var picFolder = Path.Combine(_environment.WebRootPath, "Tour_pics");
                Directory.CreateDirectory(picFolder);
                await using var stream = new FileStream(Path.Combine(picFolder, picName), FileMode.Create);
                await FileUpload1.CopyToAsync(stream);
            }

            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            const string insertQuery = "insert into Tour(TOUR_NAME,PLACE,DAYS,PRICE,LOCATIONS,TOUR_INFO,pic) values(@TOUR_NAME,@PLACE,@DAYS,@PRICE,@LOCATIONS,@TOUR_INFO,@pic)";
            await using var com = new SqlCommand(insertQuery, conn);

            com.Parameters.AddWithValue("@TOUR_NAME", tour_name ?? string.Empty);
            com.Parameters.AddWithValue("@PLACE", place ?? string.Empty);
            com.Parameters.AddWithValue("@DAYS", days ?? string.Empty);
            com.Parameters.AddWithValue("@PRICE", price ?? string.Empty);
            com.Parameters.AddWithValue("@LOCATIONS", locations ?? string.Empty);
            com.Parameters.AddWithValue("@TOUR_INFO", tour_info ?? string.Empty);
            com.Parameters.AddWithValue("@pic", (object)picName ?? DBNull.Value);

            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("A tour was added.");

            Message = "ADD  Successful";
            return Page();
        }
    }
}
