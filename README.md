# IT Asset Manager

IT Asset Manager is a web application for keeping track of a company's IT equipment: laptops, computers, monitors, phones and other devices.

With it you can see:
- what equipment the company has,
- which employee is using each device,
- the history of who had which device and when.

---

## What the application can do

### Every logged-in user can
- See all **assets** (equipment), search them by name or serial number, and filter them by status
- Open the **details** of an asset
- See all **categories** (Laptop, Monitor, Mobile Phone...) and the assets in each one
- See all **departments** (IT, Finance, HR, Operations) with their assets and employees
- Open **My Assets** to see the equipment assigned to them (if an admin has linked their account to an employee)

### The administrator can also
- **Add, edit, delete and restore assets**
- **Add, edit, delete and restore employees**, and link an employee to a user account
- **Assign** an asset to an employee and **return** it later
- **Manage users**: make a user an administrator, remove the role, or delete a user

### Rules in the application
- An asset can be **In use**, **In storage**, **Under repair** or **Retired**
- Only an asset that is **In storage** can be assigned to an employee
- When an asset is assigned it becomes **In use**; when it is returned it goes back to **In storage**
- An asset that is in use can't be deleted
- An employee who still has assets can't be deleted
- Two assets can't have the same serial number, and two employees can't have the same email
- An administrator can't delete their own account or remove their own administrator role

---

## User roles

| Role | What they can do |
|---|---|
| Guest (not logged in) | See the Home page, register and log in |
| User | Everything in "Every logged-in user can" above |
| Administrator | Everything a User can, plus the Admin area |

Every new user who registers gets the **User** role automatically.
The first administrator is created automatically when the application starts.

---

## Technologies

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core with SQL Server
- ASP.NET Core Identity (login, register, roles)
- AutoMapper
- Bootstrap
- NUnit and Moq for unit tests

---

## Project structure

The solution is split into several projects, and each one has its own job:

| Project | What it contains |
|---|---|
| **ITAssetManager.Web** | Controllers, views, the Admin area and `Program.cs` |
| **ITAssetManager.Web.Infrastructure** | Helper code for `Program.cs` (registering services, creating the admin) |
| **ITAssetManager.ViewModels** | The classes that the views use |
| **ITAssetManager.Services.Core** | The business logic (services) |
| **ITAssetManager.Services.Models** | DTOs – the data that services return |
| **ITAssetManager.Services.AutoMapping** | The AutoMapper settings |
| **ITAssetManager.Data** | DbContext, configurations, migrations, repositories and seeding |
| **ITAssetManager.DataModels** | The database entities |
| **ITAssetManager.GCommon** | Constants, messages, the AssetStatus enum and custom exceptions |
| **ITAssetManager.Services.Tests** | Unit tests for the services |

How the parts work together:

```
Controller  ->  Service  ->  Repository  ->  Database
```

- The **controller** receives the request and shows the page.
- The **service** checks the rules (for example "only free assets can be assigned").
- The **repository** reads and saves the data with Entity Framework.

---

## Database

The database has 5 main tables (plus the Identity tables for users and roles):

| Entity | Description |
|---|---|
| **Asset** | A device, with name, serial number, description, purchase date, price and status |
| **AssetCategory** | The type of device (Laptop, Monitor...) |
| **Department** | A department of the company |
| **Employee** | A person who can receive devices; can be linked to a user account |
| **AssetAssignment** | Which asset was given to which employee, when, and when it was returned |

Assets and employees are not really deleted from the database. They are marked as deleted (`IsDeleted`), so the administrator can restore them and the history is kept.

---

## Validation and security

- Forms are checked **in the browser** (jQuery Validation) and again **on the server**.
- Rules that need the database are checked in the services (for example a serial number that already exists).
- Every form that changes data is protected with an **anti-forgery token** (against CSRF attacks).
- Razor encodes all text on the pages (against XSS attacks).
- Entity Framework uses parameters in the SQL queries (against SQL injection).
- Pages require login, and the Admin area requires the **Administrator** role.
- The connection string and the admin password are kept in **User Secrets**, not in the code.
- The application has custom **404** (page not found) and **500** (server error) pages.

---

## Seed data

When the database is created, it already contains:
- 5 asset categories
- 4 departments
- 4 employees
- 14 assets

When the application starts, it also creates:
- the roles **Administrator** and **User**
- one administrator account (email and password are taken from User Secrets)

---

## How to run the project

### 1. Clone the repository
```bash
git clone <repository-url>
```

### 2. Add User Secrets
In Visual Studio, right-click the **ITAssetManager.Web** project and choose **Manage User Secrets**. Paste this and change the server name if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ITAssetManager;Trusted_Connection=True;Encrypt=False"
  },
  "UserSeed": {
    "AdminEmail": "admin@itassetmanager.com",
    "AdminPassword": "ChooseYourOwnPassword"
  }
}
```

The password must have at least 6 characters, one lowercase letter and one digit.

### 3. Create the database
Open **Package Manager Console**, choose `ITAssetManager.Data` as the default project and run:
```
Update-Database
```

### 4. Start the application
Press **F5** and log in with the admin email and password from your User Secrets.

---

## Tests

The project **ITAssetManager.Services.Tests** has unit tests for all services. The tests use fake repositories (made with Moq), so they don't need a database.

**Test coverage of the services: 75.4%**

To run the tests in Visual Studio: **Test → Test Explorer → Run All**.

---

## Notes

- The project uses AutoMapper 14, the version used in the course. Visual Studio shows a security warning for this version. It is about mapping objects that reference themselves, which this project doesn't do, so the warning is turned off in the AutoMapping project.
- When an administrator changes a user's role, the change works after that user logs in again.

## Screenshots

### Home page
![Home page](screenshots/home.png)

### Assets catalog
![Assets catalog with search and pagination](screenshots/assets.png)

### Asset details
![Asset details](screenshots/asset-details.png)

### Admin dashboard
![Admin dashboard](screenshots/admin-dashboard.png)

### Assigning an asset to an employee
![Assign asset form](screenshots/assign-asset.png)

### My Assets
![My Assets page](screenshots/my-assets.png)