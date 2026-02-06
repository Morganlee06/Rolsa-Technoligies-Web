# Rolsa Technologies (ASP.NET)

A full-stack ASP.NET web application built as my end-of-year college examination project for an eco-technology company selling products such as solar panels, EV chargers and sustainable energy solutions.

## Features
- User authentication & accounts (Microsoft.AspNetCore.Identity)
- Role-based access control (Admin/User)
- Appointments + installation requests with full CRUD (Create/Read/Update/Delete)
- Validation to prevent overlapping booking dates and keep bookings unique
- User data privacy (users only access their own bookings/data)
- Admin access to view/manage all records
- Carbon footprint calculator
- Energy usage tracker (logs saved to the database)

## Test Accounts (Seeded)
The project seeds the following accounts/roles:

**Admin**
- Email: `admin@example.com`
- Password: `Admin@123`
- Role: `Admin`

**User**
- Email: `user@example.com`
- Password: `User123!`
- Role: `User`

**User (second test user)**
- Email: `seconduser@example.com`
- Password: `User123!`
- Role: `User`

> Seeding is handled in `SeedData` using `UserManager<IdentityUser>` and `RoleManager<IdentityRole>`.

## Setup / Running Locally
1. Open the solution in Visual Studio.
2. Ensure your database connection string is set in `appsettings.json`.
3. Apply migrations / create the database (if required):
   - Use the **Package Manager Console** or **dotnet ef** (depending on your setup).
4. Run the project.

## Dependencies / Packages
Some packages may need to be restored/installed depending on your environment:
- `Microsoft.AspNetCore.Identity`
- Entity Framework Core + your chosen database provider
- Any project-specific NuGet packages referenced by the solution

If you get build errors, run a NuGet restore / rebuild the solution.

## Notes
- Bookings are validated server-side to prevent overlapping dates.
- User data is scoped to the logged-in account; admins can access all records.
- Energy usage logs and seeded example data are stored in the database.

## License
This project is for educational purposes.
