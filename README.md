# MEU CINEMA (simple version)

A cinema ticket booking app: C# Windows Forms (.NET 8) + SQL Server LocalDB.

## How to run

1. Open `MEUCinemaSimple.sln` in Visual Studio Community.
2. Press **F5**.

The first time it runs, the program creates the database `MEUCinemaSimpleDB`
from `Database/MEUCinemaSimpleDB.sql`. You need **SQL Server Express LocalDB**
installed (it comes with the Visual Studio "Data storage and processing" workload,
or as a separate Microsoft installer).

### Demo accounts

| Role     | Email                    | Password       |
|----------|--------------------------|----------------|
| Admin    | admin@meucinema.com      | Admin@123      |
| Staff    | staff@meucinema.com      | Staff@123      |
| Customer | customer@meucinema.com   | Customer@123   |

> **Warning:** these passwords are for the local demo only. Never use them on a real server.
> New customers can create their own account with **Create Account**.

## The forms

| Form | What it does |
|------|--------------|
| `LoginForm` | Email + password. Opens `CustomerForm` or `AdminForm` depending on the role. |
| `RegisterForm` | Creates a new **Customer** account (checks empty fields, email, password rules, duplicates). |
| `CustomerForm` | Tab 1: list and search upcoming showtimes, then **Book Seats**. Tab 2: my bookings, **Cancel Booking**. |
| `SeatsForm` | Seat map made of buttons (one click event for all seats, like the calculator in Lab 2). Shows the total, payment type (Cash / Card simulation) and saves the booking. |
| `AdminForm` | Tabs: **Movies** (add / update / delete), **Halls** (add a hall, seats are created automatically), **Screenings** (add / cancel), **Bookings & Reports** (all bookings, total revenue, revenue by movie). |

Other files:

- `Db.cs`: a small helper with the connection string and 3 methods: `GetTable` (SELECT), `Execute` (INSERT/UPDATE/DELETE), `GetValue` (one value). It also creates the database on the first run.
- `PasswordHelper.cs`: hashes passwords (PBKDF2 + random salt) and checks them at login.
- `Theme.cs` and the screen layouts in the `.Designer.cs` files: **UI/UX only, made with AI help** (UI design is not
  part of the course). The look uses the Middle East University colors: a maroon header, a light background, white
  rounded cards, red main buttons, colored status badges, and a seat map with a curved screen.
  Each form calls it with one line, `Theme.Apply(this);`. In the Designer, some controls have a `Tag` such as
  `"primary"`, `"card"` or `"title"`; that word tells `Theme.cs` how to draw the control. Delete the line and the
  form goes back to the normal Windows look; the logic does not change.

## Database tables

This uses the course starter schema (`Database/MEUCinemaSimpleDB.sql`):

`Users`, `Movies`, `Halls`, `Seats`, `Screenings`, `Bookings`, `BookingSeats`, `SeatAllocations`, `Payments`.

- **Booking** = one purchase (code, customer, showtime, total, status).
- **BookingSeats** = the seats inside that booking, with the price of each seat.
- **SeatAllocations** = "this seat is taken for this screening". Its primary key is `(ScreeningId, SeatId)`.
- **Payments** = simulated payment (`CashSimulation` / `CardSimulation`), `Paid` or `Refunded`.

## Points to explain in the discussion

1. **SQL parameters.** User text is never glued into SQL. We use `@Email`, `@Title` … with `SqlParameter`, which protects against SQL injection.
2. **Passwords.** We save `salt:hash`, never the real password. At login we hash the typed password with the same salt and compare.
3. **Transactions.** Booking saves 4 things (Booking, BookingSeats, SeatAllocations, Payment). They are all inside one `SqlTransaction`: if one fails, `Rollback()` cancels everything.
4. **No double booking.** If two customers pick the same seat at the same time, the second `INSERT INTO SeatAllocations` fails because of the primary key (error 2627). We roll back and show "seat was just booked by someone else".
5. **No overlapping shows.** Two shows in the same hall overlap if `other.Start < my.End AND other.End > my.Start`. We also keep a 15-minute cleaning gap.
6. **Roles.** Customers can only see their own bookings (`WHERE UserId = @UserId`). Staff can manage screenings and see reports, but only Admin can change movies and halls. This is checked inside the button code (`IsAdmin()`), not only by hiding buttons.
7. **Cancel rules.** A customer can cancel only before the movie starts. Seats are freed and the payment becomes `Refunded`. Cancelling a whole screening refunds every booking in it.
8. **Prices.** VIP seats cost the base price + 2 JOD. The total is calculated from prices loaded from the database.

## Suggested team split (4 members)

| Member | Part |
|--------|------|
| 1 | Database script + `Db.cs` + `LoginForm` / `RegisterForm` / `PasswordHelper` |
| 2 | `CustomerForm` (showtimes, search, my bookings, cancel) |
| 3 | `SeatsForm` (seat map, total, booking transaction, payment) |
| 4 | `AdminForm` (movies, halls, screenings, reports) |

## Limitations (on purpose, to keep it simple)

- No real payment: payment is only a simulation.
- Admin/Staff accounts are added in the database script, not from the app.
- Times use the computer's local time.
- The screening overlap check runs before the insert without locking; that is fine for one admin at a time.
