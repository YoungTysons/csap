using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            anvienbox(panel4);
            anvienbox(panel2);
            anvienbox(panel5);
            loadData("23810310034");
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void textBox17_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            chinhsua(panel4);
            chinhsua(panel5);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            anvienbox(panel4);

            anvienbox(panel5);
        }

        private void anvienbox(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.None;
                    textBox.ReadOnly = true;
                    textBox.TabStop = false;
                }
            }
        }
        private void chinhsua(Panel panel)
        {
            foreach (Control control in panel.Controls)
            {
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    textBox.ReadOnly = false;
                    textBox.TabStop = true;
                }
            }
        }
        private void loadData(string mssv)
        {
            using(SqlConnection connection=new SqlConnection(ketnoi.connecttring))
            {
                connection.Open();
                string query = "SELECT * FROM sinhvien where mssv=@mssv";
                SqlCommand cmd= new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@mssv", mssv);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txMSSV.Text = dr["MSSV"].ToString();
                    txHoTen.Text = dr["HoTen"].ToString();
                    txGioiTinh.Text = dr["GioiTinh"].ToString();

                    txTrangThai.Text = dr["TrangThai"].ToString();
                    txLopHoc.Text = dr["LopHoc"].ToString();
                    txBacDaoTao.Text = dr["BacDaoTao"].ToString();
                    txKhoa.Text = dr["Khoa"].ToString();

                    txKhoaHoc.Text = dr["KhoaHoc"].ToString();
                    txNganhHoc.Text = dr["NganhHoc"].ToString();

                    txNgaySinh.Text = dr["NgaySinh"].ToString();
                    txSoCCCD.Text = dr["soCCCD"].ToString();
                    txSdt.Text = dr["sodienthoai"].ToString();
                    txEmail.Text = dr["Email"].ToString();

                    txDiaChi.Text = dr["DiaChilienhe"].ToString();
                    txHoKhau.Text = dr["HoKhau"].ToString();
                    txDantoc.Text = dr["DanToc"].ToString();
                    txTonGiao.Text = dr["TonGiao"].ToString();
                    txQuocTich.Text = dr["QuocTich"].ToString();
                }
                dr.Close();
            }
        }
        }

    }


