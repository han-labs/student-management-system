# Student Management System (WinForms, .NET)

A desktop application for managing student academic data with role-based access (**Student**, **HR**) and admin approvals. It supports secure authentication with email verification & password recovery, rich CRUD for students/courses/scores, statistics dashboards, and multi-format reporting (Word, Excel, PDF).

![badge .NET](https://img.shields.io/badge/.NET-Framework-blue)
![badge WinForms](https://img.shields.io/badge/WinForms-Desktop-success)
![badge SQL Server](https://img.shields.io/badge/DB-SQL%20Server-critical)
![badge License](https://img.shields.io/badge/License-MIT-yellow)

---

## Key Features
- **Auth & Security:** Registration with email verification, admin approval, login (Student/HR), forgot/reset & change password.
- **Students:** Create / update / delete / search; enroll by semester; export & print (Word/Excel/PDF).
- **Courses:** Add / edit / delete; export & print catalog.
- **Scores & Results:** Add/view/delete scores; average by course; GPA & transcript per student.
- **Analytics:** Total students & gender distribution; performance insights with charts.
- **Contacts (HR):** Add/edit contacts; assign to classes; view full lists.

## Tech Stack
**C#, .NET Framework, WinForms, Microsoft SQL Server** (stored procedures for performance), reporting to **Word / Excel / PDF**.

---

## Getting Started

### Prerequisites
- Visual Studio 2022
- .NET Framework (project target)
- SQL Server (Express or LocalDB) on Windows

### 1) Clone
```bash
git clone https://github.com/han-labs/student-management-system.git
```

### 2) Database
Choose one:

- **Script (recommended):** run `db/db_setup.sql` to create schema & seed data, then update the connection string.
- **Your own DB:** point the connection string to an existing SQL Server database.

### 3) Configuration
`App.config` contains the connection string, e.g.:
```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```
> For public repos, commit `App.config.example` (no secrets) and keep the real `App.config` untracked.

### 4) Run
Open `Day02.sln` in Visual Studio → **F5** (Start Debugging).

---

## Screenshots (quick view)
> Keep the README concise: include only 3–5 representative images. Put the rest in the `docs/` folder.

| Login & Verification | Student List | Statistics |
|---|---|---|
| ![Login](docs/images/login.png) | ![Students](docs/images/student-list.png) | ![Stats](docs/images/stats-gender.png) |

| Manage Courses | Transcript |
|---|---|
| ![Courses](docs/images/manage-courses.png) | ![Transcript](docs/images/transcript.png) |

> Add images to `docs/images/` and reference them as shown above.

---

## Notes
- Database files `*.mdf / *.ldf / *.bak` are **not** included to keep the repository small. Use scripts or your own DB.
- If you need to print/export, sample templates are included in the project forms.

## License
MIT — see `LICENSE`.

## Author
**Huỳnh Gia Hân**  
GitHub: [@han-labs](https://github.com/han-labs)

**Full Report (PDF):** If you have a PDF report, place it at `docs/Student-Management-Report.pdf`. Then readers can open it directly via: `docs/Student-Management-Report.pdf`.
