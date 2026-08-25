using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace multipage_app
{
    public partial class Form1 : Form
    {
        public static string con = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=1445;";
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           

            var conn = new NpgsqlConnection(con);
            conn.Open();
            string query = "SELECT * FROM test";
            var cmd = new NpgsqlCommand(query, conn);
            var reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = textBox4.Text;
            string id = textBox3.Text;

            var conn = new NpgsqlConnection(con);
            conn.Open();
            string query = $"INSERT INTO test (id, name) VALUES ('{id}','{name}')";
            var cmd = new NpgsqlCommand(query, conn);
            int row = cmd.ExecuteNonQuery();
            MessageBox.Show($"{row} row(s) inserted successfully!");
            textBox4.Clear();
            textBox3.Clear();
            conn.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 updataepage = new Form2();
            updataepage.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 delpage = new Form3();
            delpage.Show();
        }
    }
}
