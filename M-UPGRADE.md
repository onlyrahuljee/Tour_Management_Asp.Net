# M-UPGRADE: Tourmang upgrade record

## Job
- Application: Tourmang
- Component: Tourmang
- Stack: ASP.NET Web Forms
- Build tool: MSBuild (now the .NET SDK)
- Current version: 4.7.2
- Target version: 10.0

## Analysis summary
- totalIssues: 45
- criticalIssues: 2
- highIssues: 18
- mediumIssues: 22
- lowIssues: 3
- estimatedEffort: 40-60 hours
- migrationComplexity: Medium
- deprecatedApisFound: 14
- breakingChanges: 45
- compatibilityScore: 10
- projectType: webform
- currentFramework: ASP.NET Web Forms (.NET Framework 4.7.2)
- targetFramework: .NET 10
- packagesAnalyzed: 1
- webFormsPagesFound: 12
- userControlsFound: 0
- masterPagesFound: 0

## Analysis issues
### issue-1 (critical, project-structure): Old-style web application project must become one SDK-style web project
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj
- lineNumber: 15
- description: The legacy ProjectTypeGuids web application csproj (OutputType Library, TargetFrameworkVersion v4.7.2, Microsoft.WebApplication.targets, no Program.cs or Global.asax) cannot be built by the .NET 10 SDK as a web app.
- remediation: Replace Tour_Management.csproj with an SDK-style Microsoft.NET.Sdk.Web project with TargetFramework net10.0 and PackageReference items, and add Program.cs (AddRazorPages, UseStaticFiles, UseRouting, MapRazorPages, UseExceptionHandler) in place of the missing Global.asax, and add Pages/_ViewStart.cshtml and Pages/_ViewImports.cshtml, and update Tour_Management.sln to reference the new project. Keep every page name, folder and address (Pages/AddTour.cshtml answers at /AddTour.aspx as well).

### issue-2 (critical, api-migration): System.Web framework assembly references
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj
- lineNumber: 59
- description: The project references System.Web, System.Web.Extensions, System.Web.DataVisualization, System.Web.DynamicData, System.Web.Services, System.Web.ApplicationServices and System.Web.Entity, which do not exist on .NET 10, so the build fails.
- remediation: Delete the System.Web, System.Web.Extensions, System.Web.DataVisualization, System.Web.DynamicData, System.Web.Services, System.Web.ApplicationServices, System.Web.Entity, System.EnterpriseServices and System.Web.Services Reference items (lines 47-62) and rely on the Microsoft.NET.Sdk.Web implicit framework reference and add the System.Data.SqlClient and System.Configuration.ConfigurationManager PackageReference items the ADO.NET code needs.

### issue-3 (high, package-compatibility): packages.config package Microsoft.CodeDom.Providers.DotNetCompilerPlatform has no .NET 10 build
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/packages.config
- lineNumber: 3
- description: Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 is built for net45/net46 only and is not restorable through PackageReference on net10.0 (NU1701 or NU1202).
- remediation: Delete packages.config and the package, and add no replacement because the .NET SDK compiler builds the project, and remove the packages folder restore from the solution.

### issue-4 (high, package-compatibility): HintPath assembly reference and props import for DotNetCompilerPlatform
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj
- lineNumber: 66
- description: The csproj imports the package's build props from ..\packages and references its net45 DLL by HintPath, which an SDK-style net10.0 build does not honour.
- remediation: Delete the HintPath Reference (lines 66-68) and the props Import (line 2) and the EnsureNuGetPackageBuildImports target with its Error element (line 218) when writing the SDK-style project.

### issue-5 (medium, configuration): Static picture folders must move to wwwroot
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj
- lineNumber: 186
- description: Tour_pics and pics are served as plain folders by IIS; ASP.NET Core serves only files under wwwroot, so the tour images, the CSS background images and the images AddTour uploads would return 404.
- remediation: Move Tour_pics/ and pics/ into wwwroot/Tour_pics and wwwroot/pics and call UseStaticFiles and keep the URLs and file-name case identical (pages use ../Pics/adminhp.jpg and Pics/homepage.jpg while the folder is pics, which works on Windows only: fix the case in the CSS urls).

### issue-6 (medium, project-structure): App_Data database file attached by LocalDB
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj
- lineNumber: 77
- description: App_Data/tourdb.mdf is attached through an AttachDbFilename connection string; the folder has no special meaning on ASP.NET Core and the file is not part of the web project build.
- remediation: Keep the Tour, UserInfo and booking tables as Database.txt defines them and do not change the schema, and leave App_Data/tourdb.mdf and tourdb_log.ldf out of the web project content, and take the database location from appsettings.json. Database work, separate from the upgrade: attach or restore tourdb on the target SQL Server instance and create the tables UserInfo, Tour and booking there if they are absent.

### issue-7 (high, configuration): web.config connection string dbconnection moves to appsettings.json
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 34
- description: ASP.NET Core does not read web.config connectionStrings, so ConfigurationManager.ConnectionStrings["dbconnection"] finds nothing.
- remediation: Add ConnectionStrings:dbconnection to appsettings.json and an environment variant, read it through IConfiguration in each page model, and replace the developer-specific C:\Users\gajer AttachDbFilename path with the target server's connection string. Database work, separate from the upgrade: tourdb tables UserInfo, Tour and booking must exist on the server the string points to.

### issue-8 (medium, configuration): web.config appSettings are not read by ASP.NET Core
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 37
- description: The appSettings ValidationSettings:UnobtrusiveValidationMode and ChartImageHandler configure Web Forms validation and the chart handler and have no effect on ASP.NET Core.
- remediation: Drop the UnobtrusiveValidationMode key and use jQuery unobtrusive validation or data annotations for validation, and drop the ChartImageHandler key because no page renders a chart.

### issue-9 (medium, api-migration): Chart image handler registered in system.webServer handlers
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 11
- description: The managed ChartImageHandler for ChartImg.axd (System.Web.UI.DataVisualization.Charting.ChartHttpHandler) is an IHttpHandler that does not exist on ASP.NET Core.
- remediation: Remove the <handlers> block with ChartImageHandler and the <validation> element from the system.webServer section, and let publish generate the ASP.NET Core Module web.config, and add no endpoint for ChartImg.axd because no page draws a chart.

### issue-10 (medium, api-migration): system.web httpHandlers entry for ChartImg.axd
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 17
- description: The <httpHandlers> entry registers ChartHttpHandler, an IHttpHandler type that does not exist on .NET 10, and the section has no effect there.
- remediation: Delete the system.web httpHandlers section and add no middleware, because the only handler is the unused chart handler.

### issue-11 (medium, ui-migration): system.web pages/controls tag prefix for the Charting controls
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 22
- description: The <pages><controls> entry maps the asp: prefix to System.Web.UI.DataVisualization.Charting, a Web Forms assembly with no .NET 10 build.
- remediation: Delete the pages/controls section and the compilation assemblies entry for System.Web.DataVisualization and, where a chart is wanted later, render it with a client-side chart library.

### issue-12 (medium, configuration): system.web compilation and httpRuntime settings have no effect
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 26
- description: <compilation debug="true" targetFramework="4.7.2"> and <httpRuntime targetFramework="4.7.2"> are System.Web settings that ASP.NET Core ignores.
- remediation: Set TargetFramework net10.0 in the csproj and drop the compilation and httpRuntime sections and use ASPNETCORE_ENVIRONMENT instead of debug="true", and set Kestrel MaxRequestBodySize and FormOptions only if the tour picture upload needs a larger limit than the defaults (httpRuntime had no explicit limits).

### issue-13 (low, configuration): system.codedom compilers section for the old Roslyn provider
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config
- lineNumber: 42
- description: The system.codedom compilers section names Microsoft.CodeDom.Providers.DotNetCompilerPlatform types, which are used only by the ASP.NET page compiler and are unused on .NET 10.
- remediation: Delete the system.codedom section along with the package it names.

### issue-14 (low, configuration): Web.Debug.config transform has no counterpart on the target
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.Debug.config
- lineNumber: 25
- description: The xdt:Transform file rewrites web.config, which the target does not read; its customErrors replacement is a System.Web setting.
- remediation: Delete Web.Debug.config and carry any value it sets into appsettings.Development.json, and add UseExceptionHandler and UseStatusCodePages in Program.cs where customErrors was meant to apply.

### issue-15 (low, configuration): Web.Release.config transform has no counterpart on the target
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.Release.config
- lineNumber: 18
- description: The xdt:Transform file removes the debug attribute and replaces customErrors in web.config, which the target does not read.
- remediation: Delete Web.Release.config and move any production value into appsettings.Production.json, and add UseExceptionHandler for non-development environments in Program.cs.

### issue-16 (high, webforms-migration): AddTour.aspx page with code-behind: FileUpload, validator and insert into Tour
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AddTour.aspx
- lineNumber: 1
- description: AddTour is a System.Web.UI.Page with TextBox, FileUpload, RegularExpressionValidator and Button controls that do not exist on .NET 10. Complexity: Medium.
- remediation: Rebuild as a Razor Page AddTour at /AddTour.aspx and /AddTour with a bound model for tour_name, place, days, price, locations and tour_info and an IFormFile upload, and turn Register_Click into OnPost running the same insert into Tour, and turn the 250-character RegularExpressionValidator on tour_info into a [RegularExpression] or [StringLength] annotation with unobtrusive validation, and keep the Reset button as an HTML reset input, and delete AddTour.aspx.designer.cs.

### issue-17 (medium, webforms-migration): AdminLogin2.aspx page with code-behind: hard-coded admin sign-in
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AdminLogin2.aspx
- lineNumber: 1
- description: AdminLogin2 is a System.Web.UI.Page whose Page_Load compares the Label/TextBox values with the admin credentials. Complexity: Simple to Medium.
- remediation: Rebuild as a Razor Page AdminLogin2 at /AdminLogin2.aspx with the email and password inputs and a login submit button posting to OnPost, which keeps the same comparison with admin@gmail.com and admin and redirects to AdminProfile.aspx, and keep the CodeFile directive's page name, and delete AdminLogin2.aspx.designer.cs. The page sets no cookie or session, so add no authentication unless the owner asks.

### issue-18 (medium, webforms-migration): AdminProfile.aspx page with code-behind: static admin menu
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AdminProfile.aspx
- lineNumber: 1
- description: AdminProfile is a System.Web.UI.Page with an empty Page_Load and links to AddTour, TourCrud, allbooking and AdminLogin2; it must be rebuilt as a Razor Page. Complexity: Simple.
- remediation: Rebuild as a Razor Page AdminProfile at /AdminProfile.aspx with the same menu links (the .aspx addresses must keep answering) and the CSS background pics/adminhp.jpg, and delete AdminProfile.aspx.designer.cs.

### issue-19 (high, webforms-migration): allbooking.aspx page with code-behind: booking GridView and chart assembly register
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/allbooking.aspx
- lineNumber: 3
- description: allbooking uses a GridView bound to a SqlDataSource and registers the System.Web.DataVisualization assembly with a Register directive; both are Web Forms only. Complexity: Simple.
- remediation: Rebuild as a Razor Page allbooking at /allbooking.aspx that renders an HTML table with the columns TOUR_ID, TOUR_NAME, PLACE, Email and FirstName, and drop the Register directive because the page has no chart control, and delete allbooking.aspx.designer.cs.

### issue-20 (high, webforms-migration): DisplayTours.aspx page with code-behind: tours GridView with images and Book Now link
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/DisplayTours.aspx
- lineNumber: 1
- description: DisplayTours is a System.Web.UI.Page with a GridView, BoundFields, a TemplateField with Eval-bound images and a HyperLink, all Web Forms only. Complexity: Simple to Medium.
- remediation: Rebuild as a Razor Page DisplayTours at /DisplayTours.aspx that renders a table with TOUR_NAME, DAYS, LOCATIONS, TOUR_ID, a 200x200 image from /Tour_pics/ + pic and a Book Now link to Order.aspx, and replace the <%#Eval("pic") %> binding with a Razor expression, and delete DisplayTours.aspx.designer.cs and the empty Page_Load.

### issue-21 (medium, webforms-migration): MainProfilePage.aspx page with code-behind: user home menu
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/MainProfilePage.aspx
- lineNumber: 1
- description: MainProfilePage is a System.Web.UI.Page with a server-side Label and an empty Page_Load, linking to usercrud, DisplayTours, Order and mybooking. Complexity: Simple.
- remediation: Rebuild as a Razor Page MainProfilePage at /MainProfilePage.aspx with the same links and CSS backgrounds (Pics/homepage.jpg, hotelcover.jpg, PlaceDiv.JPG), and render the empty Label1 as plain markup, and delete MainProfilePage.aspx.designer.cs.

### issue-22 (high, webforms-migration): Order.aspx page with code-behind: booking form posting to booking table
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Order.aspx
- lineNumber: 1
- description: Order is a System.Web.UI.Page with TextBox and Button controls whose btn_click handler inserts into booking. Complexity: Medium.
- remediation: Rebuild as a Razor Page Order at /Order.aspx with bound inputs name, city, tour_name and number (the number is stored in booking.Email as today) and turn btn_click into OnPost with the same insert, and keep the required attributes and the Reset button, and delete Order.aspx.designer.cs.

### issue-23 (high, webforms-migration): SignUpForm.aspx page with code-behind: user registration form
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/SignUpForm.aspx
- lineNumber: 1
- description: SignUpForm is a System.Web.UI.Page with TextBox, DropDownList and Button controls whose Register_Click inserts into UserInfo. Complexity: Medium.
- remediation: Rebuild as a Razor Page SignUpForm at /SignUpForm.aspx with inputs email, fname, lname, gender (Male or Female select), password1, password2, dob, street, city and state, and turn Register_Click into OnPost with the same insert into UserInfo and a redirect to userlogin.aspx, and keep the date and email input types, and delete SignUpForm.aspx.designer.cs.

### issue-24 (high, webforms-migration): TourCrud.aspx page with code-behind: editable and deletable Tour GridView
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/TourCrud.aspx
- lineNumber: 1
- description: TourCrud is a System.Web.UI.Page with a GridView that edits and deletes rows through a SqlDataSource and checks IsPostBack in Page_Load. Complexity: Medium.
- remediation: Rebuild as a Razor Page TourCrud at /TourCrud.aspx that lists all Tour rows with a 150x150 picture and per-row Edit and Delete actions (OnPostEdit or OnPostUpdate, OnPostDelete) keeping the same UPDATE and DELETE statements, and replace the IsPostBack check by OnGet, and delete TourCrud.aspx.designer.cs and the unused refreshdata method.

### issue-25 (high, webforms-migration): mybooking.aspx page with code-behind: booking list with delete
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/mybooking.aspx
- lineNumber: 1
- description: mybooking is a System.Web.UI.Page with a GridView that deletes booking rows through a SqlDataSource. Complexity: Simple to Medium.
- remediation: Rebuild as a Razor Page mybooking at /mybooking.aspx that lists TOUR_NAME and TOUR_ID from booking with a Delete button posting to OnPostDelete running the same DELETE by TOUR_ID, and keep the YOUR CURRENT BOOKING heading, and delete mybooking.aspx.designer.cs.

### issue-26 (high, webforms-migration): usercrud.aspx page with code-behind: user profile GridView with edit
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/usercrud.aspx
- lineNumber: 1
- description: usercrud is a System.Web.UI.Page with a sortable, editable GridView bound to a SqlDataSource. Complexity: Medium.
- remediation: Rebuild as a Razor Page usercrud at /usercrud.aspx that shows the Email, FirstName, LastName, Gender, Password and City columns with an Edit action (OnPostUpdate) running the same UPDATE and column sorting in the handler, and delete usercrud.aspx.designer.cs.

### issue-27 (high, webforms-migration): userlogin.aspx page with code-behind: user sign-in form
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/userlogin.aspx
- lineNumber: 1
- description: userlogin is a System.Web.UI.Page with TextBox and Button controls whose Btn_Submit and Btn_reg handlers check the UserInfo table and redirect. Complexity: Medium.
- remediation: Rebuild as a Razor Page userlogin at /userlogin.aspx with txtEmail and txtPassword inputs and OnPost for the login and a Sign Up button that redirects to SignUpForm.aspx, and keep the check against the UserInfo table (the existing email and password match, no session or cookie is set today) and the redirect to MainProfilePage.aspx on success, and carry over the reference to script.js (the file is not in the project: add it to wwwroot or drop the tag), and delete userlogin.aspx.designer.cs.

### issue-28 (high, data-access): DisplayTours SqlDataSource
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/DisplayTours.aspx
- lineNumber: 17
- description: SqlDataSource1 is a System.Web.UI.WebControls data source control that does not exist on .NET 10.
- remediation: Run SELECT [TOUR_NAME], [pic], [PRICE], [DAYS], [LOCATIONS], [TOUR_ID] FROM [Tour] in OnGet through SqlConnection and SqlCommand with the dbconnection string and render the rows, and not EF Core.

### issue-29 (high, data-access): TourCrud SqlDataSource with update and delete commands
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/TourCrud.aspx
- lineNumber: 41
- description: SqlDataSource1 with SelectCommand, UpdateCommand and DeleteCommand is a System.Web.UI data source control that does not exist on .NET 10.
- remediation: Run the same SELECT, UPDATE and DELETE (with the same @parameters) from OnGet, OnPostUpdate and OnPostDelete through SqlCommand with the dbconnection string, and not EF Core.

### issue-30 (high, data-access): allbooking SqlDataSource
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/allbooking.aspx
- lineNumber: 34
- description: SqlDataSource1 is a System.Web.UI.WebControls data source control that does not exist on .NET 10.
- remediation: Run SELECT * FROM [booking] in OnGet through SqlConnection and SqlCommand and render the rows, and not EF Core.

### issue-31 (high, data-access): mybooking SqlDataSource with delete command
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/mybooking.aspx
- lineNumber: 30
- description: SqlDataSource1 with SelectCommand and DeleteCommand is a System.Web.UI data source control that does not exist on .NET 10.
- remediation: Run the same SELECT in OnGet and the same DELETE with @TOUR_ID in OnPostDelete through SqlCommand, and not EF Core.

### issue-32 (high, data-access): usercrud SqlDataSource with update command
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/usercrud.aspx
- lineNumber: 32
- description: SqlDataSource1 with a multi-line SelectCommand and an UpdateCommand is a System.Web.UI data source control that does not exist on .NET 10.
- remediation: Run the same SELECT (it returns the last UserInfo row) in OnGet and the same UPDATE in OnPostUpdate through SqlCommand, and not EF Core.

### issue-33 (high, api-migration): Server.MapPath and FileUpload.SaveAs for the tour picture
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AddTour.aspx.cs
- lineNumber: 33
- description: Server.MapPath and the FileUpload control's SaveAs and FileName are System.Web members that do not exist on ASP.NET Core.
- remediation: Inject IWebHostEnvironment and save the IFormFile with a FileStream under Path.Combine(WebRootPath, "Tour_pics", Path.GetFileName(file.FileName)) and store the same file name in the pic column.

### issue-34 (medium, api-migration): Response.Write after the insert in AddTour
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AddTour.aspx.cs
- lineNumber: 39
- description: Response.Write(string) is a System.Web HttpResponse method that is not available on ASP.NET Core.
- remediation: Set a Message property on the page model and render it in the page, or use TempData, and keep the text ADD  Successful.

### issue-35 (medium, data-access): AddTour ADO.NET insert and ConfigurationManager connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AddTour.aspx.cs
- lineNumber: 21
- description: System.Data.SqlClient is not part of .NET 10 without its package, and ConfigurationManager.ConnectionStrings does not see appsettings.json.
- remediation: Keep the SqlConnection, SqlCommand and the insert into Tour as they are and add the System.Data.SqlClient package and take the connection string from IConfiguration instead of ConfigurationManager.

### issue-36 (medium, data-access): Order ADO.NET insert and ConfigurationManager connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Order.aspx.cs
- lineNumber: 21
- description: System.Data.SqlClient is not part of .NET 10 without its package, and ConfigurationManager.ConnectionStrings does not see appsettings.json.
- remediation: Keep the SqlConnection, SqlCommand and the insert into booking as they are and add the System.Data.SqlClient package and take the connection string from IConfiguration instead of ConfigurationManager.

### issue-37 (medium, data-access): SignUpForm ADO.NET insert and ConfigurationManager connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/SignUpForm.aspx.cs
- lineNumber: 21
- description: System.Data.SqlClient is not part of .NET 10 without its package, and ConfigurationManager.ConnectionStrings does not see appsettings.json.
- remediation: Keep the SqlConnection, SqlCommand and the insert into UserInfo as they are and add the System.Data.SqlClient package and take the connection string from IConfiguration instead of ConfigurationManager.

### issue-38 (medium, data-access): TourCrud ADO.NET connection and ConfigurationManager connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/TourCrud.aspx.cs
- lineNumber: 25
- description: System.Data.SqlClient is not part of .NET 10 without its package, and ConfigurationManager.ConnectionStrings does not see appsettings.json.
- remediation: Remove refreshdata, which opens a connection and a SqlCommand it never executes, and its Page_Load call, because the page model runs the Tour queries instead.

### issue-39 (medium, data-access): userlogin ADO.NET lookup and ConfigurationManager connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/userlogin.aspx.cs
- lineNumber: 25
- description: System.Data.SqlClient is not part of .NET 10 without its package, and ConfigurationManager.ConnectionStrings does not see appsettings.json.
- remediation: Keep the SqlConnection, SqlCommand and the ExecuteScalar lookup on Userinfo as they are and add the System.Data.SqlClient package and take the connection string from IConfiguration instead of ConfigurationManager.

### issue-40 (medium, api-migration): Response.Redirect and Server.Transfer after admin login
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/AdminLogin2.aspx.cs
- lineNumber: 17
- description: Server.Transfer does not exist on ASP.NET Core, and the Response.Redirect(string) call before it needs a page-model redirect.
- remediation: Return a 302 redirect to /AdminProfile.aspx from OnPost and drop the unreachable Server.Transfer on line 18, and move the credential check from Page_Load to OnPost.

### issue-41 (medium, api-migration): Response.Write, Response.Redirect and Server.Transfer after the booking insert
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Order.aspx.cs
- lineNumber: 33
- description: Response.Write and Server.Transfer do not exist on ASP.NET Core.
- remediation: Return a 302 redirect to /mybooking.aspx from OnPost and drop the Response.Write text (it never reaches the browser because the redirect follows) and the unreachable Server.Transfer, and close the connection in a using block.

### issue-42 (medium, api-migration): Response.Write, Response.Redirect and Server.Transfer after the sign-up insert
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/SignUpForm.aspx.cs
- lineNumber: 36
- description: Response.Write and Server.Transfer do not exist on ASP.NET Core.
- remediation: Return a 302 redirect to /userlogin.aspx from OnPost and drop the Response.Write and the unreachable Server.Transfer("usercrud.aspx").

### issue-43 (medium, api-migration): Response.Write, Response.Redirect and Server.Transfer after a correct password in userlogin
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/userlogin.aspx.cs
- lineNumber: 37
- description: Response.Write and Server.Transfer do not exist on ASP.NET Core.
- remediation: Return a 302 redirect to /MainProfilePage.aspx from OnPost and drop the Response.Write and the unreachable Server.Transfer.

### issue-44 (medium, api-migration): Response.Write for a wrong password in userlogin
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/userlogin.aspx.cs
- lineNumber: 47
- description: Response.Write is not available on ASP.NET Core, and the wrong-password message is written into the page body.
- remediation: Set a Message property on the page model and render it in the login page, keeping the text Password is not correct and return Page().

### issue-45 (medium, api-migration): Response.Redirect and Server.Transfer in the Sign Up button handler
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/userlogin.aspx.cs
- lineNumber: 58
- description: Server.Transfer does not exist on ASP.NET Core.
- remediation: Return a 302 redirect to /SignUpForm.aspx from the handler (or an anchor link) and drop the unreachable Server.Transfer.

## Dependencies
- Incompatible: Microsoft.CodeDom.Providers.DotNetCompilerPlatform 2.0.1 (net45/net46 only; removed, issue-3 and issue-4)
- Upgradeable: none listed in the analysis report; System.Data.SqlClient 4.8.6 was added for the existing ADO.NET code
- Build-tool analysis: the legacy MSBuild web application project (ProjectTypeGuids, Microsoft.WebApplication.targets) became an SDK-style Microsoft.NET.Sdk.Web project built with dotnet build

## Transformation summary
- updatesCompleted: 19
- updatesFailed: 2
- filesModified: 213
- successRate: 90
- description: Replaced the old Web Forms project with one SDK-style Microsoft.NET.Sdk.Web project (net10.0) holding 12 Razor Pages (each answering at its old .aspx address and at its new address, userlogin also at /), Program.cs, appsettings.json, wwwroot pictures, and the same ADO.NET SQL on System.Data.SqlClient 4.8.6; the old .aspx, code-behind, designer, Web.config, packages.config and packages files were deleted after their replacements were done. The project builds with 0 warnings and 0 errors and targets net10.0; the project has no test project (0 tests ran), and the start with no database ran with the pages that need no database answering 200. The database itself (tourdb tables and the real connection string) is left as database work.

## Changes made
### Old web application project replaced by one SDK-style net10.0 web project
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj (Line 1)
- severity: Critical
- category: project-structure
- impact: The project now builds with dotnet build on .NET 10; the System.Web* references, the DotNetCompilerPlatform HintPath reference, its props import and the EnsureNuGetPackageBuildImports target are gone, and the solution lists the project with the SDK-style project type GUID.
- issueIds: issue-1, issue-2, issue-4
- originalCode: `<Project ToolsVersion="15.0" DefaultTargets="Build" ...><TargetFrameworkVersion>v4.7.2</TargetFrameworkVersion> ... <Reference Include="System.Web" /> ... <Import Project="$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets" ...>`
- fixedCode: `<Project Sdk="Microsoft.NET.Sdk.Web"> <TargetFramework>net10.0</TargetFramework> ... <GenerateAssemblyInfo>false</GenerateAssemblyInfo> ... <PackageReference Include="System.Data.SqlClient" Version="4.8.6" />`

### Microsoft.CodeDom.Providers.DotNetCompilerPlatform package and packages.config removed
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/packages.config (Line 3)
- severity: High
- category: package-compatibility
- impact: Restore no longer needs a net45-only package; the .NET SDK compiler builds the project.
- issueIds: issue-3
- originalCode: `<package id="Microsoft.CodeDom.Providers.DotNetCompilerPlatform" version="2.0.1" targetFramework="net472" />`
- fixedCode: `packages.config and the packages/ folder deleted; no replacement package added`

### Program.cs replaces the missing Global.asax: Razor Pages, static files, .aspx routes
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Program.cs (Line 1)
- severity: Critical
- category: project-structure
- impact: The host registers Razor Pages, serves wwwroot, and keeps every old <Name>.aspx address answering; the old start page userlogin.aspx also answers at /. Pages/_ViewStart.cshtml (Layout = null, each page is a full document as before) and Pages/_ViewImports.cshtml were added.
- issueIds: issue-1
- originalCode: `(no Program.cs or Global.asax; IIS served each .aspx file)`
- fixedCode: `builder.Services.AddRazorPages(options => { foreach (var page in new[] { "AddTour", ... "userlogin" }) options.Conventions.AddPageRoute("/" + page, page + ".aspx"); options.Conventions.AddPageRoute("/userlogin", ""); }); ... app.UseStaticFiles(); app.UseRouting(); app.MapRazorPages();`

### Connection string dbconnection moved to appsettings.json and read through IConfiguration
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/appsettings.json (Line 2)
- severity: High
- category: configuration
- impact: Every page model reads ConnectionStrings:dbconnection through IConfiguration (Database.GetConnectionString) instead of ConfigurationManager; the value was carried over unchanged.
- issueIds: issue-7
- originalCode: `<add name="dbconnection" connectionString="Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=...App_Data\\tourdb.mdf;Integrated Security=True" providerName="System.Data.SqlClient"/>`
- fixedCode: `"ConnectionStrings": { "dbconnection": "<same value as the old Web.config>" } and Database.GetConnectionString(IConfiguration)`

### Web.config removed: appSettings, chart handlers, controls prefix, compilation, httpRuntime and codedom sections dropped
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Web.config (Line 1)
- severity: Medium
- category: configuration
- impact: None of these sections is read on ASP.NET Core; no page draws a chart and no code read the two appSettings keys, so nothing is lost. Web.config was deleted after appsettings.json and Program.cs were in place.
- issueIds: issue-8, issue-9, issue-10, issue-11, issue-12, issue-13
- originalCode: `<add key="ValidationSettings:UnobtrusiveValidationMode" value="None" /> <add name="ChartImageHandler" ... path="ChartImg.axd" .../> <compilation debug="true" targetFramework="4.7.2"> <httpRuntime targetFramework="4.7.2"/> <system.codedom>...`
- fixedCode: `Web.config deleted; no ChartImg.axd endpoint added; the target is set by TargetFramework net10.0 and ASPNETCORE_ENVIRONMENT`

### Web.Debug.config and Web.Release.config replaced by appsettings.Development.json and an exception handler
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Program.cs (Line 19)
- severity: Low
- category: configuration
- impact: Development uses the developer exception page and other environments use UseExceptionHandler("/Error") with a new Pages/Error page; the two transform files were deleted (they set no values to carry over).
- issueIds: issue-14, issue-15
- originalCode: `<customErrors defaultRedirect="GenericError.htm" mode="RemoteOnly" xdt:Transform="Replace"> / <compilation xdt:Transform="RemoveAttributes(debug)" />`
- fixedCode: `if (app.Environment.IsDevelopment()) { app.UseDeveloperExceptionPage(); } else { app.UseExceptionHandler("/Error"); }`

### Tour_pics and pics moved to wwwroot, picture URLs keep their addresses and lower-case folder names
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/wwwroot/Tour_pics (Line 1)
- severity: Medium
- category: configuration
- impact: Tour pictures (/Tour_pics/...) and background pictures (/pics/...) are served by UseStaticFiles; the CSS urls now use /pics/... with the folder's real case instead of ../Pics/....
- issueIds: issue-5
- originalCode: `background-image: url('../Pics/adminhp.jpg');`
- fixedCode: `background-image: url('/pics/adminhp.jpg');`

### AddTour page rebuilt as a Razor Page with IFormFile upload, same insert
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/AddTour.cshtml.cs (Line 1)
- severity: High
- category: webforms-migration
- impact: Answers at /AddTour and /AddTour.aspx with the fields tour_name, place, days, price, locations, tour_info and FileUpload1; the same INSERT into Tour runs through System.Data.SqlClient with the connection string from IConfiguration; the upload is saved under wwwroot/Tour_pics with Path.GetFileName; the 250-character limit is the same regular expression ^[\s\S]{0,250}$ checked in OnPost with the message 'Characters less than 250'; the text 'ADD  Successful' is shown from a Message property; Reset is an HTML reset input.
- issueIds: issue-16, issue-33, issue-34, issue-35
- originalCode: `FileUpload1.SaveAs(Server.MapPath("~/Tour_pics/") + FileUpload1.FileName); ... Response.Write("ADD  Successful");`
- fixedCode: `await using var stream = new FileStream(Path.Combine(_environment.WebRootPath, "Tour_pics", fileName), FileMode.Create); await FileUpload1.CopyToAsync(stream); ... Message = "ADD  Successful";`

### AdminLogin2 page rebuilt as a Razor Page; credential check moved to OnPost
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/AdminLogin2.cshtml.cs (Line 21)
- severity: Medium
- category: webforms-migration
- impact: Same comparison with admin@gmail.com / admin and a redirect to /AdminProfile.aspx; the unreachable Server.Transfer is dropped; no cookie or session is added, as before; the password is never written back into the page.
- issueIds: issue-17, issue-40
- originalCode: `if (password.Text == "admin" && name.Text == "admin@gmail.com") { Response.Redirect("AdminProfile.aspx"); Server.Transfer("AdminProfile.aspx"); }`
- fixedCode: `if (password == "admin" && name == "admin@gmail.com") { return Redirect("/AdminProfile.aspx"); }`

### AdminProfile page rebuilt as a Razor Page
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/AdminProfile.cshtml (Line 1)
- severity: Medium
- category: webforms-migration
- impact: Same menu links (the .aspx addresses) and background /pics/adminhp.jpg.
- issueIds: issue-18
- originalCode: `<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminProfile.aspx.cs" Inherits="Tour_Management.AdminProfile" %>`
- fixedCode: `@page
@model Tour_Management.Pages.AdminProfileModel`

### allbooking page rebuilt as a Razor Page; SqlDataSource select moved into OnGetAsync
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/allbooking.cshtml.cs (Line 19)
- severity: High
- category: data-access
- impact: HTML table with TOUR_ID, TOUR_NAME, PLACE, Email and FirstName from the same SELECT * FROM [booking]; the chart assembly Register directive is gone.
- issueIds: issue-19, issue-30
- originalCode: `<asp:SqlDataSource ID="SqlDataSource1" ... SelectCommand="SELECT * FROM [booking]">`
- fixedCode: `new SqlCommand("SELECT * FROM [booking]", conn) ... await com.ExecuteReaderAsync()`

### DisplayTours page rebuilt as a Razor Page; SqlDataSource select moved into OnGetAsync
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/DisplayTours.cshtml.cs (Line 19)
- severity: High
- category: data-access
- impact: Table with TOUR_NAME, DAYS, LOCATIONS, TOUR_ID, a 200x200 /Tour_pics image and a Book Now link to Order.aspx, from the same SELECT.
- issueIds: issue-20, issue-28
- originalCode: `SelectCommand="SELECT [TOUR_NAME], [pic], [PRICE], [DAYS], [LOCATIONS], [TOUR_ID] FROM [Tour]" ... <img src="Tour_pics/<%#Eval("pic") %>" />`
- fixedCode: `new SqlCommand("SELECT [TOUR_NAME], [pic], [PRICE], [DAYS], [LOCATIONS], [TOUR_ID] FROM [Tour]", conn) ... <img src="Tour_pics/@tour.Pic" .../>`

### MainProfilePage rebuilt as a Razor Page
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/MainProfilePage.cshtml (Line 1)
- severity: Medium
- category: webforms-migration
- impact: Same links (usercrud, DisplayTours, Order, mybooking), the empty welcome label as a plain div and the CSS backgrounds under /pics/.
- issueIds: issue-21
- originalCode: `<asp:Label ID="Label1" runat="server" ></asp:Label>`
- fixedCode: `@page
@model Tour_Management.Pages.MainProfilePageModel`

### Order page rebuilt as a Razor Page; booking insert in OnPostAsync with a redirect
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/Order.cshtml.cs (Line 28)
- severity: High
- category: webforms-migration
- impact: Inputs name, city, tour_name and number keep their names and required attributes; the same INSERT into booking (number stored in Email) runs, the connection is closed by await using, and the page redirects to /mybooking.aspx; Response.Write and the unreachable Server.Transfer are dropped.
- issueIds: issue-22, issue-36, issue-41
- originalCode: `Response.Write("Registration Successful"); Response.Redirect("mybooking.aspx"); Server.Transfer("mybooking.aspx");`
- fixedCode: `await com.ExecuteNonQueryAsync(); ... return Redirect("/mybooking.aspx");`

### SignUpForm page rebuilt as a Razor Page; UserInfo insert in OnPostAsync with a redirect
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/SignUpForm.cshtml.cs (Line 1)
- severity: High
- category: webforms-migration
- impact: Inputs email, fname, lname, gender (Male/Female), password1, password2, dob, street, city and state keep their names and types; the same INSERT into UserInfo runs, then a redirect to /userlogin.aspx; the passwords are never written back into the page.
- issueIds: issue-23, issue-37, issue-42
- originalCode: `Response.Write("Registration Successful"); Response.Redirect("userlogin.aspx"); Server.Transfer("usercrud.aspx");`
- fixedCode: `await com.ExecuteNonQueryAsync(); ... return Redirect("/userlogin.aspx");`

### TourCrud page rebuilt as a Razor Page; select, update and delete commands moved into the page model
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/TourCrud.cshtml.cs (Line 1)
- severity: High
- category: data-access
- impact: Lists all Tour rows with a 150x150 picture and Edit/Delete actions; Edit shows editable fields with Update/Cancel; the same SELECT * FROM [Tour], UPDATE [Tour] ... Where [TOUR_ID]=@TOUR_ID and Delete from [Tour] Where [TOUR_ID]=@TOUR_ID run with the same @parameters; the unused refreshdata method with its connection is dropped.
- issueIds: issue-24, issue-29, issue-38
- originalCode: `SelectCommand="SELECT * FROM [Tour]" UpdateCommand="UPDATE [Tour] Set [TOUR_NAME]=@TOUR_NAME,..." DeleteCommand="Delete from [Tour] Where [TOUR_ID]=@TOUR_ID"`
- fixedCode: `OnGetAsync(editId) / OnPostUpdateAsync / OnPostDeleteAsync running the same three statements through SqlCommand`

### mybooking page rebuilt as a Razor Page; select and delete moved into the page model
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/mybooking.cshtml.cs (Line 38)
- severity: High
- category: data-access
- impact: Keeps the YOUR CURRENT BOOKING heading, the TOUR_NAME and ID columns and a Delete button posting TOUR_ID to OnPostDeleteAsync, which runs the same DELETE.
- issueIds: issue-25, issue-31
- originalCode: `SelectCommand="SELECT [TOUR_NAME], [TOUR_ID] FROM [booking]" DeleteCommand="Delete from [booking] Where [TOUR_ID]=@TOUR_ID"`
- fixedCode: `new SqlCommand("Delete from [booking] Where [TOUR_ID]=@TOUR_ID", conn) in OnPostDeleteAsync(int TOUR_ID)`

### usercrud page rebuilt as a Razor Page; select, update and column sorting moved into the page model
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/usercrud.cshtml.cs (Line 1)
- severity: High
- category: data-access
- impact: Shows the Email, FirstName, LastName, Gender, Password and City columns of the same SELECT (the last UserInfo row) with an Edit action (OnPostUpdate running the same UPDATE) and sortable column headers.
- issueIds: issue-26, issue-32
- originalCode: `UpdateCommand="UPDATE [UserInfo] Set [Email]=@Email,[FirstName]=@FirstName,...Where [Email]=@Email"`
- fixedCode: `the same SELECT in OnGetAsync(editEmail, sort, desc) and the same UPDATE in OnPostUpdateAsync through SqlCommand`

### userlogin page rebuilt as a Razor Page; lookup in OnPostAsync, redirects and messages replace Response.Write/Server.Transfer
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Pages/userlogin.cshtml.cs (Line 1)
- severity: High
- category: webforms-migration
- impact: txtEmail and txtPassword keep their names; the same lookup on Userinfo (now with SQL parameters instead of string concatenation) and the same exact password comparison redirect to /MainProfilePage.aspx; a wrong password shows 'Password is not correct'; Sign Up redirects to /SignUpForm.aspx. The reference to ./script.js (a file that is not in the project) was dropped.
- issueIds: issue-27, issue-39, issue-43, issue-44, issue-45
- originalCode: `select password from Userinfo where password='" + txtPassword.Text + "' and email = '" + txtEmail.Text + "' ... Response.Write("Password is not correct");`
- fixedCode: `select password from Userinfo where password=@password and email=@email ... Message = "Password is not correct"; return Page();`

## Changes not made
### Database changes needed: tourdb tables and the real connection string
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/appsettings.json (Line 3)
- severity: Medium
- category: configuration
- failureReason: Database work, not code: App_Data/tourdb.mdf and tourdb_log.ldf were left where they are and are not content of the new web project, and ConnectionStrings:dbconnection in appsettings.json still holds the old LocalDB value with the developer-specific AttachDbFilename path (C:\Users\gajer\...), because the target server is not known here. No database command was run.
- suggestedApproach: Attach or restore tourdb on the target SQL Server, create UserInfo, Tour and booking as Database.txt defines them if absent, and set ConnectionStrings:dbconnection (appsettings.Production.json or an environment variable) to that server.
- issueIds: issue-6, issue-7

### Started with no database: Tour_Management web application
- filePath: DotNetFrameworkProject_CE040_CE087/Tour_Management/Program.cs (Line 1)
- severity: Medium
- category: runtime-verification
- failureReason: The project has no test project, so 0 tests ran (0 passed, 0 failed). The application was started from a throwaway copy with the connection string emptied and ended 'start check: running'. GET /, /userlogin.aspx, /userlogin, /SignUpForm.aspx, /AdminLogin2.aspx, /AdminProfile.aspx, /MainProfilePage.aspx, /Order.aspx and /AddTour.aspx answered 200 with their markup, and /pics/adminhp.jpg answered 200. /DisplayTours.aspx and /TourCrud.aspx answered 500 only because the connection string was emptied for the check ('The connection string 'dbconnection' is not set in the configuration.'). Not shown here: every page that reads or writes data (DisplayTours, TourCrud, allbooking, mybooking, usercrud), the sign-in lookup, and the form posts, which need the database. It ran on the .NET 10 SDK installed here (10.0.403) with roll-forward allowed.
- suggestedApproach: Run the application against the real tourdb database and walk through sign-up, sign-in, booking, and the tour and user management pages.
- issueIds: 

## Files changed
- (list below)
- Added: DotNetFrameworkProject_CE040_CE087/Tour_Management/Program.cs, Database.cs, appsettings.json, appsettings.Development.json, Pages/ (12 pages with page models, Error page, _ViewStart.cshtml, _ViewImports.cshtml), wwwroot/pics and wwwroot/Tour_pics (moved)
- Modified: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj, DotNetFrameworkProject_CE040_CE087/Tour_Management.sln, M-UPGRADE.md
- Deleted: the 12 .aspx files with their .aspx.cs and .aspx.designer.cs, Web.config, Web.Debug.config, Web.Release.config, packages.config, Tour_Management.csproj.user, the DotNetFrameworkProject_CE040_CE087/packages folder, and the old pics/ and Tour_pics/ folders (moved to wwwroot)

## Build, tests and target
- compile_code: DotNetFrameworkProject_CE040_CE087/Tour_Management/Tour_Management.csproj compiles (0 warnings, 0 errors); nothing was left out.
- Tests: the project has no test project; 0 tests ran.
- Start check: started from a throwaway copy with the connection string emptied; the pages that need no database answered 200 and the two data pages answered 500 only because the string was emptied. Pages that read or write data, and the sign-in lookup, were not run here (no database).
- Target check: check_target answered that the one project read is not older than .NET 10.0.

## After the upgrade
- Web Forms server controls and code-behind were replaced by Razor Pages and page models; Response.Write became a Message property or a redirect, Server.Transfer was dropped (it was unreachable after Response.Redirect), Server.MapPath became IWebHostEnvironment.WebRootPath with IFormFile.CopyToAsync, ConfigurationManager.ConnectionStrings became IConfiguration, and SqlDataSource commands became SqlCommand calls in the page models with the same SQL.
- ADO.NET stays on System.Data.SqlClient 4.8.6 (the driver the application already used); moving to Microsoft.Data.SqlClient later needs Encrypt=False or TrustServerCertificate=True on a local SQL Server.
- No authentication was added because the old application had none: every page, including AdminProfile, TourCrud, usercrud and allbooking, is reachable without signing in, passwords are stored and shown in plain text, and the admin credentials are hard-coded in AdminLogin2. Plan cookie authentication with roles and password hashing as a later change.
- The userlogin lookup now uses SQL parameters instead of string concatenation; its behaviour for valid input is unchanged.
- Pages answer at /<Name> and /<Name>.aspx; userlogin also answers at /. The reference to ./script.js in userlogin was dropped because the file never existed in the project.
- Picture folders now live in wwwroot (/Tour_pics and /pics, lower-case folder names); some CSS backgrounds (add.png, hotelcover.jpg, PlaceDiv.JPG) were never in the project and still need their image files.
- AddTour now stores the tour without a picture (pic left NULL) when no file is chosen, where the Web Forms page failed with an error; DisplayTours and TourCrud then show a broken image for that row.
- Set ConnectionStrings:dbconnection for the target environment and attach or restore tourdb; the value carried over still names a Windows-only LocalDB file with a developer's path.
- Manual follow-up: attach or restore tourdb, set ConnectionStrings:dbconnection, and test the data pages against it.
