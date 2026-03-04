using Functionpoint_demo1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UseCaseDemo1
{
    public partial class UAW : Form
    {
        public static UAW instance;
        public Label lb;
        public UAW()
        {
            InitializeComponent();
            instance = this;
            lb = lbResult;
        }





        //
        private void button2_Click(object sender, EventArgs e)
        {
            //trở về trang UUCW
            UUCW uAW = new UUCW();
            uAW.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int temp = Convert.ToInt32(lbResult.Text);
            // Nếu kết quả total UAW > 0 thì hiển thị nút next
            if (temp > 0)
            {
                lbResult.Visible = true;
                VAF vaf = new VAF();
                vaf.Show();
                this.Hide();// Ẩn form của UAW
            }
            else
            {
                MessageBox.Show("UAW không thể rỗng! Vui lòng nhập đầy đủ");
                lbResult.Text = "0";
            }
        }
        Boolean check(String temp)
        {
            if (temp != null)
            {
                return int.TryParse(temp, out _); // trả về số
            }
            return false;
        }

        private void textBoxSimple_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxSimple.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textBoxSimple.Text = "Incorrect value!";
                textBoxSimple.ForeColor = Color.Red;
            }
            else
            {
                textBoxSimple.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }

        private void keyDownSimpleUAW(object sender, KeyEventArgs e)
        {
            if (textBoxSimple.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxSimple.Text = "0";
                }
            }
        }

        private void textBoxAverage_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxAverage.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textBoxAverage.Text = "Incorrect value!";
                textBoxAverage.ForeColor = Color.Red;
            }
            else
            {
                textBoxAverage.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }

        private void keyDownAvgUAW(object sender, KeyEventArgs e)
        {
            if (textBoxAverage.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxAverage.Text = "0";
                }
            }
        }

        private void textBoxComplex_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxComplex.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textBoxComplex.Text = "Incorrect value!";
                textBoxComplex.ForeColor = Color.Red;
            }
            else
            {
                textBoxComplex.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }
        private void keyDownComp(object sender, KeyEventArgs e)
        {
            if (textBoxComplex.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxComplex.Text = "0";
                }
            }
        }

        private void btnCaculate_Click(object sender, EventArgs e)
        {
            lbSimpleUAW.Text = textBoxSimple.Text;
            lbAverageUAW.Text = textBoxAverage.Text;
            lbComplexUAW.Text = textBoxComplex.Text;

            //Kết quả của Simple, Average, Complex
            // Check xem nó đúng kiểu dữ liệu là số chưa đã
            if (check(lbSimpleUAW.Text) == false || check(lbAverageUAW.Text) == false || check(lbComplexUAW.Text) == false)
            {
                MessageBox.Show("Lỗi kiểu dữ liệu");
            }
            int resultSimple = Convert.ToInt32(lbSimpleUAW.Text);
            int resultAverage = Convert.ToInt32(lbAverageUAW.Text) * 2;
            int resultComplex = Convert.ToInt32(lbComplexUAW.Text) * 3;


            lbResultSimp.Text = resultSimple.ToString();
            lbResultAv.Text = resultAverage.ToString();
            lbResultCom.Text = resultComplex.ToString();

            //Kết quả của UAW
            int total = resultSimple + resultAverage + resultComplex;
            lbResult.Text = total.ToString();

            if (total > 0)
            {
                label20.Text = "Successful Calculation!";
                label20.ForeColor = Color.Green;
            }
        }

        private void UAW_Load(object sender, EventArgs e)
        {

        }


        private void lbResultTotalUAW_Click(object sender, EventArgs e)
        {

        }

        //Truyền dữ liệu kết quả cho trang UUCP
    }
}
