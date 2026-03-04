using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Functionpoint_demo1
{
    public partial class Functionpoint : Form
    {
        public Functionpoint()
        {
            InitializeComponent();
        }

        Boolean check(String temp)
        {
            if(temp!=null)
            {
                return int.TryParse(temp, out _); //trả về kiểu số nguyên
            }
            else
                return false;
        }

        private void textBoxEI_TextChanged_1(object sender, EventArgs e)
        {
            if (check(textBoxEI.Text) == false) // Nếu kiểu dữ liệu EI nhập là sai
            {
                textBoxEI.Text = "Incorrect value!";
                textBoxEI.ForeColor = Color.Red;
            }
            else
            {
                textBoxEI.ForeColor = SystemColors.ControlText;
            }
        }
        private void EI_Keydown(object sender, KeyEventArgs e)
        {
            if (textBoxEI.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxEI.Text = "0";
                }
            }
        }

        private void textBoxEO_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxEO.Text)==false)
            {
                textBoxEO.Text = "Incorrect value!";
                textBoxEO.ForeColor = Color.Red;   
            }
            else
            {
                textBoxEO.ForeColor = SystemColors.ControlText;
            }    
        }
        private void EO_KeyDown(object sender, KeyEventArgs e)
        {
            if(textBoxEO.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxEO.Text = "0";
                }
            }    
        }

        private void textBoxEQ_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxEQ.Text) == false)
            {
                textBoxEQ.Text = "Incorrect value!";
                textBoxEQ.ForeColor = Color.Red;
            }
            else
            {
                textBoxEQ.ForeColor = SystemColors.ControlText;
            }
        }
        private void EQ_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxEQ.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxEQ.Text = "0";
                }
            }
        }

        private void textBoxILF_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxILF.Text) == false)
            {
                textBoxILF.Text = "Incorrect value!";
                textBoxILF.ForeColor = Color.Red;
            }
            else
            {
                textBoxILF.ForeColor = SystemColors.ControlText;
            }
        }
        private void ILF_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxILF.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxILF.Text = "0";
                }
            }
        }

        private void textBoxEIF_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxEIF.Text) == false)
            {
                textBoxEIF.Text = "Incorrect value!";
                textBoxEIF.ForeColor = Color.Red;
            }
            else
            {
                textBoxEIF.ForeColor = SystemColors.ControlText;
            }
        }
        private void EIF_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxEIF.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxEIF.Text = "0";
                }
            }
        }

        String resultPanel(Panel panel) //check xem các radiobutton trong mỗi panel được tick chưa và trả về data
        {
            foreach(RadioButton radio in panel.Controls) 
            {
                if(radio.Checked) 
                {
                    return radio.Tag.ToString();
                }
            }
            MessageBox.Show("Chưa tick Scale");
            return string.Empty;
        }
        private void btnCaculate_Click(object sender, EventArgs e)
        {
            double UFC = 0;
            double VAF = 0;
            if (textBoxEI.Text.Length > 0 && textBoxEO.Text.Length > 0 && textBoxEQ.Text.Length >0
                && textBoxEIF.Text.Length > 0 && textBoxILF.Text.Length>0) //nếu các giá trị có tồn tại
            {
                UFC = 4 * Convert.ToInt32(textBoxEI.Text)
                    + 5 * Convert.ToInt32(textBoxEO.Text)
                    + 4 * Convert.ToInt32(textBoxEQ.Text)
                    + 7 * Convert.ToInt32(textBoxEIF.Text)
                    + 10 * Convert.ToInt32(textBoxILF.Text);
                lableResultUFC.Text = UFC.ToString();//Kết quả UFC
            } 
            else
            {
                MessageBox.Show("Bạn hãy nhập đầy đủ các thông tin !");
            }    

            //tổng Fj
            int Fj = Convert.ToInt32(resultPanel(panelF1)) + Convert.ToInt32(resultPanel(panelF2)) + Convert.ToInt32(resultPanel(panelF3))
                   + Convert.ToInt32(resultPanel(panelF4)) + Convert.ToInt32(resultPanel(PanelF5)) + Convert.ToInt32(resultPanel(PanelF6))
                   + Convert.ToInt32(resultPanel(PanelF7)) + Convert.ToInt32(resultPanel(PanelF8)) + Convert.ToInt32(resultPanel(PanelF9))
                   + Convert.ToInt32(resultPanel(PanelF10)) + Convert.ToInt32(resultPanel(PanelF11)) + Convert.ToInt32(resultPanel(PanelF12))
                   +Convert.ToInt32(resultPanel(PanelF13)) + Convert.ToInt32(resultPanel(PanelF14));
            VAF = 0.65 + 0.01*Fj;
            lableResultVAF.Text = VAF.ToString();//Kết quả VAF

            double FP = UFC * VAF;
            labelResultTotal.Text = FP.ToString(); //Kết quả FP cuối cùng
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

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
