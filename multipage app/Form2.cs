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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox2.Text,fid = textBox1.Text,id= textBox3.Text;
            var conn = new NpgsqlConnection(Form1.con);
            conn.Open();
            string query = $"UPDATE test SET id='{id}', name='{name}' where id='{fid}'";
            var cmd = new NpgsqlCommand(query,conn);
            int row = cmd.ExecuteNonQuery();
            MessageBox.Show($"{row} row is updated ");
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            DataTable df = new DataTable();
            string q = $"select * from test where id={id}";
            var cmd2 = new NpgsqlCommand(q,conn);
            var reader = cmd2.ExecuteReader();
            df.Load(reader);
            dataGridView1.DataSource = df;
            conn.Close();

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
