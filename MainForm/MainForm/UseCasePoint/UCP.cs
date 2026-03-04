using Functionpoint_demo1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UseCaseDemo1
{
    public partial class UCP : Form
    {
        public static UCP instance;
        public UCP()
        {

            InitializeComponent();
            instance = this;
        }
        private void UUCP_Load(object sender, EventArgs e)
        {
            lbUAW.Text = UAW.instance.lb.Text; //UAW
            lbUUCW.Text = UUCW.instance.value.Text; // UUCW

            int uucp = Convert.ToInt32(lbUAW.Text) + Convert.ToInt32(lbUUCW.Text);//UUCP
            lbUUCP.Text = uucp.ToString();
            lbUUCP2.Text = lbUUCP.Text;

            lbVAF.Text = VAF.instance.lb.Text;//VAF
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double uCP = (Convert.ToInt32(lbUAW.Text) + Convert.ToInt32(lbUUCW.Text)) * Convert.ToDouble(lbVAF.Text); // UCP = UUCP * VAF
            lbUCP.Text = uCP.ToString(); //Hien thi ket qua cuoi cung`
            if (uCP > 0)
            {
                label11.Text = "Successful Caculate";
                label11.ForeColor = Color.Green;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //trở về trang UAW
            VAF vaf = new VAF();
            vaf.Show();
            this.Close();
        }
    }
}
