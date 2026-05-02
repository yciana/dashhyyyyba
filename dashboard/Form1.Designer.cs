namespace DASHBOARD
{
    partial class Form1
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            guna2GradientPanel1 = new Guna.UI2.WinForms.Guna2GradientPanel();
            dgvGuesses = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pictureBox1 = new PictureBox();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            panel7 = new Panel();
            lblCheckOutNumber = new Label();
            lblCheckOutToday = new Label();
            panel6 = new Panel();
            lblCheckInNumber = new Label();
            lblCheckInToday = new Label();
            panel5 = new Panel();
            lblOccupiedRoomsNumber = new Label();
            lblOccupiedRooms = new Label();
            panel4 = new Panel();
            lblAvailableRoomsNumber = new Label();
            lblAvailableRooms = new Label();
            panel3 = new Panel();
            lblTotalRoomsNumber = new Label();
            lblTotalRooms = new Label();
            guna2GradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuesses).BeginInit();
            guna2CustomGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel7.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // guna2GradientPanel1
            // 
            guna2GradientPanel1.Controls.Add(dgvGuesses);
            guna2GradientPanel1.Controls.Add(guna2CustomGradientPanel1);
            guna2GradientPanel1.Controls.Add(guna2HtmlLabel1);
            guna2GradientPanel1.Controls.Add(panel7);
            guna2GradientPanel1.Controls.Add(panel6);
            guna2GradientPanel1.Controls.Add(panel5);
            guna2GradientPanel1.Controls.Add(panel4);
            guna2GradientPanel1.Controls.Add(panel3);
            guna2GradientPanel1.CustomizableEdges = customizableEdges3;
            guna2GradientPanel1.FillColor = Color.Black;
            guna2GradientPanel1.FillColor2 = Color.ForestGreen;
            guna2GradientPanel1.Location = new Point(1, 0);
            guna2GradientPanel1.Name = "guna2GradientPanel1";
            guna2GradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2GradientPanel1.Size = new Size(1076, 572);
            guna2GradientPanel1.TabIndex = 0;
            guna2GradientPanel1.Paint += guna2GradientPanel1_Paint;
            // 
            // dgvGuesses
            // 
            dgvGuesses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGuesses.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvGuesses.Location = new Point(552, 203);
            dgvGuesses.Name = "dgvGuesses";
            dgvGuesses.RowHeadersWidth = 51;
            dgvGuesses.Size = new Size(524, 74);
            dgvGuesses.TabIndex = 14;
            dgvGuesses.CellContentClick += dgvGuesses_CellContentClick;
            // 
            // Column1
            // 
            Column1.HeaderText = "Guest name";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Room no.";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Check In";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Check Out";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.Controls.Add(guna2HtmlLabel2);
            guna2CustomGradientPanel1.Controls.Add(pictureBox1);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges1;
            guna2CustomGradientPanel1.FillColor = Color.Black;
            guna2CustomGradientPanel1.FillColor2 = Color.ForestGreen;
            guna2CustomGradientPanel1.FillColor3 = Color.Black;
            guna2CustomGradientPanel1.FillColor4 = Color.ForestGreen;
            guna2CustomGradientPanel1.Location = new Point(4, 4);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2CustomGradientPanel1.Size = new Size(278, 570);
            guna2CustomGradientPanel1.TabIndex = 13;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.ForeColor = Color.White;
            guna2HtmlLabel2.Location = new Point(22, 8);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(239, 47);
            guna2HtmlLabel2.TabIndex = 28;
            guna2HtmlLabel2.Text = "THE MEDIRIAN";
            guna2HtmlLabel2.Click += guna2HtmlLabel2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._674164681_1244947497721428_1129433986384842083_n;
            pictureBox1.Location = new Point(22, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(239, 128);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 27;
            pictureBox1.TabStop = false;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(735, 25);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(322, 47);
            guna2HtmlLabel1.TabIndex = 12;
            guna2HtmlLabel1.Text = "HOTEL DASHBOARD";
            // 
            // panel7
            // 
            panel7.BackColor = SystemColors.ControlLightLight;
            panel7.Controls.Add(lblCheckOutNumber);
            panel7.Controls.Add(lblCheckOutToday);
            panel7.Location = new Point(912, 87);
            panel7.Name = "panel7";
            panel7.Size = new Size(150, 100);
            panel7.TabIndex = 11;
            // 
            // lblCheckOutNumber
            // 
            lblCheckOutNumber.AutoSize = true;
            lblCheckOutNumber.Font = new Font("Sylfaen", 44.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckOutNumber.Location = new Point(31, 17);
            lblCheckOutNumber.Name = "lblCheckOutNumber";
            lblCheckOutNumber.Size = new Size(114, 96);
            lblCheckOutNumber.TabIndex = 11;
            lblCheckOutNumber.Text = "00";
            lblCheckOutNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCheckOutToday
            // 
            lblCheckOutToday.AutoSize = true;
            lblCheckOutToday.Location = new Point(3, 1);
            lblCheckOutToday.Name = "lblCheckOutToday";
            lblCheckOutToday.Size = new Size(128, 20);
            lblCheckOutToday.TabIndex = 10;
            lblCheckOutToday.Text = "Check-Outs Today";
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.ControlLightLight;
            panel6.Controls.Add(lblCheckInNumber);
            panel6.Controls.Add(lblCheckInToday);
            panel6.Location = new Point(756, 87);
            panel6.Name = "panel6";
            panel6.Size = new Size(150, 100);
            panel6.TabIndex = 10;
            // 
            // lblCheckInNumber
            // 
            lblCheckInNumber.AutoSize = true;
            lblCheckInNumber.Font = new Font("Sylfaen", 44.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCheckInNumber.Location = new Point(28, 19);
            lblCheckInNumber.Name = "lblCheckInNumber";
            lblCheckInNumber.Size = new Size(114, 96);
            lblCheckInNumber.TabIndex = 11;
            lblCheckInNumber.Text = "00";
            lblCheckInNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCheckInToday
            // 
            lblCheckInToday.AutoSize = true;
            lblCheckInToday.Location = new Point(3, 1);
            lblCheckInToday.Name = "lblCheckInToday";
            lblCheckInToday.Size = new Size(116, 20);
            lblCheckInToday.TabIndex = 10;
            lblCheckInToday.Text = "Check-Ins Today";
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.ControlLightLight;
            panel5.Controls.Add(lblOccupiedRoomsNumber);
            panel5.Controls.Add(lblOccupiedRooms);
            panel5.Location = new Point(600, 87);
            panel5.Name = "panel5";
            panel5.Size = new Size(150, 100);
            panel5.TabIndex = 9;
            // 
            // lblOccupiedRoomsNumber
            // 
            lblOccupiedRoomsNumber.AutoSize = true;
            lblOccupiedRoomsNumber.Font = new Font("Sylfaen", 44.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOccupiedRoomsNumber.Location = new Point(24, 19);
            lblOccupiedRoomsNumber.Name = "lblOccupiedRoomsNumber";
            lblOccupiedRoomsNumber.Size = new Size(114, 96);
            lblOccupiedRoomsNumber.TabIndex = 12;
            lblOccupiedRoomsNumber.Text = "00";
            lblOccupiedRoomsNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOccupiedRooms
            // 
            lblOccupiedRooms.AutoSize = true;
            lblOccupiedRooms.Location = new Point(3, 1);
            lblOccupiedRooms.Name = "lblOccupiedRooms";
            lblOccupiedRooms.Size = new Size(122, 20);
            lblOccupiedRooms.TabIndex = 11;
            lblOccupiedRooms.Text = "Occupied Rooms";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlLightLight;
            panel4.Controls.Add(lblAvailableRoomsNumber);
            panel4.Controls.Add(lblAvailableRooms);
            panel4.Location = new Point(444, 87);
            panel4.Name = "panel4";
            panel4.Size = new Size(150, 100);
            panel4.TabIndex = 8;
            // 
            // lblAvailableRoomsNumber
            // 
            lblAvailableRoomsNumber.AutoSize = true;
            lblAvailableRoomsNumber.Font = new Font("Sylfaen", 44.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAvailableRoomsNumber.Location = new Point(33, 21);
            lblAvailableRoomsNumber.Name = "lblAvailableRoomsNumber";
            lblAvailableRoomsNumber.Size = new Size(114, 96);
            lblAvailableRoomsNumber.TabIndex = 10;
            lblAvailableRoomsNumber.Text = "00";
            lblAvailableRoomsNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAvailableRooms
            // 
            lblAvailableRooms.AutoSize = true;
            lblAvailableRooms.Location = new Point(3, 1);
            lblAvailableRooms.Name = "lblAvailableRooms";
            lblAvailableRooms.Size = new Size(121, 20);
            lblAvailableRooms.TabIndex = 9;
            lblAvailableRooms.Text = "Available Rooms";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.Controls.Add(lblTotalRoomsNumber);
            panel3.Controls.Add(lblTotalRooms);
            panel3.Location = new Point(288, 86);
            panel3.Name = "panel3";
            panel3.Size = new Size(150, 100);
            panel3.TabIndex = 7;
            panel3.Paint += panel3_Paint;
            // 
            // lblTotalRoomsNumber
            // 
            lblTotalRoomsNumber.AutoSize = true;
            lblTotalRoomsNumber.BackColor = SystemColors.ControlLightLight;
            lblTotalRoomsNumber.BorderStyle = BorderStyle.FixedSingle;
            lblTotalRoomsNumber.Font = new Font("Sylfaen", 44.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRoomsNumber.Location = new Point(29, 20);
            lblTotalRoomsNumber.Name = "lblTotalRoomsNumber";
            lblTotalRoomsNumber.Size = new Size(116, 98);
            lblTotalRoomsNumber.TabIndex = 9;
            lblTotalRoomsNumber.Text = "00";
            lblTotalRoomsNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalRooms
            // 
            lblTotalRooms.AutoSize = true;
            lblTotalRooms.Location = new Point(3, 1);
            lblTotalRooms.Name = "lblTotalRooms";
            lblTotalRooms.Size = new Size(92, 20);
            lblTotalRooms.TabIndex = 8;
            lblTotalRooms.Text = "Total Rooms";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 51, 73);
            ClientSize = new Size(1072, 577);
            Controls.Add(guna2GradientPanel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            guna2GradientPanel1.ResumeLayout(false);
            guna2GradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGuesses).EndInit();
            guna2CustomGradientPanel1.ResumeLayout(false);
            guna2CustomGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel guna2GradientPanel1;
        private Panel panel7;
        private Label lblCheckOutNumber;
        private Label lblCheckOutToday;
        private Panel panel6;
        private Label lblCheckInNumber;
        private Label lblCheckInToday;
        private Panel panel5;
        private Label lblOccupiedRoomsNumber;
        private Label lblOccupiedRooms;
        private Panel panel4;
        private Label lblAvailableRoomsNumber;
        private Label lblAvailableRooms;
        private Panel panel3;
        private Label lblTotalRoomsNumber;
        private Label lblTotalRooms;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private DataGridView dgvGuesses;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
    }
}
