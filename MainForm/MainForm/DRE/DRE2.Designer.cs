namespace DRE
{
    partial class DRE2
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
            components = new System.ComponentModel.Container();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            contextMenuStrip1 = new ContextMenuStrip(components);
            label2 = new Label();
            label1 = new Label();
            button3 = new Button();
            btn_clear = new Button();
            btn_Final = new Button();
            button1 = new Button();
            txt_SoA = new TextBox();
            txt_SoB = new TextBox();
            txt_KetQua = new TextBox();
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            label3 = new Label();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(43, 318);
            label2.Name = "label2";
            label2.Size = new Size(114, 25);
            label2.TabIndex = 2;
            label2.Text = "Total defect";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 164);
            label1.Name = "label1";
            label1.Size = new Size(243, 25);
            label1.TabIndex = 0;
            label1.Text = "Total defect before release";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Window;
            button3.Font = new Font("Microsoft Sans Serif", 19.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.Location = new Point(15, 36);
            button3.Margin = new Padding(3, 4, 3, 4);
            button3.Name = "button3";
            button3.Size = new Size(743, 79);
            button3.TabIndex = 10;
            button3.Text = "Defect Removal Efficiency Calculator";
            button3.UseVisualStyleBackColor = false;
            // 
            // btn_clear
            // 
            btn_clear.BackColor = SystemColors.ScrollBar;
            btn_clear.Location = new Point(48, 638);
            btn_clear.Margin = new Padding(3, 4, 3, 4);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(146, 54);
            btn_clear.TabIndex = 15;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = false;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_Final
            // 
            btn_Final.BackColor = SystemColors.ScrollBar;
            btn_Final.Location = new Point(521, 639);
            btn_Final.Margin = new Padding(3, 4, 3, 4);
            btn_Final.Name = "btn_Final";
            btn_Final.Size = new Size(146, 54);
            btn_Final.TabIndex = 16;
            btn_Final.Text = "Close";
            btn_Final.UseVisualStyleBackColor = false;
            btn_Final.Click += btn_Final_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ScrollBar;
            button1.Location = new Point(285, 639);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(145, 52);
            button1.TabIndex = 20;
            button1.Text = "Caculate";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // txt_SoA
            // 
            txt_SoA.Location = new Point(48, 239);
            txt_SoA.Margin = new Padding(3, 4, 3, 4);
            txt_SoA.Name = "txt_SoA";
            txt_SoA.Size = new Size(594, 30);
            txt_SoA.TabIndex = 21;
            // 
            // txt_SoB
            // 
            txt_SoB.Location = new Point(48, 389);
            txt_SoB.Margin = new Padding(3, 4, 3, 4);
            txt_SoB.Name = "txt_SoB";
            txt_SoB.Size = new Size(594, 30);
            txt_SoB.TabIndex = 22;
            // 
            // txt_KetQua
            // 
            txt_KetQua.Location = new Point(48, 531);
            txt_KetQua.Margin = new Padding(3, 4, 3, 4);
            txt_KetQua.Name = "txt_KetQua";
            txt_KetQua.Size = new Size(594, 30);
            txt_KetQua.TabIndex = 23;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonHighlight;
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_KetQua);
            groupBox1.Controls.Add(txt_SoB);
            groupBox1.Controls.Add(txt_SoA);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(btn_Final);
            groupBox1.Controls.Add(btn_clear);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(45, 42);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(769, 712);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Defect Removal Efficiency ";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(360, 26);
            panel1.Name = "panel1";
            panel1.Size = new Size(848, 783);
            panel1.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(48, 482);
            label3.Name = "label3";
            label3.Size = new Size(237, 25);
            label3.TabIndex = 24;
            label3.Text = "Defect Removal Efficiency";
            // 
            // DRE2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1166, 821);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "DRE2";
            Text = "DRE";
            Load += DRE_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn_clear;
        private System.Windows.Forms.Button btn_Final;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txt_SoA;
        private System.Windows.Forms.TextBox txt_SoB;
        private System.Windows.Forms.TextBox txt_KetQua;
        private System.Windows.Forms.GroupBox groupBox1;
        private Panel panel1;
        private Label label3;
    }
}