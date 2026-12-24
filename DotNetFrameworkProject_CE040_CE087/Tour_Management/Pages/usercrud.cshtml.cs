using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class usercrudModel : PageModel
    {
        private const string SelectCommand =
            "Select top (select COUNT(*) from UserInfo) * From UserInfo\r\nEXCEPT\r\nSelect top ((select COUNT(*) from UserInfo)-(1)) * From UserInfo";

        private readonly IConfiguration _configuration;
        private readonly ILogger<usercrudModel> _logger;

        public usercrudModel(IConfiguration configuration, ILogger<usercrudModel> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public string[] Columns { get; } = { "Email", "FirstName", "LastName", "Gender", "Password", "City" };

        public List<UserRow> Users { get; } = new List<UserRow>();

        /// <summary>The Email of the row shown in edit mode, if any.</summary>
        public string EditEmail { get; private set; }

        public string SortColumn { get; private set; }

        public bool SortDescending { get; private set; }

        // SelectCommand of the old SqlDataSource; sort sorts a column like the GridView's AllowSorting header links.
        public async Task OnGetAsync(string editEmail, string sort, bool desc)
        {
            EditEmail = editEmail;
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand(SelectCommand, conn);
            await using var reader = await com.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Users.Add(new UserRow
                {
                    Email = Convert.ToString(reader["Email"]),
                    FirstName = Convert.ToString(reader["FirstName"]),
                    LastName = Convert.ToString(reader["LastName"]),
                    Gender = Convert.ToString(reader["Gender"]),
                    Password = Convert.ToString(reader["Password"]),
                    City = Convert.ToString(reader["City"])
                });
            }

            if (sort != null && Array.IndexOf(Columns, sort) >= 0)
            {
                SortColumn = sort;
                SortDescending = desc;
                Func<UserRow, string> key = sort switch
                {
                    "Email" => u => u.Email,
                    "FirstName" => u => u.FirstName,
                    "LastName" => u => u.LastName,
                    "Gender" => u => u.Gender,
                    "Password" => u => u.Password,
                    _ => u => u.City
                };
                var sorted = (desc ? Users.OrderByDescending(key, StringComparer.OrdinalIgnoreCase) : Users.OrderBy(key, StringComparer.OrdinalIgnoreCase)).ToList();
                Users.Clear();
                Users.AddRange(sorted);
            }
        }

        // UpdateCommand of the old SqlDataSource.
        public async Task<IActionResult> OnPostUpdateAsync(string Email, string FirstName, string LastName, string Gender, string Password, string City)
        {
            await using var conn = new SqlConnection(Database.GetConnectionString(_configuration));
            await conn.OpenAsync();
            await using var com = new SqlCommand("UPDATE [UserInfo] Set [Email]=@Email,[FirstName]=@FirstName,[LastName]=@LastName,[Gender]=@Gender,[Password]=@Password,[City]=@City Where [Email]=@Email", conn);
            com.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
            com.Parameters.AddWithValue("@FirstName", (object)FirstName ?? DBNull.Value);
            com.Parameters.AddWithValue("@LastName", (object)LastName ?? DBNull.Value);
            com.Parameters.AddWithValue("@Gender", (object)Gender ?? DBNull.Value);
            com.Parameters.AddWithValue("@Password", (object)Password ?? DBNull.Value);
            com.Parameters.AddWithValue("@City", (object)City ?? DBNull.Value);
            await com.ExecuteNonQueryAsync();
            _logger.LogInformation("A user profile was updated.");
            return RedirectToPage();
        }

        public class UserRow
        {
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Gender { get; set; }
            public string Password { get; set; }
            public string City { get; set; }
        }
    }
}
