# Hotel Reservation and Room Management System
**Team Hunters** - ASP.NET Core MVC + Entity Framework Core + MySQL + Bootstrap

## What you need
- Visual Studio 2022 (with the *ASP.NET and web development* workload) and the .NET 8 SDK
- MySQL Server 8 and MySQL Workbench
- Internet connection (Bootstrap and the validation scripts load from a CDN)

## Setup (5 steps)
1. **Create the database:** open `Database/hotel_db.sql` in MySQL Workbench and run the whole script.
   It creates `hotel_db`, 6 tables and sample data.
2. **Open the project:** double-click `HotelReservation.sln` in Visual Studio 2022.
3. **Set your MySQL password:** open `HotelReservation/appsettings.json` and replace
   `YOUR_MYSQL_PASSWORD` in the connection string (change `user=root` if you use another account).
4. **Restore packages:** Visual Studio does this automatically (package: Pomelo.EntityFrameworkCore.MySql).
5. **Run:** press **F5**. The browser opens the Login page.

## Login accounts (from the SQL script)
| Role | Username | Password |
|---|---|---|
| Manager | `manager` | `Manager@123` |
| Receptionist | `reception` | `Reception@123` |

The Manager can also manage Rooms and Room Types. The Receptionist handles guests, reservations, check-in/out and payments.

## Folder structure
```
HotelReservation/
  Controllers/   Account, Home, Guests, RoomTypes, Rooms, Reservations, Payments
  Models/        User, RoomType, Room, Guest, Reservation, Payment  (with validation attributes)
  ViewModels/    LoginViewModel, DashboardViewModel, AvailabilityViewModel
  Data/          AppDbContext (EF Core)
  Helpers/       PasswordHelper (SHA-256 hash)
  Views/         Razor views, _Layout, partial views
  wwwroot/css/   site.css
Database/        hotel_db.sql
```

## Business rules implemented
- Overlap check: existing.CheckIn < new.CheckOut AND existing.CheckOut > new.CheckIn (cancelled reservations ignored)
- Total cost = nights x room rate per night
- Check-in only for Confirmed reservations, not before the check-in date; room becomes Occupied
- Check-out only when the bill is fully Paid; room becomes Available
- A guest/room/room type with related records cannot be deleted

## Troubleshooting
- *Unable to connect to any of the specified MySQL hosts* - MySQL is not running, or the password/port in `appsettings.json` is wrong.
- *Unknown database 'hotel_db'* - run the SQL script first.
- If your MySQL version is not 8.0.36, the app still works; the version in `Program.cs` is only used to pick SQL syntax.
