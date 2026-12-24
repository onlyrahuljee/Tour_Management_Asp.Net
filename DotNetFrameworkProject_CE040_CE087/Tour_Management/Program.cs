var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    // Web Forms addresses keep answering: every page is also reachable at its old <Name>.aspx address.
    foreach (var page in new[]
    {
        "AddTour", "AdminLogin2", "AdminProfile", "allbooking", "DisplayTours", "MainProfilePage",
        "mybooking", "Order", "SignUpForm", "TourCrud", "usercrud", "userlogin"
    })
    {
        options.Conventions.AddPageRoute("/" + page, page + ".aspx");
    }

    // The old project's start page (userlogin.aspx) also answers at the site root.
    options.Conventions.AddPageRoute("/userlogin", "");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
