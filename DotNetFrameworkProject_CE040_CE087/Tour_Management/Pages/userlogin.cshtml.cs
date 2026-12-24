using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class userloginModel : PageModel
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<userloginModel> _logger;

        public userloginModel(IConfiguration configuration, ILogger<userloginModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        [BindProperty]
        public string txtEmail { get; set; }

        // The password is bound for the request only and is never written back into the page.
        [BindProperty]
        public string txtPassword { get; set; }

        public string Message { get; private set; }

        public void OnGet()
        {
        }

        // Btn_Submit: checks the e-mail and password against the UserInfo table.
        public async Task<IActionResult> OnPostAsync()
        {
            var email = txtEmail ?? string.Empty;
            var typedPassword = txtPassword ?? string.Empty;

            string storedPassword;
            await using (var conn = new SqlConnection(Database.GetConnectionString(_configuration)))
            {
                await conn.OpenAsync();
                const string checkPasswordQuery = "select password from Userinfo where password=@password and email=@email";
                await using var passComm = new SqlCommand(checkPasswordQuery, conn);
                passComm.Parameters.Add("@password", SqlDbType.VarChar, 4000).Value = typedPassword;
                passComm.Parameters.Add("@email", SqlDbType.VarChar, 4000).Value = email;
                storedPassword = (await passComm.ExecuteScalarAsync())?.ToString() ?? "";
            }

            if (storedPassword == typedPassword)
            {
                return Redirect("/MainProfilePage.aspx");
            }

            _logger.LogInformation("User sign-in refused.");
            Message = "Password is not correct";
            return Page();
        }

        // Btn_reg: the Sign Up button.
        public IActionResult OnPostRegister()
        {
            return Redirect("/SignUpForm.aspx");
        }
    }
}
