using System.Data;
using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    public partial class AdminForm : Form
    {
        const int CleaningMinutes = 15;   // gap between two shows in the same hall

        string role;              // "Admin" or "Staff"
        int selectedMovieId = 0;  // the movie clicked in the grid (0 = none)

        public AdminForm(string fullName, string role)
        {
            InitializeComponent();
            Theme.Apply(this);   // UI style only (see Theme.cs)
            this.role = role;
            lblWelcome.Text = "Welcome, " + fullName + " (" + role + ")";
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            dtpStart.Value = DateTime.Today.AddDays(1).AddHours(18);   // tomorrow 18:00
            LoadMovies();
            LoadHalls();
            LoadComboBoxes();
            LoadScreenings();
            LoadReport();
        }

        // Staff can manage screenings and see reports, but only Admin can change movies and halls.
        // We check this in the button code itself, not only by hiding buttons.
        bool IsAdmin()
        {
            if (role == "Admin")
            {
                return true;
            }
            MessageBox.Show("Only the Admin can do this.");
            return false;
        }

        // =============================== Movies ===============================

        void LoadMovies()
        {
            dgvMovies.DataSource = Db.GetTable(
                "SELECT MovieId AS Id, Title, Genre, DurationMinutes AS Minutes, IsActive AS Active, Description " +
                "FROM Movies ORDER BY Title");
            dgvMovies.Columns["Description"].Visible = false;
        }

        private void dgvMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;   // header clicked
            }

            DataGridViewRow row = dgvMovies.Rows[e.RowIndex];
            selectedMovieId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTitle.Text = row.Cells["Title"].Value.ToString();
            txtGenre.Text = row.Cells["Genre"].Value.ToString();
            numDuration.Value = Convert.ToInt32(row.Cells["Minutes"].Value);
            txtDescription.Text = row.Cells["Description"].Value.ToString();
            chkActive.Checked = Convert.ToBoolean(row.Cells["Active"].Value);
        }

        bool MovieInputIsValid()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtGenre.Text))
            {
                MessageBox.Show("Please enter the title and the genre!");
                return false;
            }
            return true;
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (!IsAdmin() || !MovieInputIsValid())
            {
                return;
            }

            Db.Execute(
                "INSERT INTO Movies (Title, Genre, Description, DurationMinutes, IsActive) " +
                "VALUES (@Title, @Genre, @Description, @Duration, @Active)",
                new SqlParameter("@Title", txtTitle.Text.Trim()),
                new SqlParameter("@Genre", txtGenre.Text.Trim()),
                new SqlParameter("@Description", txtDescription.Text.Trim()),
                new SqlParameter("@Duration", (int)numDuration.Value),
                new SqlParameter("@Active", chkActive.Checked));

            MessageBox.Show("Movie added!");
            ClearMovieFields();
            LoadMovies();
            LoadComboBoxes();
        }

        private void btnUpdateMovie_Click(object sender, EventArgs e)
        {
            if (!IsAdmin() || !MovieInputIsValid())
            {
                return;
            }
            if (selectedMovieId == 0)
            {
                MessageBox.Show("Please select a movie from the table first!");
                return;
            }

            Db.Execute(
                "UPDATE Movies SET Title = @Title, Genre = @Genre, Description = @Description, " +
                "DurationMinutes = @Duration, IsActive = @Active WHERE MovieId = @Id",
                new SqlParameter("@Title", txtTitle.Text.Trim()),
                new SqlParameter("@Genre", txtGenre.Text.Trim()),
                new SqlParameter("@Description", txtDescription.Text.Trim()),
                new SqlParameter("@Duration", (int)numDuration.Value),
                new SqlParameter("@Active", chkActive.Checked),
                new SqlParameter("@Id", selectedMovieId));

            MessageBox.Show("Movie updated!");
            ClearMovieFields();
            LoadMovies();
            LoadComboBoxes();
            LoadScreenings();
        }

        private void btnDeleteMovie_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                return;
            }
            if (selectedMovieId == 0)
            {
                MessageBox.Show("Please select a movie from the table first!");
                return;
            }
            if (MessageBox.Show("Delete this movie?", "Delete", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Db.Execute("DELETE FROM Movies WHERE MovieId = @Id", new SqlParameter("@Id", selectedMovieId));
                MessageBox.Show("Movie deleted!");
                ClearMovieFields();
                LoadMovies();
                LoadComboBoxes();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)   // 547 = foreign key: the movie is used by screenings
                {
                    MessageBox.Show("This movie has screenings, so it cannot be deleted.\nUntick 'Active' and press Update to hide it instead.");
                }
                else
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnClearMovie_Click(object sender, EventArgs e)
        {
            ClearMovieFields();
        }

        void ClearMovieFields()
        {
            selectedMovieId = 0;
            txtTitle.Clear();
            txtGenre.Clear();
            txtDescription.Clear();
            numDuration.Value = 90;
            chkActive.Checked = true;
        }

        // =============================== Halls ===============================

        void LoadHalls()
        {
            dgvHalls.DataSource = Db.GetTable(
                "SELECT h.HallId AS Id, h.HallName AS Hall, COUNT(s.SeatId) AS Seats, " +
                "       SUM(CASE WHEN s.Category = 'VIP' THEN 1 ELSE 0 END) AS [VIP Seats], h.IsActive AS Active " +
                "FROM Halls h LEFT JOIN Seats s ON s.HallId = h.HallId " +
                "GROUP BY h.HallId, h.HallName, h.IsActive ORDER BY h.HallName");
        }

        private void btnAddHall_Click(object sender, EventArgs e)
        {
            if (!IsAdmin())
            {
                return;
            }

            string hallName = txtHallName.Text.Trim();
            int rows = (int)numRows.Value;
            int seatsPerRow = (int)numSeatsPerRow.Value;
            int vipRows = (int)numVipRows.Value;

            if (hallName == "")
            {
                MessageBox.Show("Please enter the hall name!");
                return;
            }
            if (vipRows > rows)
            {
                MessageBox.Show("VIP rows cannot be more than the number of rows!");
                return;
            }

            int count = Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM Halls WHERE HallName = @Name",
                new SqlParameter("@Name", hallName)));
            if (count > 0)
            {
                MessageBox.Show("A hall with this name already exists!");
                return;
            }

            // Hall + all its seats are saved in one transaction.
            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand hallCmd = new SqlCommand(
                        "INSERT INTO Halls (HallName) VALUES (@Name); SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tran);
                    hallCmd.Parameters.AddWithValue("@Name", hallName);
                    int hallId = (int)hallCmd.ExecuteScalar();

                    for (int r = 0; r < rows; r++)
                    {
                        string rowLabel = ((char)('A' + r)).ToString();          // A, B, C ...
                        string category = "Standard";
                        if (r >= rows - vipRows)
                        {
                            category = "VIP";                                     // the back rows are VIP
                        }

                        for (int n = 1; n <= seatsPerRow; n++)
                        {
                            SqlCommand seatCmd = new SqlCommand(
                                "INSERT INTO Seats (HallId, RowLabel, SeatNumber, Category) VALUES (@HallId, @Row, @Number, @Category)",
                                con, tran);
                            seatCmd.Parameters.AddWithValue("@HallId", hallId);
                            seatCmd.Parameters.AddWithValue("@Row", rowLabel);
                            seatCmd.Parameters.AddWithValue("@Number", n);
                            seatCmd.Parameters.AddWithValue("@Category", category);
                            seatCmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    MessageBox.Show("Hall added with " + (rows * seatsPerRow) + " seats!");
                    txtHallName.Clear();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            LoadHalls();
            LoadComboBoxes();
        }

        // =============================== Screenings ===============================

        void LoadComboBoxes()
        {
            cmbMovie.DisplayMember = "Title";
            cmbMovie.ValueMember = "MovieId";
            cmbMovie.DataSource = Db.GetTable("SELECT MovieId, Title FROM Movies WHERE IsActive = 1 ORDER BY Title");

            cmbHall.DisplayMember = "HallName";
            cmbHall.ValueMember = "HallId";
            cmbHall.DataSource = Db.GetTable("SELECT HallId, HallName FROM Halls WHERE IsActive = 1 ORDER BY HallName");
        }

        void LoadScreenings()
        {
            dgvScreenings.DataSource = Db.GetTable(
                "SELECT s.ScreeningId AS Id, m.Title AS Movie, h.HallName AS Hall, s.StartAt AS Start, s.EndAt AS [End], " +
                "       s.BasePrice AS Price, s.IsCancelled AS Cancelled, " +
                "       (SELECT COUNT(*) FROM SeatAllocations a WHERE a.ScreeningId = s.ScreeningId) AS [Seats Sold] " +
                "FROM Screenings s " +
                "JOIN Movies m ON m.MovieId = s.MovieId " +
                "JOIN Halls h ON h.HallId = s.HallId " +
                "ORDER BY s.StartAt DESC");
            dgvScreenings.Columns["Start"].DefaultCellStyle.Format = "ddd dd/MM  HH:mm";
            dgvScreenings.Columns["End"].DefaultCellStyle.Format = "HH:mm";
        }

        private void btnAddScreening_Click(object sender, EventArgs e)
        {
            if (cmbMovie.SelectedValue == null || cmbHall.SelectedValue == null)
            {
                MessageBox.Show("Please choose a movie and a hall!");
                return;
            }

            DateTime start = dtpStart.Value;
            if (start <= DateTime.Now)
            {
                MessageBox.Show("The start time must be in the future!");
                return;
            }

            int movieId = Convert.ToInt32(cmbMovie.SelectedValue);
            int hallId = Convert.ToInt32(cmbHall.SelectedValue);
            int duration = Convert.ToInt32(Db.GetValue("SELECT DurationMinutes FROM Movies WHERE MovieId = @Id",
                new SqlParameter("@Id", movieId)));
            DateTime end = start.AddMinutes(duration);

            // Two shows overlap if: other.Start < my.End AND other.End > my.Start.
            // We add the cleaning gap on both sides.
            int overlaps = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM Screenings " +
                "WHERE HallId = @HallId AND IsCancelled = 0 AND StartAt < @End AND EndAt > @Start",
                new SqlParameter("@HallId", hallId),
                new SqlParameter("@Start", start.AddMinutes(-CleaningMinutes)),
                new SqlParameter("@End", end.AddMinutes(CleaningMinutes))));

            if (overlaps > 0)
            {
                MessageBox.Show("This hall is busy at that time! (Remember the " + CleaningMinutes + "-minute cleaning gap.)");
                return;
            }

            Db.Execute(
                "INSERT INTO Screenings (MovieId, HallId, StartAt, EndAt, BasePrice) VALUES (@MovieId, @HallId, @Start, @End, @Price)",
                new SqlParameter("@MovieId", movieId),
                new SqlParameter("@HallId", hallId),
                new SqlParameter("@Start", start),
                new SqlParameter("@End", end),
                new SqlParameter("@Price", numPrice.Value));

            MessageBox.Show("Screening added! It ends at " + end.ToString("HH:mm") + ".");
            LoadScreenings();
        }

        private void btnCancelScreening_Click(object sender, EventArgs e)
        {
            if (dgvScreenings.CurrentRow == null)
            {
                MessageBox.Show("Please select a screening first!");
                return;
            }

            int screeningId = Convert.ToInt32(dgvScreenings.CurrentRow.Cells["Id"].Value);
            int sold = Convert.ToInt32(dgvScreenings.CurrentRow.Cells["Seats Sold"].Value);

            if (MessageBox.Show("Cancel this screening? " + sold + " sold seat(s) will be refunded.", "Cancel Screening",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Screenings SET IsCancelled = 1 WHERE ScreeningId = @Id AND IsCancelled = 0 AND StartAt > @Now",
                        con, tran);
                    cmd.Parameters.AddWithValue("@Id", screeningId);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("This screening is already cancelled or has already started.");
                        return;
                    }

                    // Refund the payments, cancel the bookings, and free the seats.
                    SqlCommand refund = new SqlCommand(
                        "UPDATE Payments SET Status = 'Refunded' WHERE BookingId IN " +
                        "(SELECT BookingId FROM Bookings WHERE ScreeningId = @Id AND Status = 'Confirmed')", con, tran);
                    refund.Parameters.AddWithValue("@Id", screeningId);
                    refund.ExecuteNonQuery();

                    SqlCommand cancelBookings = new SqlCommand(
                        "UPDATE Bookings SET Status = 'Cancelled' WHERE ScreeningId = @Id AND Status = 'Confirmed'", con, tran);
                    cancelBookings.Parameters.AddWithValue("@Id", screeningId);
                    cancelBookings.ExecuteNonQuery();

                    SqlCommand freeSeats = new SqlCommand("DELETE FROM SeatAllocations WHERE ScreeningId = @Id", con, tran);
                    freeSeats.Parameters.AddWithValue("@Id", screeningId);
                    freeSeats.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Screening cancelled.");
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            LoadScreenings();
            LoadReport();
        }

        // =============================== Bookings & Reports ===============================

        void LoadReport()
        {
            dgvAllBookings.DataSource = Db.GetTable(
                "SELECT b.BookingCode AS Code, u.FullName AS Customer, m.Title AS Movie, s.StartAt AS [Show Time], " +
                "       (SELECT COUNT(*) FROM BookingSeats bs WHERE bs.BookingId = b.BookingId) AS Seats, " +
                "       b.TotalAmount AS [Total (JOD)], b.Status, p.Method AS Payment, p.Status AS [Payment Status] " +
                "FROM Bookings b " +
                "JOIN Users u ON u.UserId = b.UserId " +
                "JOIN Screenings s ON s.ScreeningId = b.ScreeningId " +
                "JOIN Movies m ON m.MovieId = s.MovieId " +
                "LEFT JOIN Payments p ON p.BookingId = b.BookingId " +
                "ORDER BY b.BookingId DESC");
            dgvAllBookings.Columns["Show Time"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            decimal revenue = Convert.ToDecimal(Db.GetValue(
                "SELECT ISNULL(SUM(TotalAmount), 0) FROM Bookings WHERE Status = 'Confirmed'"));
            int tickets = Convert.ToInt32(Db.GetValue(
                "SELECT COUNT(*) FROM BookingSeats bs JOIN Bookings b ON b.BookingId = bs.BookingId WHERE b.Status = 'Confirmed'"));

            lblTotalRevenue.Text = "Total revenue: " + revenue.ToString("0.00") + " JOD";
            lblTicketsSold.Text = "Tickets sold: " + tickets;

            // Revenue for each movie (only confirmed bookings count).
            dgvReport.DataSource = Db.GetTable(
                "SELECT m.Title AS Movie, COUNT(bs.BookingSeatId) AS Tickets, ISNULL(SUM(bs.UnitPrice), 0) AS [Revenue (JOD)] " +
                "FROM Movies m " +
                "LEFT JOIN Screenings s ON s.MovieId = m.MovieId " +
                "LEFT JOIN Bookings b ON b.ScreeningId = s.ScreeningId AND b.Status = 'Confirmed' " +
                "LEFT JOIN BookingSeats bs ON bs.BookingId = b.BookingId " +
                "GROUP BY m.Title " +
                "ORDER BY [Revenue (JOD)] DESC");
        }

        private void btnRefreshReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
