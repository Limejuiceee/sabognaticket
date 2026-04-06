using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace obrence

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=Data Source=DESKTOP-8G7EHBD\SQLEXPRESS;Initial Catalog=ticketdb;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("inser into usertab values (@id,@movie@Ticket)", con );
            cmd.Parameters.AddWithValue("@ID", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@Movies", comboBoxMovies.GetItemText(comboBoxMovies.SelectedItem));
            cmd.Parameters.AddWithValue("@Ticket", (textBox2.Text));
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Submitted Successfully");
        }





        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadMoviesIntoComboBox();
        }

        private void LoadMoviesIntoComboBox()
        {
            var cs = ConfigurationManager.ConnectionStrings["MovieDb"].ConnectionString;
            using var conn = new SqlConnection(cs);
            conn.Open();
            // RTRIM: nchar pads with spaces so titles look wrong without trim
            using var cmd = new SqlCommand(
                "SELECT ID, RTRIM(Movie) AS Movie FROM dbo.Movie ORDER BY Movie;",
                conn);
            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);
            comboBoxMovies.DisplayMember = "Movie";  // what user sees
            comboBoxMovies.ValueMember = "ID";       // hidden key (for later use)
            comboBoxMovies.DataSource = table;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxMovies.SelectedValue == null)
            {
                MessageBox.Show("Please select a movie first.");
                return;
            }

            int movieId = Convert.ToInt32(comboBoxMovies.SelectedValue);

            Form2 f2 = new Form2(); // 🔥 pass movieId
            f2.Show();
        }
    }
}
