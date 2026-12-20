namespace MEUCinemaSimple
{
    partial class AdminForm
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
            tabMovies = new TabPage();
            lblMoviesTitle = new Label();
            lblMoviesSub = new Label();
            cardMovies = new Panel();
            dgvMovies = new DataGridView();
            cardMovieForm = new Panel();
            lblMovieFormTitle = new Label();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblGenre = new Label();
            txtGenre = new TextBox();
            lblDuration = new Label();
            numDuration = new NumericUpDown();
            lblDescription = new Label();
            txtDescription = new TextBox();
            chkActive = new CheckBox();
            btnAddMovie = new Button();
            btnUpdateMovie = new Button();
            btnDeleteMovie = new Button();
            btnClearMovie = new Button();
            tabHalls = new TabPage();
            lblHallsTitle = new Label();
            lblHallsSub = new Label();
            cardHalls = new Panel();
            dgvHalls = new DataGridView();
            cardHallForm = new Panel();
            lblHallFormTitle = new Label();
            lblHallName = new Label();
            txtHallName = new TextBox();
            lblRows = new Label();
            numRows = new NumericUpDown();
            lblSeatsPerRow = new Label();
            numSeatsPerRow = new NumericUpDown();
            lblVipRows = new Label();
            numVipRows = new NumericUpDown();
            btnAddHall = new Button();
            lblHallNote = new Label();
            tabScreenings = new TabPage();
            lblScreeningsTitle = new Label();
            lblScreeningsSub = new Label();
            cardScreenings = new Panel();
            dgvScreenings = new DataGridView();
            cardScreeningForm = new Panel();
            lblScreeningFormTitle = new Label();
            lblMovie = new Label();
            cmbMovie = new ComboBox();
            lblHall = new Label();
            cmbHall = new ComboBox();
            lblStart = new Label();
            dtpStart = new DateTimePicker();
            lblPrice = new Label();
            numPrice = new NumericUpDown();
            btnAddScreening = new Button();
            lblDivider1 = new Label();
            lblCancelHelp = new Label();
            btnCancelScreening = new Button();
            tabReports = new TabPage();
            lblReportsTitle = new Label();
            lblReportsSub = new Label();
            btnRefreshReport = new Button();
            cardRevenue = new Panel();
            lblTotalRevenue = new Label();
            cardTickets = new Panel();
            lblTicketsSold = new Label();
            cardAllBookings = new Panel();
            lblAllBookings = new Label();
            dgvAllBookings = new DataGridView();
            cardByMovie = new Panel();
            lblByMovie = new Label();
            dgvReport = new DataGridView();
            panelHeader.SuspendLayout();
            tabControl1.SuspendLayout();
            tabMovies.SuspendLayout();
            cardMovies.SuspendLayout();
            cardMovieForm.SuspendLayout();
            tabHalls.SuspendLayout();
            cardHalls.SuspendLayout();
            cardHallForm.SuspendLayout();
            tabScreenings.SuspendLayout();
            cardScreenings.SuspendLayout();
            cardScreeningForm.SuspendLayout();
            tabReports.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardTickets.SuspendLayout();
            cardAllBookings.SuspendLayout();
            cardByMovie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHalls).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRows).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSeatsPerRow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numVipRows).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvScreenings).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAllBookings).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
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
            panelHeader.Size = new Size(1200, 64);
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
            lblAppSection.Size = new Size(77, 15);
            lblAppSection.TabIndex = 1;
            lblAppSection.Tag = "header-muted";
            lblAppSection.Text = "Admin Panel";
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWelcome.Location = new Point(666, 20);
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
            btnLogout.Location = new Point(1076, 14);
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
            tabControl1.Controls.Add(tabMovies);
            tabControl1.Controls.Add(tabHalls);
            tabControl1.Controls.Add(tabScreenings);
            tabControl1.Controls.Add(tabReports);
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Location = new Point(24, 80);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1152, 644);
            tabControl1.TabIndex = 1;
            // 
            // tabMovies
            // 
            tabMovies.Controls.Add(lblMoviesTitle);
            tabMovies.Controls.Add(lblMoviesSub);
            tabMovies.Controls.Add(cardMovies);
            tabMovies.Controls.Add(cardMovieForm);
            tabMovies.Location = new Point(4, 24);
            tabMovies.Name = "tabMovies";
            tabMovies.Padding = new Padding(3);
            tabMovies.Size = new Size(1144, 616);
            tabMovies.TabIndex = 0;
            tabMovies.Text = "Movies";
            tabMovies.UseVisualStyleBackColor = true;
            // 
            // lblMoviesTitle
            // 
            lblMoviesTitle.AutoSize = true;
            lblMoviesTitle.Location = new Point(4, 4);
            lblMoviesTitle.Name = "lblMoviesTitle";
            lblMoviesTitle.Size = new Size(42, 15);
            lblMoviesTitle.TabIndex = 0;
            lblMoviesTitle.Tag = "title";
            lblMoviesTitle.Text = "Movies";
            lblMoviesTitle.UseMnemonic = false;
            // 
            // lblMoviesSub
            // 
            lblMoviesSub.AutoSize = true;
            lblMoviesSub.Location = new Point(6, 40);
            lblMoviesSub.Name = "lblMoviesSub";
            lblMoviesSub.Size = new Size(399, 15);
            lblMoviesSub.TabIndex = 1;
            lblMoviesSub.Tag = "subtitle";
            lblMoviesSub.Text = "Click a row to edit it. Only the Admin can change movies.";
            // 
            // cardMovies
            // 
            cardMovies.Controls.Add(dgvMovies);
            cardMovies.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardMovies.Location = new Point(4, 64);
            cardMovies.Name = "cardMovies";
            cardMovies.Padding = new Padding(8);
            cardMovies.Size = new Size(744, 548);
            cardMovies.TabIndex = 2;
            cardMovies.Tag = "card";
            // 
            // dgvMovies
            // 
            dgvMovies.AllowUserToAddRows = false;
            dgvMovies.AllowUserToDeleteRows = false;
            dgvMovies.AllowUserToResizeRows = false;
            dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMovies.BackgroundColor = Color.White;
            dgvMovies.Dock = DockStyle.Fill;
            dgvMovies.MultiSelect = false;
            dgvMovies.Name = "dgvMovies";
            dgvMovies.ReadOnly = true;
            dgvMovies.RowHeadersVisible = false;
            dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovies.TabIndex = 0;
            dgvMovies.Tag = "empty:No movies yet.";
            dgvMovies.CellClick += dgvMovies_CellClick;
            // 
            // cardMovieForm
            // 
            cardMovieForm.Controls.Add(lblMovieFormTitle);
            cardMovieForm.Controls.Add(lblTitle);
            cardMovieForm.Controls.Add(txtTitle);
            cardMovieForm.Controls.Add(lblGenre);
            cardMovieForm.Controls.Add(txtGenre);
            cardMovieForm.Controls.Add(lblDuration);
            cardMovieForm.Controls.Add(numDuration);
            cardMovieForm.Controls.Add(lblDescription);
            cardMovieForm.Controls.Add(txtDescription);
            cardMovieForm.Controls.Add(chkActive);
            cardMovieForm.Controls.Add(btnAddMovie);
            cardMovieForm.Controls.Add(btnUpdateMovie);
            cardMovieForm.Controls.Add(btnDeleteMovie);
            cardMovieForm.Controls.Add(btnClearMovie);
            cardMovieForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cardMovieForm.Location = new Point(760, 64);
            cardMovieForm.Name = "cardMovieForm";
            cardMovieForm.Size = new Size(380, 548);
            cardMovieForm.TabIndex = 3;
            cardMovieForm.Tag = "card";
            // 
            // lblMovieFormTitle
            // 
            lblMovieFormTitle.AutoSize = true;
            lblMovieFormTitle.Location = new Point(20, 16);
            lblMovieFormTitle.Name = "lblMovieFormTitle";
            lblMovieFormTitle.Size = new Size(91, 15);
            lblMovieFormTitle.TabIndex = 0;
            lblMovieFormTitle.Tag = "card-title";
            lblMovieFormTitle.Text = "Movie Details";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 56);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(35, 15);
            lblTitle.TabIndex = 1;
            lblTitle.Tag = "field";
            lblTitle.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(20, 78);
            txtTitle.MaxLength = 150;
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Movie title";
            txtTitle.Size = new Size(340, 23);
            txtTitle.TabIndex = 2;
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(20, 124);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(35, 15);
            lblGenre.TabIndex = 3;
            lblGenre.Tag = "field";
            lblGenre.Text = "Genre";
            // 
            // txtGenre
            // 
            txtGenre.Location = new Point(20, 146);
            txtGenre.MaxLength = 80;
            txtGenre.Name = "txtGenre";
            txtGenre.PlaceholderText = "e.g. Drama";
            txtGenre.Size = new Size(340, 23);
            txtGenre.TabIndex = 4;
            // 
            // lblDuration
            // 
            lblDuration.AutoSize = true;
            lblDuration.Location = new Point(20, 192);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(126, 15);
            lblDuration.TabIndex = 5;
            lblDuration.Tag = "field";
            lblDuration.Text = "Duration (minutes)";
            // 
            // numDuration
            // 
            numDuration.Location = new Point(20, 214);
            numDuration.Maximum = new decimal(new int[] { 600, 0, 0, 0 });
            numDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(160, 23);
            numDuration.TabIndex = 6;
            numDuration.Value = new decimal(new int[] { 90, 0, 0, 0 });
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 260);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(77, 15);
            lblDescription.TabIndex = 7;
            lblDescription.Tag = "field";
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(20, 282);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "Short description";
            txtDescription.Size = new Size(340, 84);
            txtDescription.TabIndex = 8;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.CheckState = CheckState.Checked;
            chkActive.Checked = true;
            chkActive.Location = new Point(20, 380);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(171, 19);
            chkActive.TabIndex = 9;
            chkActive.Text = "Active (shown to customers)";
            chkActive.UseVisualStyleBackColor = true;
            // 
            // btnAddMovie
            // 
            btnAddMovie.Location = new Point(20, 416);
            btnAddMovie.Name = "btnAddMovie";
            btnAddMovie.Size = new Size(108, 40);
            btnAddMovie.TabIndex = 10;
            btnAddMovie.Tag = "primary";
            btnAddMovie.Text = "Add";
            btnAddMovie.UseVisualStyleBackColor = true;
            btnAddMovie.Click += btnAddMovie_Click;
            // 
            // btnUpdateMovie
            // 
            btnUpdateMovie.Location = new Point(136, 416);
            btnUpdateMovie.Name = "btnUpdateMovie";
            btnUpdateMovie.Size = new Size(108, 40);
            btnUpdateMovie.TabIndex = 11;
            btnUpdateMovie.Tag = "secondary";
            btnUpdateMovie.Text = "Update";
            btnUpdateMovie.UseVisualStyleBackColor = true;
            btnUpdateMovie.Click += btnUpdateMovie_Click;
            // 
            // btnDeleteMovie
            // 
            btnDeleteMovie.Location = new Point(252, 416);
            btnDeleteMovie.Name = "btnDeleteMovie";
            btnDeleteMovie.Size = new Size(108, 40);
            btnDeleteMovie.TabIndex = 12;
            btnDeleteMovie.Tag = "danger";
            btnDeleteMovie.Text = "Delete";
            btnDeleteMovie.UseVisualStyleBackColor = true;
            btnDeleteMovie.Click += btnDeleteMovie_Click;
            // 
            // btnClearMovie
            // 
            btnClearMovie.Location = new Point(20, 464);
            btnClearMovie.Name = "btnClearMovie";
            btnClearMovie.Size = new Size(340, 30);
            btnClearMovie.TabIndex = 13;
            btnClearMovie.Tag = "link";
            btnClearMovie.Text = "Clear form";
            btnClearMovie.UseVisualStyleBackColor = true;
            btnClearMovie.Click += btnClearMovie_Click;
            // 
            // tabHalls
            // 
            tabHalls.Controls.Add(lblHallsTitle);
            tabHalls.Controls.Add(lblHallsSub);
            tabHalls.Controls.Add(cardHalls);
            tabHalls.Controls.Add(cardHallForm);
            tabHalls.Location = new Point(4, 24);
            tabHalls.Name = "tabHalls";
            tabHalls.Padding = new Padding(3);
            tabHalls.Size = new Size(1144, 616);
            tabHalls.TabIndex = 1;
            tabHalls.Text = "Halls";
            tabHalls.UseVisualStyleBackColor = true;
            // 
            // lblHallsTitle
            // 
            lblHallsTitle.AutoSize = true;
            lblHallsTitle.Location = new Point(4, 4);
            lblHallsTitle.Name = "lblHallsTitle";
            lblHallsTitle.Size = new Size(35, 15);
            lblHallsTitle.TabIndex = 0;
            lblHallsTitle.Tag = "title";
            lblHallsTitle.Text = "Halls";
            lblHallsTitle.UseMnemonic = false;
            // 
            // lblHallsSub
            // 
            lblHallsSub.AutoSize = true;
            lblHallsSub.Location = new Point(6, 40);
            lblHallsSub.Name = "lblHallsSub";
            lblHallsSub.Size = new Size(567, 15);
            lblHallsSub.TabIndex = 1;
            lblHallsSub.Tag = "subtitle";
            lblHallsSub.Text = "Add a hall and its seats are created automatically. Only the Admin can add halls.";
            // 
            // cardHalls
            // 
            cardHalls.Controls.Add(dgvHalls);
            cardHalls.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardHalls.Location = new Point(4, 64);
            cardHalls.Name = "cardHalls";
            cardHalls.Padding = new Padding(8);
            cardHalls.Size = new Size(744, 548);
            cardHalls.TabIndex = 2;
            cardHalls.Tag = "card";
            // 
            // dgvHalls
            // 
            dgvHalls.AllowUserToAddRows = false;
            dgvHalls.AllowUserToDeleteRows = false;
            dgvHalls.AllowUserToResizeRows = false;
            dgvHalls.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHalls.BackgroundColor = Color.White;
            dgvHalls.Dock = DockStyle.Fill;
            dgvHalls.MultiSelect = false;
            dgvHalls.Name = "dgvHalls";
            dgvHalls.ReadOnly = true;
            dgvHalls.RowHeadersVisible = false;
            dgvHalls.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHalls.TabIndex = 0;
            dgvHalls.Tag = "empty:No halls yet.";
            // 
            // cardHallForm
            // 
            cardHallForm.Controls.Add(lblHallFormTitle);
            cardHallForm.Controls.Add(lblHallName);
            cardHallForm.Controls.Add(txtHallName);
            cardHallForm.Controls.Add(lblRows);
            cardHallForm.Controls.Add(numRows);
            cardHallForm.Controls.Add(lblSeatsPerRow);
            cardHallForm.Controls.Add(numSeatsPerRow);
            cardHallForm.Controls.Add(lblVipRows);
            cardHallForm.Controls.Add(numVipRows);
            cardHallForm.Controls.Add(btnAddHall);
            cardHallForm.Controls.Add(lblHallNote);
            cardHallForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cardHallForm.Location = new Point(760, 64);
            cardHallForm.Name = "cardHallForm";
            cardHallForm.Size = new Size(380, 548);
            cardHallForm.TabIndex = 3;
            cardHallForm.Tag = "card";
            // 
            // lblHallFormTitle
            // 
            lblHallFormTitle.AutoSize = true;
            lblHallFormTitle.Location = new Point(20, 16);
            lblHallFormTitle.Name = "lblHallFormTitle";
            lblHallFormTitle.Size = new Size(56, 15);
            lblHallFormTitle.TabIndex = 0;
            lblHallFormTitle.Tag = "card-title";
            lblHallFormTitle.Text = "New Hall";
            // 
            // lblHallName
            // 
            lblHallName.AutoSize = true;
            lblHallName.Location = new Point(20, 56);
            lblHallName.Name = "lblHallName";
            lblHallName.Size = new Size(63, 15);
            lblHallName.TabIndex = 1;
            lblHallName.Tag = "field";
            lblHallName.Text = "Hall Name";
            // 
            // txtHallName
            // 
            txtHallName.Location = new Point(20, 78);
            txtHallName.MaxLength = 100;
            txtHallName.Name = "txtHallName";
            txtHallName.PlaceholderText = "e.g. Hall 3";
            txtHallName.Size = new Size(340, 23);
            txtHallName.TabIndex = 2;
            // 
            // lblRows
            // 
            lblRows.AutoSize = true;
            lblRows.Location = new Point(20, 124);
            lblRows.Name = "lblRows";
            lblRows.Size = new Size(28, 15);
            lblRows.TabIndex = 3;
            lblRows.Tag = "field";
            lblRows.Text = "Rows";
            // 
            // numRows
            // 
            numRows.Location = new Point(20, 146);
            numRows.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numRows.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numRows.Name = "numRows";
            numRows.Size = new Size(160, 23);
            numRows.TabIndex = 4;
            numRows.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblSeatsPerRow
            // 
            lblSeatsPerRow.AutoSize = true;
            lblSeatsPerRow.Location = new Point(190, 124);
            lblSeatsPerRow.Name = "lblSeatsPerRow";
            lblSeatsPerRow.Size = new Size(91, 15);
            lblSeatsPerRow.TabIndex = 5;
            lblSeatsPerRow.Tag = "field";
            lblSeatsPerRow.Text = "Seats per row";
            // 
            // numSeatsPerRow
            // 
            numSeatsPerRow.Location = new Point(190, 146);
            numSeatsPerRow.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numSeatsPerRow.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSeatsPerRow.Name = "numSeatsPerRow";
            numSeatsPerRow.Size = new Size(170, 23);
            numSeatsPerRow.TabIndex = 6;
            numSeatsPerRow.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // lblVipRows
            // 
            lblVipRows.AutoSize = true;
            lblVipRows.Location = new Point(20, 192);
            lblVipRows.Name = "lblVipRows";
            lblVipRows.Size = new Size(154, 15);
            lblVipRows.TabIndex = 7;
            lblVipRows.Tag = "field";
            lblVipRows.Text = "VIP rows (at the back)";
            // 
            // numVipRows
            // 
            numVipRows.Location = new Point(20, 214);
            numVipRows.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            numVipRows.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numVipRows.Name = "numVipRows";
            numVipRows.Size = new Size(160, 23);
            numVipRows.TabIndex = 8;
            numVipRows.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnAddHall
            // 
            btnAddHall.Location = new Point(20, 268);
            btnAddHall.Name = "btnAddHall";
            btnAddHall.Size = new Size(340, 42);
            btnAddHall.TabIndex = 9;
            btnAddHall.Tag = "primary";
            btnAddHall.Text = "Add Hall + Seats";
            btnAddHall.UseVisualStyleBackColor = true;
            btnAddHall.Click += btnAddHall_Click;
            // 
            // lblHallNote
            // 
            lblHallNote.Location = new Point(20, 324);
            lblHallNote.Name = "lblHallNote";
            lblHallNote.Size = new Size(340, 40);
            lblHallNote.TabIndex = 10;
            lblHallNote.Tag = "hint";
            lblHallNote.Text = "Example: 5 rows x 8 seats = 40 seats, named A1 to E8.";
            // 
            // tabScreenings
            // 
            tabScreenings.Controls.Add(lblScreeningsTitle);
            tabScreenings.Controls.Add(lblScreeningsSub);
            tabScreenings.Controls.Add(cardScreenings);
            tabScreenings.Controls.Add(cardScreeningForm);
            tabScreenings.Location = new Point(4, 24);
            tabScreenings.Name = "tabScreenings";
            tabScreenings.Padding = new Padding(3);
            tabScreenings.Size = new Size(1144, 616);
            tabScreenings.TabIndex = 2;
            tabScreenings.Text = "Screenings";
            tabScreenings.UseVisualStyleBackColor = true;
            // 
            // lblScreeningsTitle
            // 
            lblScreeningsTitle.AutoSize = true;
            lblScreeningsTitle.Location = new Point(4, 4);
            lblScreeningsTitle.Name = "lblScreeningsTitle";
            lblScreeningsTitle.Size = new Size(70, 15);
            lblScreeningsTitle.TabIndex = 0;
            lblScreeningsTitle.Tag = "title";
            lblScreeningsTitle.Text = "Screenings";
            lblScreeningsTitle.UseMnemonic = false;
            // 
            // lblScreeningsSub
            // 
            lblScreeningsSub.AutoSize = true;
            lblScreeningsSub.Location = new Point(6, 40);
            lblScreeningsSub.Name = "lblScreeningsSub";
            lblScreeningsSub.Size = new Size(742, 15);
            lblScreeningsSub.TabIndex = 1;
            lblScreeningsSub.Tag = "subtitle";
            lblScreeningsSub.Text = "The end time comes from the movie length. A 15-minute cleaning gap is kept between shows in the same hall.";
            // 
            // cardScreenings
            // 
            cardScreenings.Controls.Add(dgvScreenings);
            cardScreenings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardScreenings.Location = new Point(4, 64);
            cardScreenings.Name = "cardScreenings";
            cardScreenings.Padding = new Padding(8);
            cardScreenings.Size = new Size(744, 548);
            cardScreenings.TabIndex = 2;
            cardScreenings.Tag = "card";
            // 
            // dgvScreenings
            // 
            dgvScreenings.AllowUserToAddRows = false;
            dgvScreenings.AllowUserToDeleteRows = false;
            dgvScreenings.AllowUserToResizeRows = false;
            dgvScreenings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScreenings.BackgroundColor = Color.White;
            dgvScreenings.Dock = DockStyle.Fill;
            dgvScreenings.MultiSelect = false;
            dgvScreenings.Name = "dgvScreenings";
            dgvScreenings.ReadOnly = true;
            dgvScreenings.RowHeadersVisible = false;
            dgvScreenings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScreenings.TabIndex = 0;
            dgvScreenings.Tag = "empty:No screenings yet.";
            // 
            // cardScreeningForm
            // 
            cardScreeningForm.Controls.Add(lblScreeningFormTitle);
            cardScreeningForm.Controls.Add(lblMovie);
            cardScreeningForm.Controls.Add(cmbMovie);
            cardScreeningForm.Controls.Add(lblHall);
            cardScreeningForm.Controls.Add(cmbHall);
            cardScreeningForm.Controls.Add(lblStart);
            cardScreeningForm.Controls.Add(dtpStart);
            cardScreeningForm.Controls.Add(lblPrice);
            cardScreeningForm.Controls.Add(numPrice);
            cardScreeningForm.Controls.Add(btnAddScreening);
            cardScreeningForm.Controls.Add(lblDivider1);
            cardScreeningForm.Controls.Add(lblCancelHelp);
            cardScreeningForm.Controls.Add(btnCancelScreening);
            cardScreeningForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cardScreeningForm.Location = new Point(760, 64);
            cardScreeningForm.Name = "cardScreeningForm";
            cardScreeningForm.Size = new Size(380, 548);
            cardScreeningForm.TabIndex = 3;
            cardScreeningForm.Tag = "card";
            // 
            // lblScreeningFormTitle
            // 
            lblScreeningFormTitle.AutoSize = true;
            lblScreeningFormTitle.Location = new Point(20, 16);
            lblScreeningFormTitle.Name = "lblScreeningFormTitle";
            lblScreeningFormTitle.Size = new Size(91, 15);
            lblScreeningFormTitle.TabIndex = 0;
            lblScreeningFormTitle.Tag = "card-title";
            lblScreeningFormTitle.Text = "New Screening";
            // 
            // lblMovie
            // 
            lblMovie.AutoSize = true;
            lblMovie.Location = new Point(20, 56);
            lblMovie.Name = "lblMovie";
            lblMovie.Size = new Size(35, 15);
            lblMovie.TabIndex = 1;
            lblMovie.Tag = "field";
            lblMovie.Text = "Movie";
            // 
            // cmbMovie
            // 
            cmbMovie.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMovie.FormattingEnabled = true;
            cmbMovie.Location = new Point(20, 78);
            cmbMovie.Name = "cmbMovie";
            cmbMovie.Size = new Size(340, 23);
            cmbMovie.TabIndex = 2;
            // 
            // lblHall
            // 
            lblHall.AutoSize = true;
            lblHall.Location = new Point(20, 124);
            lblHall.Name = "lblHall";
            lblHall.Size = new Size(28, 15);
            lblHall.TabIndex = 3;
            lblHall.Tag = "field";
            lblHall.Text = "Hall";
            // 
            // cmbHall
            // 
            cmbHall.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHall.FormattingEnabled = true;
            cmbHall.Location = new Point(20, 146);
            cmbHall.Name = "cmbHall";
            cmbHall.Size = new Size(340, 23);
            cmbHall.TabIndex = 4;
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(20, 192);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(70, 15);
            lblStart.TabIndex = 5;
            lblStart.Tag = "field";
            lblStart.Text = "Start time";
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dddd dd/MM/yyyy   HH:mm";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(20, 214);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(340, 23);
            dtpStart.TabIndex = 6;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 260);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(77, 15);
            lblPrice.TabIndex = 7;
            lblPrice.Tag = "field";
            lblPrice.Text = "Price (JOD)";
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            numPrice.Location = new Point(20, 282);
            numPrice.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numPrice.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(160, 23);
            numPrice.TabIndex = 8;
            numPrice.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // btnAddScreening
            // 
            btnAddScreening.Location = new Point(20, 336);
            btnAddScreening.Name = "btnAddScreening";
            btnAddScreening.Size = new Size(340, 42);
            btnAddScreening.TabIndex = 9;
            btnAddScreening.Tag = "primary";
            btnAddScreening.Text = "Add Screening";
            btnAddScreening.UseVisualStyleBackColor = true;
            btnAddScreening.Click += btnAddScreening_Click;
            // 
            // lblDivider1
            // 
            lblDivider1.Location = new Point(20, 398);
            lblDivider1.Name = "lblDivider1";
            lblDivider1.Size = new Size(340, 1);
            lblDivider1.TabIndex = 10;
            lblDivider1.Tag = "divider";
            lblDivider1.Text = "";
            // 
            // lblCancelHelp
            // 
            lblCancelHelp.Location = new Point(20, 410);
            lblCancelHelp.Name = "lblCancelHelp";
            lblCancelHelp.Size = new Size(340, 36);
            lblCancelHelp.TabIndex = 11;
            lblCancelHelp.Tag = "hint";
            lblCancelHelp.Text = "Select a screening in the table to cancel it. All its bookings are refunded.";
            // 
            // btnCancelScreening
            // 
            btnCancelScreening.Location = new Point(20, 452);
            btnCancelScreening.Name = "btnCancelScreening";
            btnCancelScreening.Size = new Size(340, 40);
            btnCancelScreening.TabIndex = 12;
            btnCancelScreening.Tag = "danger";
            btnCancelScreening.Text = "Cancel Selected Screening";
            btnCancelScreening.UseVisualStyleBackColor = true;
            btnCancelScreening.Click += btnCancelScreening_Click;
            // 
            // tabReports
            // 
            tabReports.Controls.Add(lblReportsTitle);
            tabReports.Controls.Add(lblReportsSub);
            tabReports.Controls.Add(btnRefreshReport);
            tabReports.Controls.Add(cardRevenue);
            tabReports.Controls.Add(cardTickets);
            tabReports.Controls.Add(cardAllBookings);
            tabReports.Controls.Add(cardByMovie);
            tabReports.Location = new Point(4, 24);
            tabReports.Name = "tabReports";
            tabReports.Padding = new Padding(3);
            tabReports.Size = new Size(1144, 616);
            tabReports.TabIndex = 3;
            tabReports.Text = "Bookings & Reports";
            tabReports.UseVisualStyleBackColor = true;
            // 
            // lblReportsTitle
            // 
            lblReportsTitle.AutoSize = true;
            lblReportsTitle.Location = new Point(4, 4);
            lblReportsTitle.Name = "lblReportsTitle";
            lblReportsTitle.Size = new Size(126, 15);
            lblReportsTitle.TabIndex = 0;
            lblReportsTitle.Tag = "title";
            lblReportsTitle.Text = "Bookings & Reports";
            lblReportsTitle.UseMnemonic = false;
            // 
            // lblReportsSub
            // 
            lblReportsSub.AutoSize = true;
            lblReportsSub.Location = new Point(6, 40);
            lblReportsSub.Name = "lblReportsSub";
            lblReportsSub.Size = new Size(315, 15);
            lblReportsSub.TabIndex = 1;
            lblReportsSub.Tag = "subtitle";
            lblReportsSub.Text = "Only confirmed bookings count toward revenue.";
            // 
            // btnRefreshReport
            // 
            btnRefreshReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshReport.Location = new Point(1040, 12);
            btnRefreshReport.Name = "btnRefreshReport";
            btnRefreshReport.Size = new Size(100, 36);
            btnRefreshReport.TabIndex = 2;
            btnRefreshReport.Tag = "secondary";
            btnRefreshReport.Text = "Refresh";
            btnRefreshReport.UseVisualStyleBackColor = true;
            btnRefreshReport.Click += btnRefreshReport_Click;
            // 
            // cardRevenue
            // 
            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Location = new Point(4, 64);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Size = new Size(360, 76);
            cardRevenue.TabIndex = 3;
            cardRevenue.Tag = "card-accent";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(24, 24);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(161, 15);
            lblTotalRevenue.TabIndex = 0;
            lblTotalRevenue.Tag = "stat";
            lblTotalRevenue.Text = "Total revenue: 0.00 JOD";
            // 
            // cardTickets
            // 
            cardTickets.Controls.Add(lblTicketsSold);
            cardTickets.Location = new Point(376, 64);
            cardTickets.Name = "cardTickets";
            cardTickets.Size = new Size(280, 76);
            cardTickets.TabIndex = 4;
            cardTickets.Tag = "card-accent";
            // 
            // lblTicketsSold
            // 
            lblTicketsSold.AutoSize = true;
            lblTicketsSold.Location = new Point(24, 24);
            lblTicketsSold.Name = "lblTicketsSold";
            lblTicketsSold.Size = new Size(105, 15);
            lblTicketsSold.TabIndex = 0;
            lblTicketsSold.Tag = "stat";
            lblTicketsSold.Text = "Tickets sold: 0";
            // 
            // cardAllBookings
            // 
            cardAllBookings.Controls.Add(lblAllBookings);
            cardAllBookings.Controls.Add(dgvAllBookings);
            cardAllBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cardAllBookings.Location = new Point(4, 152);
            cardAllBookings.Name = "cardAllBookings";
            cardAllBookings.Size = new Size(680, 460);
            cardAllBookings.TabIndex = 5;
            cardAllBookings.Tag = "card";
            // 
            // lblAllBookings
            // 
            lblAllBookings.AutoSize = true;
            lblAllBookings.Location = new Point(16, 14);
            lblAllBookings.Name = "lblAllBookings";
            lblAllBookings.Size = new Size(84, 15);
            lblAllBookings.TabIndex = 0;
            lblAllBookings.Tag = "caption";
            lblAllBookings.Text = "ALL BOOKINGS";
            // 
            // dgvAllBookings
            // 
            dgvAllBookings.AllowUserToAddRows = false;
            dgvAllBookings.AllowUserToDeleteRows = false;
            dgvAllBookings.AllowUserToResizeRows = false;
            dgvAllBookings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAllBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAllBookings.BackgroundColor = Color.White;
            dgvAllBookings.Location = new Point(8, 38);
            dgvAllBookings.MultiSelect = false;
            dgvAllBookings.Name = "dgvAllBookings";
            dgvAllBookings.ReadOnly = true;
            dgvAllBookings.RowHeadersVisible = false;
            dgvAllBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAllBookings.Size = new Size(664, 414);
            dgvAllBookings.TabIndex = 1;
            dgvAllBookings.Tag = "empty:No bookings yet.";
            // 
            // cardByMovie
            // 
            cardByMovie.Controls.Add(lblByMovie);
            cardByMovie.Controls.Add(dgvReport);
            cardByMovie.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cardByMovie.Location = new Point(696, 152);
            cardByMovie.Name = "cardByMovie";
            cardByMovie.Size = new Size(444, 460);
            cardByMovie.TabIndex = 6;
            cardByMovie.Tag = "card";
            // 
            // lblByMovie
            // 
            lblByMovie.AutoSize = true;
            lblByMovie.Location = new Point(16, 14);
            lblByMovie.Name = "lblByMovie";
            lblByMovie.Size = new Size(112, 15);
            lblByMovie.TabIndex = 0;
            lblByMovie.Tag = "caption";
            lblByMovie.Text = "REVENUE BY MOVIE";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.Location = new Point(8, 38);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(428, 414);
            dgvReport.TabIndex = 1;
            dgvReport.Tag = "empty:No data yet.";
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 740);
            Controls.Add(tabControl1);
            Controls.Add(panelHeader);
            MinimumSize = new Size(1120, 700);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MEU CINEMA - Admin";
            Load += AdminForm_Load;
            cardByMovie.ResumeLayout(false);
            cardByMovie.PerformLayout();
            cardAllBookings.ResumeLayout(false);
            cardAllBookings.PerformLayout();
            cardTickets.ResumeLayout(false);
            cardTickets.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            tabReports.ResumeLayout(false);
            tabReports.PerformLayout();
            cardScreeningForm.ResumeLayout(false);
            cardScreeningForm.PerformLayout();
            cardScreenings.ResumeLayout(false);
            tabScreenings.ResumeLayout(false);
            tabScreenings.PerformLayout();
            cardHallForm.ResumeLayout(false);
            cardHallForm.PerformLayout();
            cardHalls.ResumeLayout(false);
            tabHalls.ResumeLayout(false);
            tabHalls.PerformLayout();
            cardMovieForm.ResumeLayout(false);
            cardMovieForm.PerformLayout();
            cardMovies.ResumeLayout(false);
            tabMovies.ResumeLayout(false);
            tabMovies.PerformLayout();
            tabControl1.ResumeLayout(false);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovies).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHalls).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRows).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSeatsPerRow).EndInit();
            ((System.ComponentModel.ISupportInitialize)numVipRows).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvScreenings).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAllBookings).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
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
        private TabPage tabMovies;
        private Label lblMoviesTitle;
        private Label lblMoviesSub;
        private Panel cardMovies;
        private DataGridView dgvMovies;
        private Panel cardMovieForm;
        private Label lblMovieFormTitle;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblGenre;
        private TextBox txtGenre;
        private Label lblDuration;
        private NumericUpDown numDuration;
        private Label lblDescription;
        private TextBox txtDescription;
        private CheckBox chkActive;
        private Button btnAddMovie;
        private Button btnUpdateMovie;
        private Button btnDeleteMovie;
        private Button btnClearMovie;
        private TabPage tabHalls;
        private Label lblHallsTitle;
        private Label lblHallsSub;
        private Panel cardHalls;
        private DataGridView dgvHalls;
        private Panel cardHallForm;
        private Label lblHallFormTitle;
        private Label lblHallName;
        private TextBox txtHallName;
        private Label lblRows;
        private NumericUpDown numRows;
        private Label lblSeatsPerRow;
        private NumericUpDown numSeatsPerRow;
        private Label lblVipRows;
        private NumericUpDown numVipRows;
        private Button btnAddHall;
        private Label lblHallNote;
        private TabPage tabScreenings;
        private Label lblScreeningsTitle;
        private Label lblScreeningsSub;
        private Panel cardScreenings;
        private DataGridView dgvScreenings;
        private Panel cardScreeningForm;
        private Label lblScreeningFormTitle;
        private Label lblMovie;
        private ComboBox cmbMovie;
        private Label lblHall;
        private ComboBox cmbHall;
        private Label lblStart;
        private DateTimePicker dtpStart;
        private Label lblPrice;
        private NumericUpDown numPrice;
        private Button btnAddScreening;
        private Label lblDivider1;
        private Label lblCancelHelp;
        private Button btnCancelScreening;
        private TabPage tabReports;
        private Label lblReportsTitle;
        private Label lblReportsSub;
        private Button btnRefreshReport;
        private Panel cardRevenue;
        private Label lblTotalRevenue;
        private Panel cardTickets;
        private Label lblTicketsSold;
        private Panel cardAllBookings;
        private Label lblAllBookings;
        private DataGridView dgvAllBookings;
        private Panel cardByMovie;
        private Label lblByMovie;
        private DataGridView dgvReport;
    }
}
