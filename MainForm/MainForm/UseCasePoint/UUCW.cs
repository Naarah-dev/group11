namespace UseCaseDemo1
{
    public partial class UUCW : Form
    {
        public static UUCW instance;
        public Label value;
        public UUCW()
        {
            InitializeComponent();
            instance = this;
            value = lbTotal;
        }

        //trả về dữ liệu của UUCW

        private void button3_Click(object sender, EventArgs e)
        {
            int temp = Convert.ToInt32(lbTotal.Text);
            // Nếu kết quả total UUCW > 0 thì hiển thị nút next
            if (temp>0)
            {
                lbTotal.Visible = true;
                UAW uaw = new UAW();
                uaw.Show(); // hiển thị Form UAW
                this.Hide();// Ẩn form của UUCW
            }
            else
            {
                MessageBox.Show("UUCW không thể rỗng! Vui lòng nhập đầy đủ");
                lbAverage.Text = "0";
            }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        Boolean check(String temp)
        {
            if (temp != null)
            {
                return int.TryParse(temp, out _); // trả về số
            }
            return false;
        }

        private void textSimpleUAW_TextChanged(object sender, EventArgs e) // Form UUCW k phai UAW, Tai dat nham` ten~~
        {
            if (check(textSimpleUUCW.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textSimpleUUCW.Text = "Incorrect value!";
                textSimpleUUCW.ForeColor = Color.Red;
            }
            else
            {
                textSimpleUUCW.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }
        private void keyDownTextSimpleUAW(object sender, KeyEventArgs e)
        {
            if (textSimpleUUCW.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textSimpleUUCW.Text = "0";
                }
            }
        }

        private void textAverageUAW_TextChanged(object sender, EventArgs e)
        {
            if (check(textAverageUUCW.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textAverageUUCW.Text = "Incorrect value!";
                textAverageUUCW.ForeColor = Color.Red;
            }
            else
            {
                textAverageUUCW.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }

        private void keyDowntextAverageUAW(object sender, KeyEventArgs e)
        {
            if (textAverageUUCW.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textAverageUUCW.Text = "0";
                }
            }
        }

        private void textComplexUAW_TextChanged(object sender, EventArgs e)
        {
            if (check(textComplexUUCW.Text) == false) // nếu nhập sai kiểu dữ liệu 
            {
                textComplexUUCW.Text = "Incorrect value!";
                textComplexUUCW.ForeColor = Color.Red;
            }
            else
            {
                textComplexUUCW.ForeColor = SystemColors.ControlText; // Trả về màu bình thường
            }
        }

        private void keyDowntextComplexUAW(object sender, KeyEventArgs e)
        {
            if (textComplexUUCW.Text.Equals("Incorrect value!"))
            {
                if (e.KeyCode == Keys.Delete || e.KeyCode == Keys.Back || e.KeyCode == Keys.Select) // nếu nhấn vào 3 nút này thì xóa error
                {
                    textComplexUUCW.Text = "0";
                }
            }
        }

        private void btnCaculateUAW_Click(object sender, EventArgs e)
        {
            lbSimple.Text = textSimpleUUCW.Text;
            lbAverage.Text = textAverageUUCW.Text;
            lbComplex.Text = textComplexUUCW.Text;

            //Kết quả của Simple , Average , Complex
            //Check xem nó đúng kiểu dữ liệu là số chưa đã
            if (check(textSimpleUUCW.Text) == false || check(textAverageUUCW.Text) == false || check(textComplexUUCW.Text) == false)
            {
                MessageBox.Show("Lỗi kiểu dữ liệu");
            }
            int resultSimple = Convert.ToInt32(textSimpleUUCW.Text) * 5;
            int resultAverage = Convert.ToInt32(textAverageUUCW.Text) * 10;
            int resultComplex = Convert.ToInt32(textComplexUUCW.Text) * 15;


            resultSimpleUUCW.Text = resultSimple.ToString();
            resultAverageUUCW.Text = resultAverage.ToString();
            resultComplexUUCW.Text = resultComplex.ToString();

            //Kết quả của UAW
            int total = resultSimple + resultAverage + resultComplex;
            lbTotal.Text = total.ToString();

            if (total > 0)
            {
                lbSuccess.Text = "Successful Calculation!";
                lbSuccess.ForeColor = Color.Green;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();
            this.InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
