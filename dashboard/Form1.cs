
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace DASHBOARD
{
    public partial class Form1 : Form

    {

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvGuesses_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
         
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private string connString = "Data Source=hotel.db";

        public Form1()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        //private void LoadDashboardData()
        //{
        //    using (var db = new MySqlConnection(connString))
        //    {
        //        db.Open();

        //        // 1. Fetch the Guest List for the Table
        //        string query = "SELECT * FROM guesses";
        //        MySqlCommand cmd = new MySqlCommand(query, db);
        //        dgvGuesses.DataSource = query;

        //        // 2. Calculate Dashboard Stats
        //        //int totalRooms = 50; // Manual constant or from another table
        //        //int occupied = guests.Count;
        //        //int checkInsToday = guests.Count(g => g.check_in == DateTime.Now.Day);
        //        //int checkOutsToday = guests.Count(g => g.check_out == DateTime.Now.Day);

        //        //// 3. Update the UI Labels
        //        //lblTotalRooms.Text = totalRooms.ToString("00");
        //        //lblOccupiedRooms.Text = occupied.ToString("00");
        //        //lblAvailableRooms.Text = (totalRooms - occupied).ToString("00");
        //        //lblCheckInToday.Text = checkInsToday.ToString("00");
        //        //lblCheckOutToday.Text = checkOutsToday.ToString("00");
        //    }

        private void LoadDashboardData()
        {
            Dbconnect db = new Dbconnect();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                
                db.Open();
                // =========================
                // SHOW GUEST LIST
                // =========================
                string guestQuery = "SELECT * FROM guesses";
                MySqlDataAdapter da = new MySqlDataAdapter(guestQuery, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvGuesses.DataSource = dt;

                // =========================
                // TOTAL ROOMS
                // =========================
                string totalRoomsQuery = "SELECT COUNT(*) FROM rooms";
                MySqlCommand cmd1 = new MySqlCommand(totalRoomsQuery, conn);
                int totalRooms = Convert.ToInt32(cmd1.ExecuteScalar());

                // =========================
                // OCCUPIED ROOMS
                // =========================
                string occupiedQuery = "SELECT COUNT(*) FROM rooms WHERE status='Occupied'";
                MySqlCommand cmd2 = new MySqlCommand(occupiedQuery, conn);
                int occupiedRooms = Convert.ToInt32(cmd2.ExecuteScalar());

                // =========================
                // AVAILABLE ROOMS
                // =========================
                int availableRooms = totalRooms - occupiedRooms;

                // =========================
                // CHECK IN TODAY
                // =========================
                string checkInQuery = "SELECT COUNT(*) FROM guests WHERE DATE(check_in)=CURDATE()";
                MySqlCommand cmd3 = new MySqlCommand(checkInQuery, conn);
                int checkInToday = Convert.ToInt32(cmd3.ExecuteScalar());

                // =========================
                // CHECK OUT TODAY
                // =========================
                string checkOutQuery = "SELECT COUNT(*) FROM guests WHERE DATE(check_out)=CURDATE()";
                MySqlCommand cmd4 = new MySqlCommand(checkOutQuery, conn);
                int checkOutToday = Convert.ToInt32(cmd4.ExecuteScalar());

                // =========================
                // TOTAL SALES
                // =========================
                string salesQuery = "SELECT IFNULL(SUM(total_amount),0) FROM payments";
                MySqlCommand cmd5 = new MySqlCommand(salesQuery, conn);
                decimal totalSales = Convert.ToDecimal(cmd5.ExecuteScalar());

                // =========================
                // TOTAL PROFIT
                // =========================
                string profitQuery = "SELECT IFNULL(SUM(profit),0) FROM payments";
                MySqlCommand cmd6 = new MySqlCommand(profitQuery, conn);
                decimal totalProfit = Convert.ToDecimal(cmd6.ExecuteScalar());

                // =========================
                // SHOW VALUES TO LABELS
                // =========================
                lblTotalRooms.Text = totalRooms.ToString();
                lblOccupiedRooms.Text = occupiedRooms.ToString();
                lblAvailableRooms.Text = availableRooms.ToString();
                lblCheckInToday.Text = checkInToday.ToString();
                lblCheckOutToday.Text = checkOutToday.ToString();
            }
        }

    }
}
