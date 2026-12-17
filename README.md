## Brightstar Childcare Daily Tracking System 

This project is a childcare management application developed using ASP.NET Core MVC and ASP.NET Core Web API.

The MVC application provides the user interface, while the RESTful Web API handles business logic and communication with the database.

The initial feature focuses on recording and managing children's daily meal information.

## Database

## Create the `Tbl_Children` Table

```sql
CREATE TABLE dbo.Tbl_Children
(
    ChildId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
```

```sql
CREATE TABLE dbo.Tbl_Educators
(
    EducatorId INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
```

```sql
CREATE TABLE dbo.Tbl_MealTypes
(
    MealTypeId INT IDENTITY(1,1) PRIMARY KEY,
    MealTypeName NVARCHAR(50) NOT NULL UNIQUE
);
```

```sql
CREATE TABLE dbo.Tbl_Meals
(
    MealId INT IDENTITY(1,1) PRIMARY KEY,

    ChildId INT NOT NULL,
    EducatorId INT NOT NULL,
    MealTypeId INT NOT NULL,

    FoodDescription NVARCHAR(500) NOT NULL,
    AmountEaten NVARCHAR(30) NOT NULL,
    MealDateTime DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    Notes NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT FK_Tbl_Meals_Tbl_Children
        FOREIGN KEY (ChildId)
        REFERENCES dbo.Tbl_Children(ChildId),

    CONSTRAINT FK_Tbl_Meals_Tbl_Educators
        FOREIGN KEY (EducatorId)
        REFERENCES dbo.Tbl_Educators(EducatorId),

    CONSTRAINT FK_Tbl_Meals_Tbl_MealTypes
        FOREIGN KEY (MealTypeId)
        REFERENCES dbo.Tbl_MealTypes(MealTypeId),

    CONSTRAINT CK_Tbl_Meals_AmountEaten
        CHECK (AmountEaten IN ('None', 'A Little', 'Half', 'Most', 'All'))
);
```

## Insert Sample Data for `Tbl_Children` Table

```sql
INSERT INTO dbo.Tbl_Children
    (FirstName, LastName, DateOfBirth)
VALUES
    ('Aung', 'Kyaw', '2022-05-10'),
    ('Thiri', 'Aung', '2023-01-15'),
    ('Min', 'Htet', '2022-09-20'),
    ('Su', 'Mon', '2023-03-08'),
    ('Nyein', 'Chan', '2022-11-25');
```

## Insert Sample Data for `Tbl_Educators` Table

```sql
INSERT INTO dbo.Tbl_Educators
    (FirstName, LastName, Email)
VALUES
    ('May', 'Thazin', 'may.thazin@brightstar.com.au'),
    ('Ei', 'Mon', 'ei.mon@brightstar.com.au'),
    ('Hnin', 'Wai', 'hnin.wai@brightstar.com.au');
```

## Insert Sample Data for `Tbl_MealTypes` Table

```sql
INSERT INTO dbo.Tbl_MealTypes
    (MealTypeName)
VALUES
    ('Breakfast'),
    ('Morning Tea'),
    ('Lunch'),
    ('Afternoon Tea');
```

## Insert Sample Data for `Tbl_Meals` Table

```sql
INSERT INTO dbo.Tbl_Meals
(
    ChildId,
    EducatorId,
    MealTypeId,
    FoodDescription,
    AmountEaten,
    MealDateTime,
    Notes
)
SELECT
    c.ChildId,
    e.EducatorId,
    mt.MealTypeId,
    v.FoodDescription,
    v.AmountEaten,
    v.MealDateTime,
    v.Notes
FROM
(
    VALUES
    ('Aung', 'Kyaw', 'may.thazin@brightstar.com.au',
     'Breakfast', 'Toast and banana', 'All',
     CAST('2026-12-15T08:30:00' AS DATETIME2),
     'Enjoyed breakfast.'),

    ('Aung', 'Kyaw', 'may.thazin@brightstar.com.au',
     'Lunch', 'Rice, chicken and broccoli', 'Half',
     CAST('2026-12-15T12:00:00' AS DATETIME2),
     'Needed some encouragement.'),

    ('Thiri', 'Aung', 'ei.mon@brightstar.com.au',
     'Breakfast', 'Porridge and milk', 'Most',
     CAST('2026-12-15T08:45:00' AS DATETIME2),
     'Ate most of the porridge.'),

    ('Thiri', 'Aung', 'ei.mon@brightstar.com.au',
     'Lunch', 'Pasta and vegetables', 'All',
     CAST('2026-12-15T12:15:00' AS DATETIME2),
     'Enjoyed the pasta.'),

    ('Min', 'Htet', 'hnin.wai@brightstar.com.au',
     'Morning Tea', 'Apple slices', 'Half',
     CAST('2026-12-15T10:00:00' AS DATETIME2),
     'Ate half of the apple.'),

    ('Su', 'Mon', 'may.thazin@brightstar.com.au',
     'Lunch', 'Mashed potato and fish', 'A Little',
     CAST('2026-12-15T12:30:00' AS DATETIME2),
     'Was not very hungry.')
) AS v
(
    FirstName, LastName, EducatorEmail,
    MealTypeName, FoodDescription, AmountEaten,
    MealDateTime, Notes
)
INNER JOIN dbo.Tbl_Children c
    ON c.FirstName = v.FirstName
    AND c.LastName = v.LastName
INNER JOIN dbo.Tbl_Educators e
    ON e.Email = v.EducatorEmail
INNER JOIN dbo.Tbl_MealTypes mt
    ON mt.MealTypeName = v.MealTypeName;
```

## Run Scaffold command

### Step 1: Open Command Prompt

1. Open the database project folder in **File Explorer**.
2. Press **Ctrl + L** to focus the address bar.
3. Type: 

```text
cmd
```

4. Press **Enter**.

### Step 2: Run the Scaffold Command

Run the following command to generate the `DbContext` and entity models from the SQL Server database:

```bash
dotnet ef dbcontext scaffold "Server=DESKTOP-J11BIHB\MSSQLSERVER01;Database=Brightstar;User ID=sa;Password=sasa@123;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -o AppDbContextModels -c AppDbContext -f
```


### Generated Output

The scaffold command will generate:

- **`AppDbContext.cs`** – Entity Framework Core database context.
- **`AppDbContextModels`** – Folder containing the entity classes (`Tbl_Children`, `Tbl_Educators`, `Tbl_MealTypes`, `Tbl_Meals`).


## Controllers & API Endpoints List

The `ClinicAppointment.WebApi` exposes API controllers for managing Clinics, Doctors, Patients, and Bookings.

### 1. ClinicController (`/api/Clinic`)
- `GET /api/Clinic` – Retrieve all clinics.
- `GET /api/Clinic/{id}` – Retrieve a clinic by ID.
- `POST /api/Clinic` – Create a new clinic.
- `PATCH /api/Clinic/{id}` – Update an existing clinic.
- `DELETE /api/Clinic/{id}` – Delete (soft delete) a clinic.

### 2. DoctorController (`/api/Doctor`)
- `GET /api/Doctor` – Retrieve all doctors.
- `GET /api/Doctor/{id}` – Retrieve a doctor by ID.
- `POST /api/Doctor` – Create a new doctor.
- `PATCH /api/Doctor/{id}` – Update an existing doctor.
- `DELETE /api/Doctor/{id}` – Delete (soft delete) a doctor.

### 3. PatientController (`/api/Patient`)
- `GET /api/Patient` – Retrieve all patients.
- `GET /api/Patient/{id}` – Retrieve a patient by ID.
- `POST /api/Patient` – Create a new patient.
- `PATCH /api/Patient/{id}` – Update an existing patient.
- `DELETE /api/Patient/{id}` – Delete (soft delete) a patient.

### 4. BookingController (`/api/Booking`)
- `GET /api/Booking` – Retrieve all bookings.
- `GET /api/Booking/{id}` – Retrieve a booking by ID.
- `POST /api/Booking` – Create a new booking.
- `PATCH /api/Booking/{id}` – Update an existing booking.
- `POST /api/Booking/{id}/cancel` – Cancel a booking (updates status to `"Cancelled"`).

---

## Project Structure & Architecture Summary

The solution is composed of 5 modular projects, each dedicated to a distinct architectural tier:

### 1. `ClinicAppointment.WebApi` – ASP.NET Core Web API
- **Role**: RESTful API server host providing HTTP endpoints for client consumption.
- **Responsibilities**:
  - Exposes 20 RESTful endpoints across four controllers (`ClinicController`, `DoctorController`, `PatientController`, `BookingController`).
  - Handles incoming HTTP requests (`GET`, `POST`, `PATCH`, `DELETE`), request parsing, and response serialization.
  - Delegates database operations and core business logic to `ClinicAppointment.Domain`.
  - Provides Swagger / OpenAPI interactive documentation.

### 2. `ClinicAppointment.WinFormsApp` – Windows Forms Desktop Client
- **Role**: Graphical User Interface (GUI) desktop application.
- **Responsibilities**:
  - Features a multi-tab desktop UI (`MainForm`) for Clinic, Doctor, Patient, and Booking management.
  - Asynchronously consumes Web API endpoints over HTTP using `HttpClient` and `Newtonsoft.Json`.
  - Supports live wildcard text searching across all fields without displaying internal primary key IDs (`Clinic ID`, `Doctor ID`, `Patient ID`, `Booking ID`).
  - Provides dropdown selection lists (`ComboBox`) for linking entities (e.g. Clinic selection for Doctors; Patient and Doctor selection for Bookings).
  - Includes dedicated visual Date (calendar) and Time (spinner) selection pickers for appointment scheduling.

### 3. `ClinicAppointment.ConsoleApp` – Console Application Client
- **Role**: Interactive Command-Line Interface (CLI) client.
- **Responsibilities**:
  - Console menu-driven interactive user experience (`ClinicConsoleApp`, `DoctorConsoleApp`, `PatientConsoleApp`, `BookingConsoleApp`).
  - Communicates directly with the Web API endpoints using `HttpClient`.
  - Performs full CRUD operations (Create, Read, Update, Delete/Cancel) via prompt-based console inputs.

### 4. `ClinicAppointment.Domain` – Business Logic Layer & Shared Models
- **Role**: Core application business logic, validation rules, and shared DTO models.
- **Responsibilities**:
  - Contains service implementations (`ClinicService`, `DoctorService`, `PatientService`, `BookingService`).
  - Defines request/response Data Transfer Objects (DTOs) used across Web API and client projects.
  - Enforces domain rules, validation checks (e.g. verifying valid Doctor and Patient IDs prior to booking), and soft-delete/status updates.

### 5. `ClinicAppointment.Database` – Data Access Layer & Entity Framework Core
- **Role**: Data persistence tier utilizing Entity Framework Core.
- **Responsibilities**:
  - Houses the EF Core `DbContext` (`AppDbContext`) mapped to SQL Server database tables (`Tbl_Clinic`, `Tbl_Doctor`, `Tbl_Patient`, `Tbl_Booking`).
  - Manages database connectivity, ORM entity mappings, and SQL query execution.
  - Supports Entity Framework Core CLI tools for database scaffolding and reverse-engineering.