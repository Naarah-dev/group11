
using DRE;
using evmForm;
using Functionpoint_demo1;
using loc_form;
using UseCaseDemo1;

namespace MainForm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        Form currentFormChild;

        void openChildForm(Form childForm)
        {
            if (currentFormChild != null) //đã được tạo
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelBody.Controls.Add(childForm);
            panelBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openChildForm(new Loc_Form());
            label2.Text = button1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            openChildForm(new Functionpoint());
            label2.Text = button2.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openChildForm(new UUCW());
            label2.Text = button3.Text;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            openChildForm(new EVM());
            label2.Text = button4.Text;
        }
        private void button5_Click(object sender, EventArgs e)
        {
            openChildForm(new DRE2());
            label2.Text = button5.Text;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (currentFormChild != null) //đã được tạo thì đóng
            {
                currentFormChild.Close();
            }
            label2.Text = "Home";
        }


    }
}
