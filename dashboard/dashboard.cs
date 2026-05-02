using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DASHBOARD
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadDashboardData()
        {
            string search = txtSearch.Text.Trim();
            Dbconnect db = new Dbconnect();

            try
            {
                db.Open();
                string query = "SELECT * FROM guesses WHERE" +
                    "guessname LIKE @search" +
                    "OR roomno LIKE @search" +
                    "OR checkin LIKE @search" +
                    "OR checout LIKE @search";

                MySqlConnection conn = db.Connection;

                //Create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                 new MySql.Data.MySqlClient.MySqlCommand(query,db.Connection);
                // Add parameters
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                //Declare DataAdpater for Data Table with the query result

                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                // Create a Data Table
                System.Data.DataTable table = new System.Data.DataTable();
                //Fill Table
                adapter.Fill(table);
                dgvGuesses.DataSource = table;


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
                string occupiedQuery = "SELECT COUNT(*) FROM rooms WHERE occupied_room='Occupied'";
                MySqlCommand cmd2 = new MySqlCommand(occupiedQuery, conn);
                int occupiedRooms = Convert.ToInt32(cmd2.ExecuteScalar());

                // =========================
                // AVAILABLE ROOMS
                // =========================
                int availableRooms = totalRooms - occupiedRooms;

                // =========================
                // CHECK IN TODAY
                // =========================
                string checkInQuery = "SELECT COUNT(*) FROM guesses WHERE DATE(check_in)=CURDATE()";
                MySqlCommand cmd3 = new MySqlCommand(checkInQuery, conn);
                int checkInToday = Convert.ToInt32(cmd3.ExecuteScalar());

                // =========================
                // CHECK OUT TODAY
                // =========================
                string checkOutQuery = "SELECT COUNT(*) FROM guesses WHERE DATE(check_out)=CURDATE()";
                MySqlCommand cmd4 = new MySqlCommand(checkOutQuery, conn);
                int checkOutToday = Convert.ToInt32(cmd4.ExecuteScalar());



                // =========================
                // SHOW VALUES TO LABELS
                // =========================
                lblTotalRoomsNumber.Text = totalRooms.ToString();
                lblAvailableRoomsNumber.Text = availableRooms.ToString();
                lblOccupiedRoomsNumber.Text = occupiedRooms.ToString();
                lblCheckInNumber.Text = checkInToday.ToString();
                lblCheckOutNumber.Text = checkOutToday.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void dashboard_Load(object sender, EventArgs e)
        {

            LoadDashboardData();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblOccupiedRoomsNumber_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTotalRoomsNumber_Click(object sender, EventArgs e)
        {

        }

        private void btnSaveRecord_Click(object sender, EventArgs e)
        {
            string firstname = txtFirstName.Text;
            string lastname = txtLastName.Text;
            string type = cmdRoomType.Text;
            string checkin = txtCheckIn.Text;
            string checkout = txtCheckOut.Text;

            if (string.IsNullOrEmpty(firstname)
                || string.IsNullOrEmpty(lastname)
                || string.IsNullOrEmpty(type)
                || string.IsNullOrEmpty(checkin)
                || string.IsNullOrEmpty(checkout))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }
            Dbconnect db = new Dbconnect();
            try
            {
                db.Open();
                string query = "INSERT INTO guesses (first_name, last_name, room_type, check_in, check_out) VALUES (@firstName, @lastName, @roomType, @checkIn, @checkOut)";
                MySqlCommand cmd = new MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@firstName", firstname);
                cmd.Parameters.AddWithValue("@lastName", lastname);
                cmd.Parameters.AddWithValue("@roomType", type);
                cmd.Parameters.AddWithValue("@checkIn", checkin);
                cmd.Parameters.AddWithValue("@checkOut", checkout);
                cmd.ExecuteNonQuery();
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
