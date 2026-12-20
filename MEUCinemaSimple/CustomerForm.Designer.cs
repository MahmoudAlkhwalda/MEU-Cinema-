namespace MEUCinemaSimple
{
    partial class CustomerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblAppName = new Label();
            lblAppSection = new Label();
            lblWelcome = new Label();
            btnLogout = new Button();
            tabControl1 = new TabControl();
            tabShowtimes = new TabPage();
            lblShowtimesTitle = new Label();
            lblShowtimesSub = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            cardShowtimes = new Panel();
            dgvShowtimes = new DataGridView();
            cardDetails = new Panel();
            lblDescriptionCaption = new Label();
            lblDescription = new Label();
            btnBookSeats = new Button();
            tabMyBookings = new TabPage();
            lblMyBookingsTitle = new Label();
            lblCancelRule = new Label();
            btnRefreshBookings = new Button();
            btnCancelBooking = new Button();
            cardMyBookings = new Panel();
            dgvMyBookings = new DataGridView();
            panelHeader.SuspendLayout();
            tabControl1.SuspendLayout();
            tabShowtimes.SuspendLayout();
            cardShowtimes.SuspendLayout();
            cardDetails.SuspendLayout();
            tabMyBookings.SuspendLayout();
            cardMyBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShowtimes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblAppName);
            panelHeader.Controls.Add(lblAppSection);
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1120, 64);
            panelHeader.TabIndex = 0;
            panelHeader.Tag = "header-panel";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Location = new Point(24, 18);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(70, 15);
            lblAppName.TabIndex = 0;
            lblAppName.Tag = "header-title";
            lblAppName.Text = "MEU CINEMA";
            // 
            // lblAppSection
            // 
            lblAppSection.AutoSize = true;
            lblAppSection.Location = new Point(160, 23);
            lblAppSection.Name = "lblAppSection";
            lblAppSection.Size = new Size(56, 15);
            lblAppSection.TabIndex = 1;
            lblAppSection.Tag = "header-muted";
            lblAppSection.Text = "Customer";
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWelcome.Location = new Point(586, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(390, 24);
            lblWelcome.TabIndex = 2;
            lblWelcome.Tag = "header-text";
            lblWelcome.Text = "Welcome";
            lblWelcome.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Location = new Point(996, 14);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 36);
            btnLogout.TabIndex = 3;
            btnLogout.Tag = "header";
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabShowtimes);
            tabControl1.Controls.Add(tabMyBookings);
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Location = new Point(24, 80);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1072, 604);
            tabControl1.TabIndex = 1;
            // 
            // tabShowtimes
            // 
            tabShowtimes.Controls.Add(lblShowtimesTitle);
            tabShowtimes.Controls.Add(lblShowtimesSub);
            tabShowtimes.Controls.Add(txtSearch);
            tabShowtimes.Controls.Add(btnSearch);
            tabShowtimes.Controls.Add(btnShowAll);
            tabShowtimes.Controls.Add(cardShowtimes);
            tabShowtimes.Controls.Add(cardDetails);
            tabShowtimes.Controls.Add(btnBookSeats);
            tabShowtimes.Location = new Point(4, 24);
            tabShowtimes.Name = "tabShowtimes";
            tabShowtimes.Padding = new Padding(3);
            tabShowtimes.Size = new Size(1064, 576);
            tabShowtimes.TabIndex = 0;
            tabShowtimes.Text = "Movies & Showtimes";
            tabShowtimes.UseVisualStyleBackColor = true;
            // 
            // lblShowtimesTitle
            // 
            lblShowtimesTitle.AutoSize = true;
            lblShowtimesTitle.Location = new Point(4, 4);
            lblShowtimesTitle.Name = "lblShowtimesTitle";
            lblShowtimesTitle.Size = new Size(77, 15);
            lblShowtimesTitle.TabIndex = 0;
            lblShowtimesTitle.Tag = "title";
            lblShowtimesTitle.Text = "Now Showing";
            // 
            // lblShowtimesSub
            // 
            lblShowtimesSub.AutoSize = true;
            lblShowtimesSub.Location = new Point(6, 40);
            lblShowtimesSub.Name = "lblShowtimesSub";
            lblShowtimesSub.Size = new Size(273, 15);
            lblShowtimesSub.TabIndex = 1;
            lblShowtimesSub.Tag = "subtitle";
            lblShowtimesSub.Text = "Pick a showtime, then press Book Seats.";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Location = new Point(636, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search movies...";
            txtSearch.Size = new Size(240, 23);
            txtSearch.TabIndex = 2;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(884, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(84, 36);
            btnSearch.TabIndex = 3;
            btnSearch.Tag = "secondary";
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowAll.Location = new Point(976, 12);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(84, 36);
            btnShowAll.TabIndex = 4;
            btnShowAll.Tag = "secondary";
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // cardShowtimes
            // 
            cardShowtimes.Controls.Add(dgvShowtimes);
            cardShowtimes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardShowtimes.Location = new Point(4, 64);
            cardShowtimes.Name = "cardShowtimes";
            cardShowtimes.Padding = new Padding(8);
            cardShowtimes.Size = new Size(1056, 420);
            cardShowtimes.TabIndex = 5;
            cardShowtimes.Tag = "card";
            // 
            // dgvShowtimes
            // 
            dgvShowtimes.AllowUserToAddRows = false;
            dgvShowtimes.AllowUserToDeleteRows = false;
            dgvShowtimes.AllowUserToResizeRows = false;
            dgvShowtimes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvShowtimes.BackgroundColor = Color.White;
            dgvShowtimes.Dock = DockStyle.Fill;
            dgvShowtimes.MultiSelect = false;
            dgvShowtimes.Name = "dgvShowtimes";
            dgvShowtimes.ReadOnly = true;
            dgvShowtimes.RowHeadersVisible = false;
            dgvShowtimes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShowtimes.TabIndex = 0;
            dgvShowtimes.Tag = "empty:No upcoming showtimes right now.";
            dgvShowtimes.SelectionChanged += dgvShowtimes_SelectionChanged;
            // 
            // cardDetails
            // 
            cardDetails.Controls.Add(lblDescriptionCaption);
            cardDetails.Controls.Add(lblDescription);
            cardDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardDetails.Location = new Point(4, 496);
            cardDetails.Name = "cardDetails";
            cardDetails.Size = new Size(856, 76);
            cardDetails.TabIndex = 6;
            cardDetails.Tag = "card";
            // 
            // lblDescriptionCaption
            // 
            lblDescriptionCaption.AutoSize = true;
            lblDescriptionCaption.Location = new Point(18, 14);
            lblDescriptionCaption.Name = "lblDescriptionCaption";
            lblDescriptionCaption.Size = new Size(112, 15);
            lblDescriptionCaption.TabIndex = 0;
            lblDescriptionCaption.Tag = "caption";
            lblDescriptionCaption.Text = "ABOUT THIS MOVIE";
            // 
            // lblDescription
            // 
            lblDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDescription.Location = new Point(18, 34);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(820, 34);
            lblDescription.TabIndex = 1;
            lblDescription.Tag = "body";
            lblDescription.Text = "Select a showtime to see the movie description.";
            // 
            // btnBookSeats
            // 
            btnBookSeats.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBookSeats.Location = new Point(872, 508);
            btnBookSeats.Name = "btnBookSeats";
            btnBookSeats.Size = new Size(188, 52);
            btnBookSeats.TabIndex = 7;
            btnBookSeats.Tag = "primary";
            btnBookSeats.Text = "Book Seats";
            btnBookSeats.UseVisualStyleBackColor = true;
            btnBookSeats.Click += btnBookSeats_Click;
            // 
            // tabMyBookings
            // 
            tabMyBookings.Controls.Add(lblMyBookingsTitle);
            tabMyBookings.Controls.Add(lblCancelRule);
            tabMyBookings.Controls.Add(btnRefreshBookings);
            tabMyBookings.Controls.Add(btnCancelBooking);
            tabMyBookings.Controls.Add(cardMyBookings);
            tabMyBookings.Location = new Point(4, 24);
            tabMyBookings.Name = "tabMyBookings";
            tabMyBookings.Padding = new Padding(3);
            tabMyBookings.Size = new Size(1064, 576);
            tabMyBookings.TabIndex = 1;
            tabMyBookings.Text = "My Bookings";
            tabMyBookings.UseVisualStyleBackColor = true;
            // 
            // lblMyBookingsTitle
            // 
            lblMyBookingsTitle.AutoSize = true;
            lblMyBookingsTitle.Location = new Point(4, 4);
            lblMyBookingsTitle.Name = "lblMyBookingsTitle";
            lblMyBookingsTitle.Size = new Size(77, 15);
            lblMyBookingsTitle.TabIndex = 0;
            lblMyBookingsTitle.Tag = "title";
            lblMyBookingsTitle.Text = "My Bookings";
            // 
            // lblCancelRule
            // 
            lblCancelRule.AutoSize = true;
            lblCancelRule.Location = new Point(6, 40);
            lblCancelRule.Name = "lblCancelRule";
            lblCancelRule.Size = new Size(343, 15);
            lblCancelRule.TabIndex = 1;
            lblCancelRule.Tag = "subtitle";
            lblCancelRule.Text = "You can cancel a booking before the movie starts.";
            // 
            // btnRefreshBookings
            // 
            btnRefreshBookings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshBookings.Location = new Point(812, 12);
            btnRefreshBookings.Name = "btnRefreshBookings";
            btnRefreshBookings.Size = new Size(120, 36);
            btnRefreshBookings.TabIndex = 2;
            btnRefreshBookings.Tag = "secondary";
            btnRefreshBookings.Text = "Refresh";
            btnRefreshBookings.UseVisualStyleBackColor = true;
            btnRefreshBookings.Click += btnRefreshBookings_Click;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancelBooking.Location = new Point(940, 12);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(120, 36);
            btnCancelBooking.TabIndex = 3;
            btnCancelBooking.Tag = "danger";
            btnCancelBooking.Text = "Cancel Booking";
            btnCancelBooking.UseVisualStyleBackColor = true;
            btnCancelBooking.Click += btnCancelBooking_Click;
            // 
            // cardMyBookings
            // 
            cardMyBookings.Controls.Add(dgvMyBookings);
            cardMyBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardMyBookings.Location = new Point(4, 64);
            cardMyBookings.Name = "cardMyBookings";
            cardMyBookings.Padding = new Padding(8);
            cardMyBookings.Size = new Size(1056, 508);
            cardMyBookings.TabIndex = 4;
            cardMyBookings.Tag = "card";
            // 
            // dgvMyBookings
            // 
            dgvMyBookings.AllowUserToAddRows = false;
            dgvMyBookings.AllowUserToDeleteRows = false;
            dgvMyBookings.AllowUserToResizeRows = false;
            dgvMyBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMyBookings.BackgroundColor = Color.White;
            dgvMyBookings.Dock = DockStyle.Fill;
            dgvMyBookings.MultiSelect = false;
            dgvMyBookings.Name = "dgvMyBookings";
            dgvMyBookings.ReadOnly = true;
            dgvMyBookings.RowHeadersVisible = false;
            dgvMyBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMyBookings.TabIndex = 0;
            dgvMyBookings.Tag = "empty:You have no bookings yet.";
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 700);
            Controls.Add(tabControl1);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1000, 660);
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MEU CINEMA - Customer";
            Load += CustomerForm_Load;
            cardMyBookings.ResumeLayout(false);
            tabMyBookings.ResumeLayout(false);
            tabMyBookings.PerformLayout();
            cardDetails.ResumeLayout(false);
            cardDetails.PerformLayout();
            cardShowtimes.ResumeLayout(false);
            tabShowtimes.ResumeLayout(false);
            tabShowtimes.PerformLayout();
            tabControl1.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShowtimes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMyBookings).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label lblAppName;
        private Label lblAppSection;
        private Label lblWelcome;
        private Button btnLogout;
        private TabControl tabControl1;
        private TabPage tabShowtimes;
        private Label lblShowtimesTitle;
        private Label lblShowtimesSub;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnShowAll;
        private Panel cardShowtimes;
        private DataGridView dgvShowtimes;
        private Panel cardDetails;
        private Label lblDescriptionCaption;
        private Label lblDescription;
        private Button btnBookSeats;
        private TabPage tabMyBookings;
        private Label lblMyBookingsTitle;
        private Label lblCancelRule;
        private Button btnRefreshBookings;
        private Button btnCancelBooking;
        private Panel cardMyBookings;
        private DataGridView dgvMyBookings;
    }
}
