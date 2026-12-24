using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tour_Management.Pages
{
    public class AdminLogin2Model : PageModel
    {
        [BindProperty]
        public string name { get; set; }

        // The password is bound for the request only and is never written back into the page.
        [BindProperty]
        public string password { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Same comparison as the Web Forms page; the page sets no cookie or session.
            if (password == "admin" && name == "admin@gmail.com")
            {
                return Redirect("/AdminProfile.aspx");
            }

            return Page();
        }
    }
}
