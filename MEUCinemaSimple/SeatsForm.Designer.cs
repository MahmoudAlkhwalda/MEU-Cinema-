namespace MEUCinemaSimple
{
    partial class SeatsForm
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
            lblStep = new Label();
            lblMovieInfo = new Label();
            cardSeatMap = new Panel();
            lblScreen = new Label();
            panelSeats = new Panel();
            lblLegendStandard = new Label();
            lblLegendStandardText = new Label();
            lblLegendVip = new Label();
            lblLegendVipText = new Label();
            lblLegendAccessible = new Label();
            lblLegendAccessibleText = new Label();
            lblLegendBooked = new Label();
            lblLegendBookedText = new Label();
            lblLegendSelected = new Label();
            lblLegendSelectedText = new Label();
            cardSummary = new Panel();
            lblSummaryTitle = new Label();
            lblSelectedSeats = new Label();
            lblDivider1 = new Label();
            lblPaymentCaption = new Label();
            rbCash = new RadioButton();
            rbCard = new RadioButton();
            lblPaymentNote = new Label();
            lblDivider2 = new Label();
            lblTotalCaption = new Label();
            lblTotal = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            panelHeader.SuspendLayout();
            cardSeatMap.SuspendLayout();
            panelSeats.SuspendLayout();
            cardSummary.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(lblStep);
            panelHeader.Controls.Add(lblMovieInfo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(980, 76);
            panelHeader.TabIndex = 0;
            panelHeader.Tag = "header-panel";
            // 
            // lblStep
            // 
            lblStep.AutoSize = true;
            lblStep.Location = new Point(24, 14);
            lblStep.Name = "lblStep";
            lblStep.Size = new Size(119, 15);
            lblStep.TabIndex = 0;
            lblStep.Tag = "header-caption";
            lblStep.Text = "CHOOSE YOUR SEATS";
            // 
            // lblMovieInfo
            // 
            lblMovieInfo.AutoSize = true;
            lblMovieInfo.Location = new Point(24, 34);
            lblMovieInfo.Name = "lblMovieInfo";
            lblMovieInfo.Size = new Size(70, 15);
            lblMovieInfo.TabIndex = 1;
            lblMovieInfo.Tag = "header-title-sm";
            lblMovieInfo.Text = "Movie info";
            // 
            // cardSeatMap
            // 
            cardSeatMap.Controls.Add(lblScreen);
            cardSeatMap.Controls.Add(panelSeats);
            cardSeatMap.Controls.Add(lblLegendStandard);
            cardSeatMap.Controls.Add(lblLegendStandardText);
            cardSeatMap.Controls.Add(lblLegendVip);
            cardSeatMap.Controls.Add(lblLegendVipText);
            cardSeatMap.Controls.Add(lblLegendAccessible);
            cardSeatMap.Controls.Add(lblLegendAccessibleText);
            cardSeatMap.Controls.Add(lblLegendBooked);
            cardSeatMap.Controls.Add(lblLegendBookedText);
            cardSeatMap.Controls.Add(lblLegendSelected);
            cardSeatMap.Controls.Add(lblLegendSelectedText);
            cardSeatMap.Location = new Point(24, 96);
            cardSeatMap.Name = "cardSeatMap";
            cardSeatMap.Size = new Size(640, 530);
            cardSeatMap.TabIndex = 1;
            cardSeatMap.Tag = "card";
            // 
            // lblScreen
            // 
            lblScreen.Location = new Point(40, 18);
            lblScreen.Name = "lblScreen";
            lblScreen.Size = new Size(560, 44);
            lblScreen.TabIndex = 0;
            lblScreen.Tag = "screen";
            lblScreen.Text = "SCREEN";
            // 
            // panelSeats
            // 
            panelSeats.AutoScroll = true;
            panelSeats.Location = new Point(20, 72);
            panelSeats.Name = "panelSeats";
            panelSeats.Size = new Size(600, 384);
            panelSeats.TabIndex = 1;
            // 
            // lblLegendStandard
            // 
            lblLegendStandard.BackColor = Color.LightGreen;
            lblLegendStandard.Location = new Point(28, 484);
            lblLegendStandard.Name = "lblLegendStandard";
            lblLegendStandard.Size = new Size(18, 18);
            lblLegendStandard.TabIndex = 2;
            lblLegendStandard.Tag = "swatch";
            lblLegendStandard.Text = "";
            // 
            // lblLegendStandardText
            // 
            lblLegendStandardText.AutoSize = true;
            lblLegendStandardText.Location = new Point(52, 484);
            lblLegendStandardText.Name = "lblLegendStandardText";
            lblLegendStandardText.Size = new Size(56, 15);
            lblLegendStandardText.TabIndex = 3;
            lblLegendStandardText.Tag = "hint";
            lblLegendStandardText.Text = "Standard";
            // 
            // lblLegendVip
            // 
            lblLegendVip.BackColor = Color.Gold;
            lblLegendVip.Location = new Point(140, 484);
            lblLegendVip.Name = "lblLegendVip";
            lblLegendVip.Size = new Size(18, 18);
            lblLegendVip.TabIndex = 4;
            lblLegendVip.Tag = "swatch";
            lblLegendVip.Text = "";
            // 
            // lblLegendVipText
            // 
            lblLegendVipText.AutoSize = true;
            lblLegendVipText.Location = new Point(164, 484);
            lblLegendVipText.Name = "lblLegendVipText";
            lblLegendVipText.Size = new Size(84, 15);
            lblLegendVipText.TabIndex = 5;
            lblLegendVipText.Tag = "hint";
            lblLegendVipText.Text = "VIP (+2 JOD)";
            // 
            // lblLegendAccessible
            // 
            lblLegendAccessible.BackColor = Color.LightBlue;
            lblLegendAccessible.Location = new Point(262, 484);
            lblLegendAccessible.Name = "lblLegendAccessible";
            lblLegendAccessible.Size = new Size(18, 18);
            lblLegendAccessible.TabIndex = 6;
            lblLegendAccessible.Tag = "swatch";
            lblLegendAccessible.Text = "";
            // 
            // lblLegendAccessibleText
            // 
            lblLegendAccessibleText.AutoSize = true;
            lblLegendAccessibleText.Location = new Point(286, 484);
            lblLegendAccessibleText.Name = "lblLegendAccessibleText";
            lblLegendAccessibleText.Size = new Size(70, 15);
            lblLegendAccessibleText.TabIndex = 7;
            lblLegendAccessibleText.Tag = "hint";
            lblLegendAccessibleText.Text = "Accessible";
            // 
            // lblLegendBooked
            // 
            lblLegendBooked.BackColor = Color.Gray;
            lblLegendBooked.Location = new Point(378, 484);
            lblLegendBooked.Name = "lblLegendBooked";
            lblLegendBooked.Size = new Size(18, 18);
            lblLegendBooked.TabIndex = 8;
            lblLegendBooked.Tag = "swatch";
            lblLegendBooked.Text = "";
            // 
            // lblLegendBookedText
            // 
            lblLegendBookedText.AutoSize = true;
            lblLegendBookedText.Location = new Point(402, 484);
            lblLegendBookedText.Name = "lblLegendBookedText";
            lblLegendBookedText.Size = new Size(42, 15);
            lblLegendBookedText.TabIndex = 9;
            lblLegendBookedText.Tag = "hint";
            lblLegendBookedText.Text = "Booked";
            // 
            // lblLegendSelected
            // 
            lblLegendSelected.BackColor = Color.DodgerBlue;
            lblLegendSelected.Location = new Point(478, 484);
            lblLegendSelected.Name = "lblLegendSelected";
            lblLegendSelected.Size = new Size(18, 18);
            lblLegendSelected.TabIndex = 10;
            lblLegendSelected.Tag = "swatch";
            lblLegendSelected.Text = "";
            // 
            // lblLegendSelectedText
            // 
            lblLegendSelectedText.AutoSize = true;
            lblLegendSelectedText.Location = new Point(502, 484);
            lblLegendSelectedText.Name = "lblLegendSelectedText";
            lblLegendSelectedText.Size = new Size(56, 15);
            lblLegendSelectedText.TabIndex = 11;
            lblLegendSelectedText.Tag = "hint";
            lblLegendSelectedText.Text = "Selected";
            // 
            // cardSummary
            // 
            cardSummary.Controls.Add(lblSummaryTitle);
            cardSummary.Controls.Add(lblSelectedSeats);
            cardSummary.Controls.Add(lblDivider1);
            cardSummary.Controls.Add(lblPaymentCaption);
            cardSummary.Controls.Add(rbCash);
            cardSummary.Controls.Add(rbCard);
            cardSummary.Controls.Add(lblPaymentNote);
            cardSummary.Controls.Add(lblDivider2);
            cardSummary.Controls.Add(lblTotalCaption);
            cardSummary.Controls.Add(lblTotal);
            cardSummary.Controls.Add(btnConfirm);
            cardSummary.Controls.Add(btnCancel);
            cardSummary.Location = new Point(684, 96);
            cardSummary.Name = "cardSummary";
            cardSummary.Size = new Size(272, 530);
            cardSummary.TabIndex = 2;
            cardSummary.Tag = "card";
            // 
            // lblSummaryTitle
            // 
            lblSummaryTitle.AutoSize = true;
            lblSummaryTitle.Location = new Point(20, 18);
            lblSummaryTitle.Name = "lblSummaryTitle";
            lblSummaryTitle.Size = new Size(84, 15);
            lblSummaryTitle.TabIndex = 0;
            lblSummaryTitle.Tag = "card-title";
            lblSummaryTitle.Text = "Your Booking";
            // 
            // lblSelectedSeats
            // 
            lblSelectedSeats.Location = new Point(20, 58);
            lblSelectedSeats.Name = "lblSelectedSeats";
            lblSelectedSeats.Size = new Size(232, 60);
            lblSelectedSeats.TabIndex = 1;
            lblSelectedSeats.Tag = "body";
            lblSelectedSeats.Text = "Selected seats: none";
            // 
            // lblDivider1
            // 
            lblDivider1.Location = new Point(20, 128);
            lblDivider1.Name = "lblDivider1";
            lblDivider1.Size = new Size(232, 1);
            lblDivider1.TabIndex = 2;
            lblDivider1.Tag = "divider";
            lblDivider1.Text = "";
            // 
            // lblPaymentCaption
            // 
            lblPaymentCaption.AutoSize = true;
            lblPaymentCaption.Location = new Point(20, 146);
            lblPaymentCaption.Name = "lblPaymentCaption";
            lblPaymentCaption.Size = new Size(98, 15);
            lblPaymentCaption.TabIndex = 3;
            lblPaymentCaption.Tag = "caption";
            lblPaymentCaption.Text = "PAYMENT METHOD";
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Checked = true;
            rbCash.Location = new Point(20, 170);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(51, 19);
            rbCash.TabIndex = 4;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            // 
            // rbCard
            // 
            rbCard.AutoSize = true;
            rbCard.Location = new Point(20, 198);
            rbCard.Name = "rbCard";
            rbCard.Size = new Size(116, 19);
            rbCard.TabIndex = 5;
            rbCard.Text = "Card (simulation)";
            rbCard.UseVisualStyleBackColor = true;
            // 
            // lblPaymentNote
            // 
            lblPaymentNote.Location = new Point(20, 230);
            lblPaymentNote.Name = "lblPaymentNote";
            lblPaymentNote.Size = new Size(232, 36);
            lblPaymentNote.TabIndex = 6;
            lblPaymentNote.Tag = "hint";
            lblPaymentNote.Text = "This is a simulation. No real card is charged.";
            // 
            // lblDivider2
            // 
            lblDivider2.Location = new Point(20, 280);
            lblDivider2.Name = "lblDivider2";
            lblDivider2.Size = new Size(232, 1);
            lblDivider2.TabIndex = 7;
            lblDivider2.Tag = "divider";
            lblDivider2.Text = "";
            // 
            // lblTotalCaption
            // 
            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Location = new Point(20, 298);
            lblTotalCaption.Name = "lblTotalCaption";
            lblTotalCaption.Size = new Size(35, 15);
            lblTotalCaption.TabIndex = 8;
            lblTotalCaption.Tag = "caption";
            lblTotalCaption.Text = "TOTAL";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(20, 318);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(105, 15);
            lblTotal.TabIndex = 9;
            lblTotal.Tag = "stat";
            lblTotal.Text = "Total: 0.00 JOD";
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(20, 420);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(232, 46);
            btnConfirm.TabIndex = 10;
            btnConfirm.Tag = "primary";
            btnConfirm.Text = "Confirm Booking";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(20, 474);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(232, 40);
            btnCancel.TabIndex = 11;
            btnCancel.Tag = "secondary";
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SeatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(980, 650);
            Controls.Add(cardSummary);
            Controls.Add(cardSeatMap);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SeatsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "MEU CINEMA - Choose Seats";
            Load += SeatsForm_Load;
            cardSummary.ResumeLayout(false);
            cardSummary.PerformLayout();
            panelSeats.ResumeLayout(false);
            cardSeatMap.ResumeLayout(false);
            cardSeatMap.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeader;
        private Label lblStep;
        private Label lblMovieInfo;
        private Panel cardSeatMap;
        private Label lblScreen;
        private Panel panelSeats;
        private Label lblLegendStandard;
        private Label lblLegendStandardText;
        private Label lblLegendVip;
        private Label lblLegendVipText;
        private Label lblLegendAccessible;
        private Label lblLegendAccessibleText;
        private Label lblLegendBooked;
        private Label lblLegendBookedText;
        private Label lblLegendSelected;
        private Label lblLegendSelectedText;
        private Panel cardSummary;
        private Label lblSummaryTitle;
        private Label lblSelectedSeats;
        private Label lblDivider1;
        private Label lblPaymentCaption;
        private RadioButton rbCash;
        private RadioButton rbCard;
        private Label lblPaymentNote;
        private Label lblDivider2;
        private Label lblTotalCaption;
        private Label lblTotal;
        private Button btnConfirm;
        private Button btnCancel;
    }
}
