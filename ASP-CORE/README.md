# MovieStore

MovieStore is an ASP.NET Core MVC project for a small online movie store. It demonstrates a movie catalog, category management, image upload, a session-based shopping cart, and order checkout.

## Technology

- .NET 10 and ASP.NET Core MVC
- Entity Framework Core 10 with SQL Server
- ASP.NET Core Identity for account registration and sign-in
- Razor views, Bootstrap, and ASP.NET Core Session-backed cart storage
- Optional SMTP order confirmation email

## Features in the source

- Browse and search the movie catalog; filter by genre and view movie details.
- Create, edit, and delete movies; create, edit, and delete genres.
- Upload a JPG, PNG, or WEBP poster up to 5 MB. A placeholder is used when a poster is not supplied.
- Add movies to a session cart, change quantities, remove items, and calculate line totals and the cart total.
- Validate shipping information, create an order with its line items and shipping details, then clear the cart.
- Send an order confirmation email when valid SMTP settings are configured.

The application was built with 0 warnings and 0 errors, its initial EF Core migration was applied to SQL Server Express, and HTTP smoke checks passed for Identity registration/sign-in, movie and genre CRUD, poster upload/default handling, cart quantity/total, and checkout/order persistence. The checked database began with six seeded movies and three seeded genres. Smoke tests also created temporary QA records; these are test data and do not satisfy the assignment's requirement for student-entered catalog items. Add at least five original movies and three original genres and capture their saved database/catalog results before submission.

## Project layout

    ASP-CORE/
    ├── README.md
    ├── SourceCode/
    │   ├── Controllers/       # Catalog, genre, cart, and checkout actions
    │   ├── Data/              # EF Core context and migrations
    │   ├── Extensions/        # Cart session serialization
    │   ├── Models/            # Movie, genre, order, and shipping models
    │   ├── Services/          # Optional order email sender
    │   ├── Validation/        # Custom validation attributes
    │   ├── ViewModels/        # Catalog, cart, and checkout view models
    │   ├── Views/             # Razor pages
    │   └── wwwroot/            # CSS, JavaScript, and uploaded posters
    └── Report/
        ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
        └── images/             # Local application screenshots for the report

## Requirements

- .NET 10 SDK
- SQL Server Express with the SQLEXPRESS instance running (the checked-in local setting targets this instance)
- dotnet-ef CLI matching EF Core 10 (only needed for migration commands)

Restore packages and set a private connection string from the SourceCode directory:

    cd ASP-CORE/SourceCode
    dotnet restore
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=.\SQLEXPRESS;Database=MovieStore31241026984;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True'

For a remote SQL Server, store that server's connection string in User Secrets or the environment variable ConnectionStrings__DefaultConnection. Do not place credentials in a committed appsettings.json.

If the dotnet ef command is not installed, install the matching major version:

    dotnet tool install --global dotnet-ef --version 10.0.8

Create/update the database and start the app:

    dotnet ef database update
    dotnet run

Open the address printed by dotnet run. The supplied HTTP launch profile uses http://localhost:5033. Register an account to access the movie and genre management actions.

To create a local Release publish bundle:

    dotnet publish -c Release --no-restore -o publish

The output is excluded from source control by .gitignore. This command only builds the bundle; it does not deploy the website to a host.

## Optional email configuration

Checkout saves an order even when SMTP is not configured. To enable email, store the SMTP host, port, account, app password, sender address, and SSL setting outside the repository. For example, use User Secrets:

    dotnet user-secrets set "Email:Host" "smtp.example.com"
    dotnet user-secrets set "Email:Port" "587"
    dotnet user-secrets set "Email:User" "your-account@example.com"
    dotnet user-secrets set "Email:Password" "your-app-password"
    dotnet user-secrets set "Email:From" "your-account@example.com"
    dotnet user-secrets set "Email:EnableSsl" "true"

No SMTP credentials are included. Email delivery must be configured and verified separately. Hosting is optional; the default setup and instructions target local execution.

## Report

The report and screenshots belong in Report/. Local UI screenshots were captured with Playwright during an AI-assisted validation session; they show this application and are not screenshots from the assignment PDF. They do not replace student-captured VS Code or SQL Server screenshots. The report records the tested order MD261129-BFC7B9BF5A (198,000 VND; one line item and one shipping row, totals matched) and calls out remaining evidence, student-entered data, and class details still to add.

## Repository

https://github.com/thanhdat09cpr/ptudtmdt-buoi4-oggy

Project folder: https://github.com/thanhdat09cpr/ptudtmdt-buoi4-oggy/tree/main/ASP-CORE
