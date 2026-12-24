using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class SignUpFormModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<SignUpFormModel> _logger;

        public SignUpFormModel(IConfiguration configuration, ILogger<SignUpFormModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [BindProperty] public string email { get; set; }
        [BindProperty] public string fname { get; set; }
        [BindProperty] public string lname { get; set; }
        [BindProperty] public string gender { get; set; }

        // The passwords are bound for the request only and are never written back into the page.
        [BindProperty] public string password1 { get; set; }
        [BindProperty] public string password2 { get; set; }

        [BindProperty] public string dob { get; set; }
        [BindProperty] public string street { get; set; }
        [BindProperty] public string city { get; set; }
        [BindProperty] public string state { get; set; }

        public void OnGet()
        {
        }

        // Register_Click: inserts the new user into UserInfo.
        public async Task<IActionResult> OnPostAsync()
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            const string insertQuery = "insert into UserInfo(Email,FirstName,LastName,Gender,Password,dob,Street,City,State) values(@email,@FirstName,@LastName,@Gender,@Password,@dob,@Street,@City,@State)";
            await using var com = new SqlCommand(insertQuery, conn);
            com.Parameters.AddWithValue("@Email", email ?? string.Empty);
            com.Parameters.AddWithValue("@FirstName", fname ?? string.Empty);
            com.Parameters.AddWithValue("@LastName", lname ?? string.Empty);
            com.Parameters.AddWithValue("@Gender", gender ?? string.Empty);
            com.Parameters.AddWithValue("@Password", password1 ?? string.Empty);
            com.Parameters.AddWithValue("@dob", dob ?? string.Empty);
            com.Parameters.AddWithValue("@Street", street ?? string.Empty);
            com.Parameters.AddWithValue("@City", city ?? string.Empty);
            com.Parameters.AddWithValue("@State", state ?? string.Empty);

            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("A user was registered.");
            return Redirect("/userlogin.aspx");
        }
    }
}
