using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Numerics;
using UseCaseDemo1;






namespace Functionpoint_demo1
{
    public partial class VAF : Form
    {
        public static VAF instance;
        public Label lb;
        public VAF()
        {
            InitializeComponent();
            instance = this;
            lb = lb_label;
        }

        String resultPanel(Panel panel) //check xem các radiobutton trong mỗi panel được tick chưa và trả về data
        {
            foreach (RadioButton radio in panel.Controls)
            {
                if (radio.Checked)
                {
                    return radio.Tag.ToString();
                }
            }
            MessageBox.Show("Chưa tick Scale");
            return string.Empty;
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            this.InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        Label lb_label = new Label();
        private void button1_Click(object sender, EventArgs e)
        {


            //tổng Fj
            int Fj = Convert.ToInt32(resultPanel(panelF1)) + Convert.ToInt32(resultPanel(panelF2)) + Convert.ToInt32(resultPanel(panelF3))
                   + Convert.ToInt32(resultPanel(panelF4)) + Convert.ToInt32(resultPanel(PanelF5)) + Convert.ToInt32(resultPanel(PanelF6))
                   + Convert.ToInt32(resultPanel(PanelF7)) + Convert.ToInt32(resultPanel(PanelF8)) + Convert.ToInt32(resultPanel(PanelF9))
                   + Convert.ToInt32(resultPanel(PanelF10)) + Convert.ToInt32(resultPanel(PanelF11)) + Convert.ToInt32(resultPanel(PanelF12))
                   + Convert.ToInt32(resultPanel(PanelF13)) + Convert.ToInt32(resultPanel(PanelF14));
            double vaf = 0.65 + 0.01 * Fj; //Kết quả VAF
            lb_label.Text = vaf.ToString();
            // Nếu kết quả total UUCW > 0 thì hiển thị nút next
            if (vaf > 0)
            {
                btnNext.Visible = true;
                UCP uucp = new UCP();
                uucp.Show(); // hiển thị Form 
                this.Hide();// Ẩn form hien tai
            }
            else
            {
                MessageBox.Show("UUCW không thể rỗng! Vui lòng nhập đầy đủ");
                btnNext.Visible = false;
            }
        }

        private void VAF_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //trở về trang UAW
            UAW uAW = new UAW();
            uAW.Show();
            this.Close();
        }
    }
}
