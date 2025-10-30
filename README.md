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

## Screenshots (quick view)

| Login & Sign-up | Manage Students | Statistics |
|---|---|---|
| ![Login](docs/images/login.png) ![Sign up](docs/images/signup.png) | ![Manage student](docs/images/manage-student.png) | ![Student stats](docs/images/result-stats.png) |

| Manage Courses | Transcript |
|---|---|
| ![Courses](docs/images/mange-course.png) | ![Transcript](docs/images/transcript.png) |

---

## Documentation
**Full Report (PDF):** [docs/report-student-mangament-system.pdf](report-student-mangament-system.pdf)

---

## Repository Status
This repository focuses on **source code and documentation**.  
Database setup scripts are **currently unavailable** (machine change). Running the app requires a SQL Server database with compatible schema. If needed, please contact the author.

## Author
**Huỳnh Gia Hân** 
**Email:** huynhgiahan680@gmail.com
**Phone/Zalo:** 0376103680
**GitHub:** [@han-labs](https://github.com/han-labs)
**Linked:** www.linkedin.com/in/huynh-gia-han


## License
MIT — see `LICENSE`.
