using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace evmForm
{
    public partial class EVM : Form
    {
        double PV, EV, AC, BAC, CV, CPI, SV, SPI, EAC, ETC, VAC;
        public EVM()
        {
            InitializeComponent();
        }

        public double PV1 { get => PV; set => PV = value; }
        public double EV1 { get => EV; set => EV = value; }
        public double AC1 { get => AC; set => AC = value; }
        public double BAC1 { get => BAC; set => BAC = value; }


        public double CV1 { get => CV; set => CV = value; }


        public double CPI1 { get => CPI; set => CPI = value; }
        public double SV1 { get => SV; set => SV = value; }
        public double SPI1 { get => SPI; set => SPI = value; }
        public double EAC1 { get => EAC; set => EAC = value; }
        public double ETC1 { get => ETC; set => ETC = value; }
        public double VAC1 { get => VAC; set => VAC = value; }
        Boolean check(String temp)
        {
            if (temp != null)
            {
                return int.TryParse(temp, out _); //trả về kiểu số nguyên
            }
            else
                return false;
        }

        private void textBoxPV_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxPV.Text) == false)
            {
                textBoxPV.Text = "Incorrect value!";
                textBoxPV.ForeColor = Color.Red;
            }
            else
            {
                textBoxPV.ForeColor = SystemColors.ControlText;
            }
        }

        //Keydown
        private void PV_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxPV.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxPV.Text = "0";
                }
            }
        }


        private void textBoxAC_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxAC.Text) == false)
            {
                textBoxAC.Text = "Incorrect value!";
                textBoxAC.ForeColor = Color.Red;
            }
            else
            {
                textBoxAC.ForeColor = SystemColors.ControlText;
            }
        }

        //Keydown
        private void AC_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxAC.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxAC.Text = "0";
                }
            }
        }

        private void textBoxEV_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxEV.Text) == false)
            {
                textBoxEV.Text = "Incorrect value!";
                textBoxEV.ForeColor = Color.Red;
            }
            else
            {
                textBoxEV.ForeColor = SystemColors.ControlText;
            }
        }

        //Keydown
        private void EV_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxEV.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxEV.Text = "0";
                }
            }
        }

        private void textBoxBAC_TextChanged(object sender, EventArgs e)
        {
            if (check(textBoxBAC.Text) == false)
            {
                textBoxBAC.Text = "Incorrect value!";
                textBoxBAC.ForeColor = Color.Red;
            }
            else
            {
                textBoxBAC.ForeColor = SystemColors.ControlText;
            }
        }
        //Keydown
        private void BAC_KeyDown(object sender, KeyEventArgs e)
        {
            if (textBoxBAC.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textBoxBAC.Text = "0";
                }
            }
        }

        private void calculatebtn_Click(object sender, EventArgs e)
        {

            if (textBoxPV.Text.Length > 0 && textBoxPV.Text != "Incorrect value!" && textBoxAC.Text.Length > 0 && textBoxAC.Text != "Incorrect value!"
                && textBoxBAC.Text != "Incorrect value!" && textBoxBAC.Text.Length > 0 && textBoxEV.Text.Length > 0 && textBoxEV.Text != "Incorrect value!")
            {
                PV = double.Parse(textBoxPV.Text);
                EV = double.Parse(textBoxEV.Text);
                AC = double.Parse(textBoxAC.Text);
                BAC = double.Parse(textBoxBAC.Text);
                //CV
                CV = EV - AC;
                tbcv.Text = CV.ToString();
                if (CV < 0)
                    cvConclusiontb.Text = "CV âm cho thấy bạn đang vượt chi phí so với kế hoạch";
                else if (CV > 0)
                    cvConclusiontb.Text = " CV dương cho thấy bạn đang tiêu ít chi phí hơn so với kế hoạch";
                else
                    cvConclusiontb.Text = " CV bằng 0 cho thấy dự án đang chi kinh phí theo đúng kế hoạch";
                //CPI
                CPI = EV / AC;
                tbcpi.Text = CPI.ToString();
                if (CPI < 1)
                    cpiConclusiontb.Text = "CPI nhỏ hơn 1 cho thấy dự án đang chi tiêu vượt kế hoạch";
                else if (CPI > 1)
                    cpiConclusiontb.Text = " CPI lớn hơn 1 cho thấy dự án đang chi tiêu ít hơn kế hoạch";
                else
                    cpiConclusiontb.Text = "CPI bằng 1 cho thấy dự án chi theo đúng kế hoạch";

                //SPI
                SPI = EV / PV;
                tbspi.Text = SPI.ToString();
                if (SPI < 1)
                    spiConclusiontb.Text = " SPI bé hơn 1 cho thấy dự án đang tiến triển chậm tiến độ so với kế hoạch";
                else if (SPI > 1)
                    spiConclusiontb.Text = "SPI lớn hơn 1 cho thấy dự án đang tiến triển nhanh hơn kế hoạch";
                else
                    spiConclusiontb.Text = " SPI bằng 1 cho thấy dự án đi theo đúng tiến độ";
                //SV
                SV = EV - PV;
                tbsv.Text = SV.ToString();
                if (SV < 0)
                    svConclusiontb.Text = " SV âm cho thấy tiến độ thực hiện chậm hơn so với kế hoạch";
                else if (SV > 0)
                    svConclusiontb.Text = "SV dương cho thấy tiến độ thực hiện nhanh hơn so với kế hoạch";
                else
                    svConclusiontb.Text = " SV bằng 0 cho thấy tiến độ thực hiện đang theo đúng kế hoạch";

                //EAC
                EAC = AC + (BAC - EV) / CPI;
                tbeac.Text = EAC.ToString();
                if (EAC > BAC)
                    eacConclusiontb.Text = "Chi phí tổng cộng ước lượng > BAC cho thấy dự án cần chi nhiều hơn ngân sách ban đầu";
                else if (EAC < BAC)
                    eacConclusiontb.Text = "Chi phí tổng cộng ước lượng < BAC cho thấy dự án chi ít hơn ngân sách ban đầu";
                else
                    eacConclusiontb.Text = "Chi phí tổng cộng ước lượng = BAC cho thấy dự án chi đúng ngân sách ban đầu";
                //ETC
                ETC = EAC - AC;
                tbetc.Text = ETC.ToString();
                etcConclusiontb.Text = "Chi phí ước tính còn lại để hoàn thành dự án là " + ETC.ToString();
                //VAC
                VAC = BAC - EAC;
                tbvac.Text = VAC.ToString();
                if (VAC < 0)
                    vacConclusiontb.Text = "VAC lớn hơn không dự án đang vượt ngân sách " + (VAC * (-1)).ToString();
                else if (VAC > 0)
                    vacConclusiontb.Text = "VAC bé hơn không dự án cần ít chi phí hơn ngân sách bân đầu để hoàn thành";
                else
                    vacConclusiontb.Text = "VAC bằng không dự án cần chi phí như kế hoạch để hoàn thành";
            }
            else
                MessageBox.Show("Bạn hãy nhập đầy đủ các giá trị!");


        }


        private void clearBtn_Click(object sender, EventArgs e)
        {
            tbcpi.Clear();
            tbcv.Clear();
            tbeac.Clear();
            tbetc.Clear();
            tbspi.Clear();
            tbsv.Clear();
            tbvac.Clear();
            textBoxPV.Clear();
            textBoxEV.Clear();
            textBoxBAC.Clear();
            textBoxAC.Clear();
            cpiConclusiontb.Clear();
            cvConclusiontb.Clear();
            eacConclusiontb.Clear();
            etcConclusiontb.Clear();
            spiConclusiontb.Clear();
            svConclusiontb.Clear();
            vacConclusiontb.Clear();
        }

        private void evmForm_Load(object sender, EventArgs e)
        {

        }
    }
}
