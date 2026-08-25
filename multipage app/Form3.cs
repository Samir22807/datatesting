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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string id = textBox3.Text;
            var conn = new NpgsqlConnection(Form1.con);
            conn.Open();
            string q = $"select * from test where id = '{id}'";
            string qu = $"DELETE FROM test where id = '{id}'";
            textBox3.Clear();
            var cmd = new NpgsqlCommand(q,conn);
            DataTable dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            dataGridView1.DataSource = dt;

            var cmd2 = new NpgsqlCommand(qu,conn);
            int row = cmd2.ExecuteNonQuery();
            conn.Close();
        }
    }
}
