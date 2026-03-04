using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace DRE
{
    public partial class DRE2 : Form
    {
        public DRE2()
        {
            InitializeComponent();
        }
        float a, b, ketqua;


        public bool Nhap()
        {
            if (float.TryParse(txt_SoA.Text, out a))
                if (float.TryParse(txt_SoB.Text, out b))
                {
                    return true;
                }
                else MessageBox.Show("Incorrect data type input for Total defects");
            else MessageBox.Show("Incorrect data type input for Total defects before release");
            return false;
        }



        private void btn_clear_Click(object sender, EventArgs e)
        {
          this.Controls.Clear();
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Nhap() == true)
                if (b != 0)
                    ketqua = a / b;
                else MessageBox.Show("Total defects  Not Equal To 0");
            txt_KetQua.Text = ketqua.ToString();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        int tim = 0;
        private void btn_Final_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are you sure you want to close?", "Announcement"
                , MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                tim = 1;
                Application.Exit();
                //Application.ExitThread();
            }

        }

        private void DRE_Load(object sender, EventArgs e)
        {

        }
    }
}
