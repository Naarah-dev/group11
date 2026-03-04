namespace evmForm
{
    partial class EVM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EVM));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxPV = new TextBox();
            textBoxEV = new TextBox();
            textBoxAC = new TextBox();
            textBoxBAC = new TextBox();
            label6 = new Label();
            calculatebtn = new Button();
            pictureBox1 = new PictureBox();
            tbcv = new TextBox();
            tbcpi = new TextBox();
            tbspi = new TextBox();
            tbsv = new TextBox();
            tbvac = new TextBox();
            tbeac = new TextBox();
            tbetc = new TextBox();
            cvConclusiontb = new TextBox();
            svConclusiontb = new TextBox();
            cpiConclusiontb = new TextBox();
            spiConclusiontb = new TextBox();
            vacConclusiontb = new TextBox();
            etcConclusiontb = new TextBox();
            eacConclusiontb = new TextBox();
            clearBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(579, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(454, 39);
            label1.TabIndex = 0;
            label1.Text = "Earned Value Management";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(228, 120);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(275, 36);
            label2.TabIndex = 1;
            label2.Text = "Enter requires data:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F);
            label3.Location = new Point(327, 177);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(192, 25);
            label3.TabIndex = 2;
            label3.Text = "PV (Planned Value):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F);
            label4.Location = new Point(327, 310);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(183, 25);
            label4.TabIndex = 3;
            label4.Text = "EV (Earned Value):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F);
            label5.Location = new Point(860, 173);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(167, 25);
            label5.TabIndex = 4;
            label5.Text = "AC (Actual Cost):";
            // 
            // textBoxPV
            // 
            textBoxPV.Font = new Font("Microsoft Sans Serif", 12F);
            textBoxPV.Location = new Point(542, 174);
            textBoxPV.Margin = new Padding(4, 5, 4, 5);
            textBoxPV.Name = "textBoxPV";
            textBoxPV.Size = new Size(153, 30);
            textBoxPV.TabIndex = 5;
            textBoxPV.TextChanged += textBoxPV_TextChanged;
            this.textBoxPV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PV_KeyDown);
            // 
            // textBoxEV
            // 
            textBoxEV.Font = new Font("Microsoft Sans Serif", 12F);
            textBoxEV.Location = new Point(542, 307);
            textBoxEV.Margin = new Padding(4, 5, 4, 5);
            textBoxEV.Name = "textBoxEV";
            textBoxEV.Size = new Size(153, 30);
            textBoxEV.TabIndex = 6;
            textBoxEV.TextChanged += textBoxEV_TextChanged;
            this.textBoxEV.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EV_KeyDown);
            // 
            // textBoxAC
            // 
            textBoxAC.Font = new Font("Microsoft Sans Serif", 12F);
            textBoxAC.Location = new Point(1153, 170);
            textBoxAC.Margin = new Padding(4, 5, 4, 5);
            textBoxAC.Name = "textBoxAC";
            textBoxAC.Size = new Size(153, 30);
            textBoxAC.TabIndex = 7;
            textBoxAC.TextChanged += textBoxAC_TextChanged;
            this.textBoxAC.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AC_KeyDown);
            // 
            // textBoxBAC
            // 
            textBoxBAC.Font = new Font("Microsoft Sans Serif", 12F);
            textBoxBAC.Location = new Point(1153, 305);
            textBoxBAC.Margin = new Padding(4, 5, 4, 5);
            textBoxBAC.Name = "textBoxBAC";
            textBoxBAC.Size = new Size(153, 30);
            textBoxBAC.TabIndex = 8;
            textBoxBAC.TextChanged += textBoxBAC_TextChanged;
            this.textBoxBAC.KeyDown += new System.Windows.Forms.KeyEventHandler(this.BAC_KeyDown);
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F);
            label6.Location = new Point(860, 310);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(266, 25);
            label6.TabIndex = 9;
            label6.Text = "BAC (Budget at Completion):";
            // 
            // calculatebtn
            // 
            calculatebtn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebtn.Location = new Point(228, 389);
            calculatebtn.Margin = new Padding(4, 5, 4, 5);
            calculatebtn.Name = "calculatebtn";
            calculatebtn.Size = new Size(129, 43);
            calculatebtn.TabIndex = 11;
            calculatebtn.Text = "Calculate";
            calculatebtn.UseVisualStyleBackColor = true;
            calculatebtn.Click += calculatebtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(32, 492);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1725, 322);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // tbcv
            // 
            tbcv.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbcv.Location = new Point(738, 530);
            tbcv.Margin = new Padding(4, 5, 4, 5);
            tbcv.Name = "tbcv";
            tbcv.Size = new Size(81, 26);
            tbcv.TabIndex = 13;
            // 
            // tbcpi
            // 
            tbcpi.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbcpi.Location = new Point(738, 566);
            tbcpi.Margin = new Padding(4, 5, 4, 5);
            tbcpi.Name = "tbcpi";
            tbcpi.Size = new Size(81, 26);
            tbcpi.TabIndex = 14;
            // 
            // tbspi
            // 
            tbspi.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbspi.Location = new Point(738, 611);
            tbspi.Margin = new Padding(4, 5, 4, 5);
            tbspi.Name = "tbspi";
            tbspi.Size = new Size(81, 26);
            tbspi.TabIndex = 15;
            // 
            // tbsv
            // 
            tbsv.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbsv.Location = new Point(738, 647);
            tbsv.Margin = new Padding(4, 5, 4, 5);
            tbsv.Name = "tbsv";
            tbsv.Size = new Size(81, 26);
            tbsv.TabIndex = 16;
            // 
            // tbvac
            // 
            tbvac.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbvac.Location = new Point(738, 780);
            tbvac.Margin = new Padding(4, 5, 4, 5);
            tbvac.Name = "tbvac";
            tbvac.Size = new Size(81, 26);
            tbvac.TabIndex = 17;
            // 
            // tbeac
            // 
            tbeac.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbeac.Location = new Point(738, 697);
            tbeac.Margin = new Padding(4, 5, 4, 5);
            tbeac.Name = "tbeac";
            tbeac.Size = new Size(81, 26);
            tbeac.TabIndex = 17;
            // 
            // tbetc
            // 
            tbetc.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbetc.Location = new Point(738, 733);
            tbetc.Margin = new Padding(4, 5, 4, 5);
            tbetc.Name = "tbetc";
            tbetc.Size = new Size(81, 26);
            tbetc.TabIndex = 18;
            // 
            // cvConclusiontb
            // 
            cvConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cvConclusiontb.Location = new Point(837, 530);
            cvConclusiontb.Margin = new Padding(4, 5, 4, 5);
            cvConclusiontb.Name = "cvConclusiontb";
            cvConclusiontb.Size = new Size(630, 26);
            cvConclusiontb.TabIndex = 19;
            // 
            // svConclusiontb
            // 
            svConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            svConclusiontb.Location = new Point(837, 647);
            svConclusiontb.Margin = new Padding(4, 5, 4, 5);
            svConclusiontb.Name = "svConclusiontb";
            svConclusiontb.Size = new Size(630, 26);
            svConclusiontb.TabIndex = 20;
            // 
            // cpiConclusiontb
            // 
            cpiConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cpiConclusiontb.Location = new Point(837, 566);
            cpiConclusiontb.Margin = new Padding(4, 5, 4, 5);
            cpiConclusiontb.Name = "cpiConclusiontb";
            cpiConclusiontb.Size = new Size(630, 26);
            cpiConclusiontb.TabIndex = 20;
            // 
            // spiConclusiontb
            // 
            spiConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            spiConclusiontb.Location = new Point(837, 611);
            spiConclusiontb.Margin = new Padding(4, 5, 4, 5);
            spiConclusiontb.Name = "spiConclusiontb";
            spiConclusiontb.Size = new Size(630, 26);
            spiConclusiontb.TabIndex = 21;
            // 
            // vacConclusiontb
            // 
            vacConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            vacConclusiontb.Location = new Point(837, 780);
            vacConclusiontb.Margin = new Padding(4, 5, 4, 5);
            vacConclusiontb.Name = "vacConclusiontb";
            vacConclusiontb.Size = new Size(630, 26);
            vacConclusiontb.TabIndex = 22;
            // 
            // etcConclusiontb
            // 
            etcConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            etcConclusiontb.Location = new Point(837, 733);
            etcConclusiontb.Margin = new Padding(4, 5, 4, 5);
            etcConclusiontb.Name = "etcConclusiontb";
            etcConclusiontb.Size = new Size(630, 26);
            etcConclusiontb.TabIndex = 23;
            // 
            // eacConclusiontb
            // 
            eacConclusiontb.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            eacConclusiontb.Location = new Point(837, 697);
            eacConclusiontb.Margin = new Padding(4, 5, 4, 5);
            eacConclusiontb.Name = "eacConclusiontb";
            eacConclusiontb.Size = new Size(630, 26);
            eacConclusiontb.TabIndex = 24;
            // 
            // clearBtn
            // 
            clearBtn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearBtn.Location = new Point(427, 389);
            clearBtn.Margin = new Padding(4, 5, 4, 5);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(129, 43);
            clearBtn.TabIndex = 25;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // EVM
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1786, 1002);
            Controls.Add(clearBtn);
            Controls.Add(eacConclusiontb);
            Controls.Add(etcConclusiontb);
            Controls.Add(vacConclusiontb);
            Controls.Add(spiConclusiontb);
            Controls.Add(cpiConclusiontb);
            Controls.Add(svConclusiontb);
            Controls.Add(cvConclusiontb);
            Controls.Add(tbetc);
            Controls.Add(tbeac);
            Controls.Add(tbvac);
            Controls.Add(tbsv);
            Controls.Add(tbspi);
            Controls.Add(tbcpi);
            Controls.Add(tbcv);
            Controls.Add(pictureBox1);
            Controls.Add(calculatebtn);
            Controls.Add(label6);
            Controls.Add(textBoxBAC);
            Controls.Add(textBoxAC);
            Controls.Add(textBoxEV);
            Controls.Add(textBoxPV);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "EVM";
            Text = "Earned Value Management";
            Load += evmForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBoxPV;
        private System.Windows.Forms.TextBox textBoxEV;
        private System.Windows.Forms.TextBox textBoxAC;
        private System.Windows.Forms.TextBox textBoxBAC;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button calculatebtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox tbcv;
        private System.Windows.Forms.TextBox tbcpi;
        private System.Windows.Forms.TextBox tbspi;
        private System.Windows.Forms.TextBox tbsv;
        private System.Windows.Forms.TextBox tbvac;
        private System.Windows.Forms.TextBox tbeac;
        private System.Windows.Forms.TextBox tbetc;
        private System.Windows.Forms.TextBox cvConclusiontb;
        private System.Windows.Forms.TextBox svConclusiontb;
        private System.Windows.Forms.TextBox cpiConclusiontb;
        private System.Windows.Forms.TextBox spiConclusiontb;
        private System.Windows.Forms.TextBox vacConclusiontb;
        private System.Windows.Forms.TextBox etcConclusiontb;
        private System.Windows.Forms.TextBox eacConclusiontb;
        private System.Windows.Forms.Button clearBtn;
    }
}

