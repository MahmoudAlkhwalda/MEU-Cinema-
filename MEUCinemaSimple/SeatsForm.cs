using System.Data;
using Microsoft.Data.SqlClient;

namespace MEUCinemaSimple
{
    public partial class SeatsForm : Form
    {
        const decimal VipExtra = 2;   // VIP seats cost 2 JOD more
        const int MaxSeats = 8;       // max seats in one booking

        int userId;
        int screeningId;
        int hallId;
        decimal basePrice;

        // The seat buttons the customer clicked (selected).
        List<Button> selectedSeats = new List<Button>();

        public SeatsForm(int userId, int screeningId)
        {
            InitializeComponent();
            Theme.Apply(this);   // UI style only (see Theme.cs)
            this.userId = userId;
            this.screeningId = screeningId;
        }

        private void SeatsForm_Load(object sender, EventArgs e)
        {
            DataTable info = Db.GetTable(
                "SELECT s.HallId, s.BasePrice, s.StartAt, m.Title, h.HallName " +
                "FROM Screenings s JOIN Movies m ON m.MovieId = s.MovieId JOIN Halls h ON h.HallId = s.HallId " +
                "WHERE s.ScreeningId = @Id",
                new SqlParameter("@Id", screeningId));

            DataRow row = info.Rows[0];
            hallId = Convert.ToInt32(row["HallId"]);
            basePrice = Convert.ToDecimal(row["BasePrice"]);
            DateTime start = Convert.ToDateTime(row["StartAt"]);

            lblMovieInfo.Text = row["Title"] + "  |  " + row["HallName"] + "  |  " +
                                start.ToString("dddd dd/MM/yyyy  HH:mm") + "  |  " + basePrice.ToString("0.00") + " JOD";

            LoadSeats();
        }

        // Draws one button for every seat in the hall.
        void LoadSeats()
        {
            panelSeats.Controls.Clear();
            selectedSeats.Clear();
            UpdateTotal();

            // LEFT JOIN: if a seat has a row in SeatAllocations for this screening, it is already booked.
            DataTable seats = Db.GetTable(
                "SELECT st.SeatId, st.RowLabel, st.SeatNumber, st.Category, " +
                "       CASE WHEN a.SeatId IS NULL THEN 0 ELSE 1 END AS IsBooked " +
                "FROM Seats st " +
                "LEFT JOIN SeatAllocations a ON a.SeatId = st.SeatId AND a.ScreeningId = @ScreeningId " +
                "WHERE st.HallId = @HallId AND st.IsEnabled = 1 " +
                "ORDER BY st.RowLabel, st.SeatNumber",
                new SqlParameter("@ScreeningId", screeningId),
                new SqlParameter("@HallId", hallId));

            string lastRow = "";
            int y = -40;

            foreach (DataRow seat in seats.Rows)
            {
                string rowLabel = seat["RowLabel"].ToString();
                int number = Convert.ToInt32(seat["SeatNumber"]);

                // New row -> move down and write the row letter on the left.
                if (rowLabel != lastRow)
                {
                    y += 40;
                    lastRow = rowLabel;

                    Label lblRow = new Label();
                    lblRow.Text = rowLabel;
                    lblRow.Location = new Point(0, y + 9);
                    lblRow.AutoSize = true;
                    panelSeats.Controls.Add(lblRow);
                }

                Button btn = new Button();
                btn.Text = rowLabel + number;
                btn.Size = new Size(50, 34);
                btn.Location = new Point(25 + (number - 1) * 55, y);
                btn.Tag = seat;                       // keep the seat data inside the button
                btn.FlatStyle = FlatStyle.Flat;
                btn.Click += Seat_Click;

                if (Convert.ToInt32(seat["IsBooked"]) == 1)
                {
                    btn.BackColor = Color.Gray;
                    btn.ForeColor = Color.White;
                    btn.Enabled = false;              // booked seats cannot be clicked
                }
                else
                {
                    btn.BackColor = GetSeatColor(seat["Category"].ToString());
                }

                panelSeats.Controls.Add(btn);
            }
        }

        Color GetSeatColor(string category)
        {
            if (category == "VIP")
            {
                return Color.Gold;
            }
            else if (category == "Accessible")
            {
                return Color.LightBlue;
            }
            else
            {
                return Color.LightGreen;
            }
        }

        decimal GetSeatPrice(string category)
        {
            if (category == "VIP")
            {
                return basePrice + VipExtra;
            }
            return basePrice;
        }

        // All seat buttons use this one event (like the calculator buttons in Lab 2).
        private void Seat_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            DataRow seat = (DataRow)btn.Tag;

            if (selectedSeats.Contains(btn))
            {
                selectedSeats.Remove(btn);
                btn.BackColor = GetSeatColor(seat["Category"].ToString());
                btn.ForeColor = Color.Black;
            }
            else
            {
                if (selectedSeats.Count >= MaxSeats)
                {
                    MessageBox.Show("You can book up to " + MaxSeats + " seats at a time.");
                    return;
                }
                selectedSeats.Add(btn);
                btn.BackColor = Color.DodgerBlue;
                btn.ForeColor = Color.White;
            }

            UpdateTotal();
        }

        decimal UpdateTotal()
        {
            decimal total = 0;
            string names = "";

            foreach (Button btn in selectedSeats)
            {
                DataRow seat = (DataRow)btn.Tag;
                total += GetSeatPrice(seat["Category"].ToString());
                names += btn.Text + "  ";
            }

            if (names == "")
            {
                names = "none";
            }
            lblSelectedSeats.Text = "Selected seats: " + names;
            lblTotal.Text = "Total: " + total.ToString("0.00") + " JOD";
            return total;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Please select at least one seat!");
                return;
            }

            decimal total = UpdateTotal();
            string method;
            if (rbCard.Checked)
            {
                method = "CardSimulation";
            }
            else
            {
                method = "CashSimulation";
            }

            if (MessageBox.Show("Pay " + total.ToString("0.00") + " JOD for " + selectedSeats.Count + " seat(s)?",
                    "Confirm Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            string bookingCode = "MEU-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            // A transaction: Booking + BookingSeats + SeatAllocations + Payment are saved together.
            // If anything fails (for example someone else took the seat), nothing is saved.
            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();
                try
                {
                    // 0) Make sure the showtime is still open.
                    SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Screenings WHERE ScreeningId = @Id AND IsCancelled = 0 AND StartAt > @Now",
                        con, tran);
                    check.Parameters.AddWithValue("@Id", screeningId);
                    check.Parameters.AddWithValue("@Now", DateTime.Now);
                    if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                    {
                        tran.Rollback();
                        MessageBox.Show("Sorry, this showtime is no longer available.");
                        return;
                    }

                    // 1) The booking itself. SCOPE_IDENTITY() gives us the new BookingId.
                    SqlCommand bookingCmd = new SqlCommand(
                        "INSERT INTO Bookings (BookingCode, UserId, ScreeningId, CreatedAt, TotalAmount, Status) " +
                        "VALUES (@Code, @UserId, @ScreeningId, @Now, @Total, 'Confirmed'); " +
                        "SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tran);
                    bookingCmd.Parameters.AddWithValue("@Code", bookingCode);
                    bookingCmd.Parameters.AddWithValue("@UserId", userId);
                    bookingCmd.Parameters.AddWithValue("@ScreeningId", screeningId);
                    bookingCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    bookingCmd.Parameters.AddWithValue("@Total", total);
                    int bookingId = (int)bookingCmd.ExecuteScalar();

                    // 2) Every selected seat.
                    foreach (Button btn in selectedSeats)
                    {
                        DataRow seat = (DataRow)btn.Tag;
                        int seatId = Convert.ToInt32(seat["SeatId"]);

                        SqlCommand seatCmd = new SqlCommand(
                            "INSERT INTO BookingSeats (BookingId, SeatId, UnitPrice) VALUES (@BookingId, @SeatId, @Price); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", con, tran);
                        seatCmd.Parameters.AddWithValue("@BookingId", bookingId);
                        seatCmd.Parameters.AddWithValue("@SeatId", seatId);
                        seatCmd.Parameters.AddWithValue("@Price", GetSeatPrice(seat["Category"].ToString()));
                        int bookingSeatId = (int)seatCmd.ExecuteScalar();

                        // This insert FAILS if the seat is already taken for this screening (primary key).
                        SqlCommand allocCmd = new SqlCommand(
                            "INSERT INTO SeatAllocations (ScreeningId, SeatId, HallId, BookingSeatId) " +
                            "VALUES (@ScreeningId, @SeatId, @HallId, @BookingSeatId)", con, tran);
                        allocCmd.Parameters.AddWithValue("@ScreeningId", screeningId);
                        allocCmd.Parameters.AddWithValue("@SeatId", seatId);
                        allocCmd.Parameters.AddWithValue("@HallId", hallId);
                        allocCmd.Parameters.AddWithValue("@BookingSeatId", bookingSeatId);
                        allocCmd.ExecuteNonQuery();
                    }

                    // 3) The payment (simulation only - no real card).
                    SqlCommand payCmd = new SqlCommand(
                        "INSERT INTO Payments (BookingId, Amount, Method, Status, ProcessedAt) " +
                        "VALUES (@BookingId, @Amount, @Method, 'Paid', @Now)", con, tran);
                    payCmd.Parameters.AddWithValue("@BookingId", bookingId);
                    payCmd.Parameters.AddWithValue("@Amount", total);
                    payCmd.Parameters.AddWithValue("@Method", method);
                    payCmd.Parameters.AddWithValue("@Now", DateTime.Now);
                    payCmd.ExecuteNonQuery();

                    tran.Commit();
                    MessageBox.Show("Booking confirmed!\n\nYour booking code: " + bookingCode +
                                    "\nTotal paid: " + total.ToString("0.00") + " JOD");
                    DialogResult = DialogResult.OK;
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    if (ex.Number == 2627)   // 2627 = primary key / unique violation
                    {
                        MessageBox.Show("Sorry, one of your seats was just booked by someone else. Please choose again.");
                        LoadSeats();
                    }
                    else
                    {
                        MessageBox.Show("Booking failed: " + ex.Message);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
