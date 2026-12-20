using System.Data;
using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    public partial class CustomerForm : Form
    {
        int userId;   // the logged-in customer

        public CustomerForm(int userId, string fullName)
        {
            InitializeComponent();
            Theme.Apply(this);   // UI style only (see Theme.cs)
            this.userId = userId;
            lblWelcome.Text = "Welcome, " + fullName;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadShowtimes();
            LoadMyBookings();
        }

        // ---------------- Tab 1: Movies & Showtimes ----------------

        void LoadShowtimes()
        {
            // Only future, not cancelled showtimes of active movies. LIKE is used for the search box.
            string sql =
                "SELECT s.ScreeningId, m.Title AS Movie, m.Genre, m.DurationMinutes AS Minutes, " +
                "       h.HallName AS Hall, s.StartAt AS [Start Time], s.BasePrice AS [Price (JOD)], m.Description " +
                "FROM Screenings s " +
                "JOIN Movies m ON m.MovieId = s.MovieId " +
                "JOIN Halls h ON h.HallId = s.HallId " +
                "WHERE s.IsCancelled = 0 AND m.IsActive = 1 AND s.StartAt > @Now AND m.Title LIKE @Search " +
                "ORDER BY s.StartAt";

            dgvShowtimes.DataSource = Db.GetTable(sql,
                new SqlParameter("@Now", DateTime.Now),
                new SqlParameter("@Search", "%" + txtSearch.Text.Trim() + "%"));

            dgvShowtimes.Columns["ScreeningId"].Visible = false;
            dgvShowtimes.Columns["Description"].Visible = false;
            dgvShowtimes.Columns["Start Time"].DefaultCellStyle.Format = "ddd dd/MM  HH:mm";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadShowtimes();
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadShowtimes();
        }

        private void dgvShowtimes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvShowtimes.CurrentRow != null)
            {
                lblDescription.Text = dgvShowtimes.CurrentRow.Cells["Movie"].Value + ": " +
                                      dgvShowtimes.CurrentRow.Cells["Description"].Value;
            }
        }

        private void btnBookSeats_Click(object sender, EventArgs e)
        {
            if (dgvShowtimes.CurrentRow == null)
            {
                MessageBox.Show("Please select a showtime first!");
                return;
            }

            int screeningId = Convert.ToInt32(dgvShowtimes.CurrentRow.Cells["ScreeningId"].Value);
            SeatsForm seatsForm = new SeatsForm(userId, screeningId);
            if (seatsForm.ShowDialog() == DialogResult.OK)
            {
                LoadMyBookings();
                tabControl1.SelectedTab = tabMyBookings;
            }
        }

        // ---------------- Tab 2: My Bookings ----------------

        void LoadMyBookings()
        {
            // STRING_AGG joins the seat names of one booking into one text, e.g. "A1, A2".
            string sql =
                "SELECT b.BookingId, b.BookingCode AS Code, m.Title AS Movie, h.HallName AS Hall, " +
                "       s.StartAt AS [Start Time], " +
                "       (SELECT STRING_AGG(st.RowLabel + CAST(st.SeatNumber AS NVARCHAR(5)), ', ') " +
                "        FROM BookingSeats bs JOIN Seats st ON st.SeatId = bs.SeatId " +
                "        WHERE bs.BookingId = b.BookingId) AS Seats, " +
                "       b.TotalAmount AS [Total (JOD)], b.Status " +
                "FROM Bookings b " +
                "JOIN Screenings s ON s.ScreeningId = b.ScreeningId " +
                "JOIN Movies m ON m.MovieId = s.MovieId " +
                "JOIN Halls h ON h.HallId = s.HallId " +
                "WHERE b.UserId = @UserId " +
                "ORDER BY s.StartAt DESC";

            dgvMyBookings.DataSource = Db.GetTable(sql, new SqlParameter("@UserId", userId));
            dgvMyBookings.Columns["BookingId"].Visible = false;
            dgvMyBookings.Columns["Start Time"].DefaultCellStyle.Format = "ddd dd/MM  HH:mm";
        }

        private void btnRefreshBookings_Click(object sender, EventArgs e)
        {
            LoadMyBookings();
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvMyBookings.CurrentRow == null)
            {
                MessageBox.Show("Please select a booking first!");
                return;
            }

            int bookingId = Convert.ToInt32(dgvMyBookings.CurrentRow.Cells["BookingId"].Value);
            string code = dgvMyBookings.CurrentRow.Cells["Code"].Value.ToString();

            if (MessageBox.Show("Cancel booking " + code + "? The money will be refunded.", "Cancel Booking",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            // A transaction: all 3 steps succeed together, or nothing is changed.
            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    // 1) Mark the booking as cancelled - only if it is mine, still confirmed, and the movie has not started.
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Bookings SET Status = 'Cancelled' " +
                        "WHERE BookingId = @BookingId AND UserId = @UserId AND Status = 'Confirmed' " +
                        "AND ScreeningId IN (SELECT ScreeningId FROM Screenings WHERE StartAt > @Now)", con, tran);
                    cmd.Parameters.AddWithValue("@BookingId", bookingId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("This booking cannot be cancelled (already cancelled or the movie has started).");
                        return;
                    }

                    // 2) Free the seats so other people can book them.
                    SqlCommand freeSeats = new SqlCommand(
                        "DELETE FROM SeatAllocations WHERE BookingSeatId IN " +
                        "(SELECT BookingSeatId FROM BookingSeats WHERE BookingId = @BookingId)", con, tran);
                    freeSeats.Parameters.AddWithValue("@BookingId", bookingId);
                    freeSeats.ExecuteNonQuery();

                    // 3) Refund the (simulated) payment.
                    SqlCommand refund = new SqlCommand(
                        "UPDATE Payments SET Status = 'Refunded' WHERE BookingId = @BookingId", con, tran);
                    refund.Parameters.AddWithValue("@BookingId", bookingId);
                    refund.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Booking cancelled and refunded.");
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Could not cancel: " + ex.Message);
                }
            }

            LoadMyBookings();
            LoadShowtimes();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
