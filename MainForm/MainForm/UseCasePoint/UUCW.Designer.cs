namespace UseCaseDemo1
{
    partial class UUCW
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            lbSuccess = new Label();
            button1 = new Button();
            button3 = new Button();
            button2 = new Button();
            btnCaculateUAW = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            lbTotal = new Label();
            label9 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            lbComplex = new Label();
            lbAverage = new Label();
            lbSimple = new Label();
            resultSimpleUUCW = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label11 = new Label();
            label10 = new Label();
            panel4 = new Panel();
            label8 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            panel3 = new Panel();
            panel6 = new Panel();
            label7 = new Label();
            panel5 = new Panel();
            label6 = new Label();
            label12 = new Label();
            resultAverageUUCW = new Label();
            resultComplexUUCW = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            textComplexUUCW = new TextBox();
            textAverageUUCW = new TextBox();
            textSimpleUUCW = new TextBox();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 34);
            label1.Name = "label1";
            label1.Size = new Size(202, 28);
            label1.TabIndex = 0;
            label1.Text = "Calculate the UUCW";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(lbSuccess);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(btnCaculateUAW);
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textComplexUUCW);
            panel1.Controls.Add(textAverageUUCW);
            panel1.Controls.Add(textSimpleUUCW);
            panel1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            panel1.Location = new Point(16, 71);
            panel1.Name = "panel1";
            panel1.Size = new Size(1277, 542);
            panel1.TabIndex = 2;
            // 
            // lbSuccess
            // 
            lbSuccess.AutoSize = true;
            lbSuccess.Font = new Font("Arial Rounded MT Bold", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lbSuccess.Location = new Point(172, 395);
            lbSuccess.Name = "lbSuccess";
            lbSuccess.Size = new Size(0, 20);
            lbSuccess.TabIndex = 12;
            // 
            // button1
            // 
            button1.Location = new Point(798, 419);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 11;
            button1.Text = "Clear";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1104, 419);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 10;
            button3.Text = "Next";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(487, 419);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 9;
            button2.Text = "Back";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnCaculateUAW
            // 
            btnCaculateUAW.Location = new Point(172, 358);
            btnCaculateUAW.Name = "btnCaculateUAW";
            btnCaculateUAW.Size = new Size(164, 29);
            btnCaculateUAW.TabIndex = 8;
            btnCaculateUAW.Text = "Caculate UUCW";
            btnCaculateUAW.UseVisualStyleBackColor = true;
            btnCaculateUAW.Click += btnCaculateUAW_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel2.BackColor = SystemColors.ControlLightLight;
            tableLayoutPanel2.CellBorderStyle = TableLayoutPanelCellBorderStyle.Outset;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.13037F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.8696251F));
            tableLayoutPanel2.Controls.Add(lbTotal, 1, 0);
            tableLayoutPanel2.Controls.Add(label9, 0, 0);
            tableLayoutPanel2.Location = new Point(482, 328);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(719, 71);
            tableLayoutPanel2.TabIndex = 7;
            // 
            // lbTotal
            // 
            lbTotal.Anchor = AnchorStyles.None;
            lbTotal.AutoSize = true;
            lbTotal.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lbTotal.Location = new Point(656, 23);
            lbTotal.Name = "lbTotal";
            lbTotal.Size = new Size(22, 25);
            lbTotal.TabIndex = 14;
            lbTotal.Text = "0";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label9.Location = new Point(557, 23);
            label9.Name = "label9";
            label9.Size = new Size(56, 25);
            label9.TabIndex = 8;
            label9.Text = "Total:";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ButtonHighlight;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 199F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 231F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.Controls.Add(lbComplex, 3, 3);
            tableLayoutPanel1.Controls.Add(lbAverage, 3, 2);
            tableLayoutPanel1.Controls.Add(lbSimple, 3, 1);
            tableLayoutPanel1.Controls.Add(resultSimpleUUCW, 4, 1);
            tableLayoutPanel1.Controls.Add(label18, 2, 3);
            tableLayoutPanel1.Controls.Add(label17, 2, 2);
            tableLayoutPanel1.Controls.Add(label16, 2, 1);
            tableLayoutPanel1.Controls.Add(label15, 1, 3);
            tableLayoutPanel1.Controls.Add(label14, 1, 2);
            tableLayoutPanel1.Controls.Add(label13, 1, 1);
            tableLayoutPanel1.Controls.Add(label11, 0, 2);
            tableLayoutPanel1.Controls.Add(label10, 0, 1);
            tableLayoutPanel1.Controls.Add(panel4, 4, 0);
            tableLayoutPanel1.Controls.Add(panel2, 0, 0);
            tableLayoutPanel1.Controls.Add(panel3, 2, 0);
            tableLayoutPanel1.Controls.Add(panel6, 3, 0);
            tableLayoutPanel1.Controls.Add(panel5, 1, 0);
            tableLayoutPanel1.Controls.Add(label12, 0, 3);
            tableLayoutPanel1.Controls.Add(resultAverageUUCW, 4, 2);
            tableLayoutPanel1.Controls.Add(resultComplexUUCW, 4, 3);
            tableLayoutPanel1.Location = new Point(482, 22);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 75F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(719, 311);
            tableLayoutPanel1.TabIndex = 6;
            // 
            // lbComplex
            // 
            lbComplex.Anchor = AnchorStyles.None;
            lbComplex.AutoSize = true;
            lbComplex.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lbComplex.Location = new Point(490, 274);
            lbComplex.Name = "lbComplex";
            lbComplex.Size = new Size(22, 25);
            lbComplex.TabIndex = 15;
            lbComplex.Text = "0";
            // 
            // lbAverage
            // 
            lbAverage.Anchor = AnchorStyles.None;
            lbAverage.AutoSize = true;
            lbAverage.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lbAverage.Location = new Point(490, 214);
            lbAverage.Name = "lbAverage";
            lbAverage.Size = new Size(22, 25);
            lbAverage.TabIndex = 14;
            lbAverage.Text = "0";
            // 
            // lbSimple
            // 
            lbSimple.Anchor = AnchorStyles.None;
            lbSimple.AutoSize = true;
            lbSimple.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lbSimple.Location = new Point(490, 145);
            lbSimple.Name = "lbSimple";
            lbSimple.Size = new Size(22, 25);
            lbSimple.TabIndex = 11;
            lbSimple.Text = "0";
            // 
            // resultSimpleUUCW
            // 
            resultSimpleUUCW.Anchor = AnchorStyles.None;
            resultSimpleUUCW.AutoSize = true;
            resultSimpleUUCW.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            resultSimpleUUCW.Location = new Point(657, 145);
            resultSimpleUUCW.Name = "resultSimpleUUCW";
            resultSimpleUUCW.Size = new Size(22, 25);
            resultSimpleUUCW.TabIndex = 11;
            resultSimpleUUCW.Text = "0";
            // 
            // label18
            // 
            label18.Anchor = AnchorStyles.None;
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label18.Location = new Point(348, 274);
            label18.Name = "label18";
            label18.Size = new Size(23, 25);
            label18.TabIndex = 9;
            label18.Text = "X";
            // 
            // label17
            // 
            label17.Anchor = AnchorStyles.None;
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label17.Location = new Point(348, 214);
            label17.Name = "label17";
            label17.Size = new Size(23, 25);
            label17.TabIndex = 9;
            label17.Text = "X";
            // 
            // label16
            // 
            label16.Anchor = AnchorStyles.None;
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label16.Location = new Point(348, 145);
            label16.Name = "label16";
            label16.Size = new Size(23, 25);
            label16.TabIndex = 9;
            label16.Text = "X";
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.None;
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label15.Location = new Point(253, 274);
            label15.Name = "label15";
            label15.Size = new Size(29, 25);
            label15.TabIndex = 9;
            label15.Text = "15";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.None;
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label14.Location = new Point(253, 214);
            label14.Name = "label14";
            label14.Size = new Size(29, 25);
            label14.TabIndex = 9;
            label14.Text = "10";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.None;
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label13.Location = new Point(257, 145);
            label13.Name = "label13";
            label13.Size = new Size(22, 25);
            label13.TabIndex = 9;
            label13.Text = "5";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.None;
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label11.Location = new Point(61, 214);
            label11.Name = "label11";
            label11.Size = new Size(80, 25);
            label11.TabIndex = 8;
            label11.Text = "Average";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.None;
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label10.Location = new Point(67, 145);
            label10.Name = "label10";
            label10.Size = new Size(69, 25);
            label10.TabIndex = 8;
            label10.Text = "Simple";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.GradientActiveCaption;
            panel4.Controls.Add(label8);
            panel4.Location = new Point(622, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(90, 110);
            panel4.TabIndex = 9;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label8.Location = new Point(19, 35);
            label8.Name = "label8";
            label8.Size = new Size(64, 25);
            label8.TabIndex = 10;
            label8.Text = "Result";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientActiveCaption;
            panel2.Controls.Add(label5);
            panel2.Location = new Point(5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(193, 110);
            panel2.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label5.Location = new Point(28, 54);
            label5.Name = "label5";
            label5.Size = new Size(170, 25);
            label5.TabIndex = 7;
            label5.Text = "Actor Classification";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.GradientActiveCaption;
            panel3.Location = new Point(338, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(43, 110);
            panel3.TabIndex = 8;
            // 
            // panel6
            // 
            panel6.BackColor = SystemColors.GradientActiveCaption;
            panel6.Controls.Add(label7);
            panel6.Location = new Point(389, 5);
            panel6.Name = "panel6";
            panel6.Size = new Size(224, 110);
            panel6.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label7.Location = new Point(1, 43);
            label7.Name = "label7";
            label7.Size = new Size(190, 25);
            label7.TabIndex = 9;
            label7.Text = "Number of Use Cases\t";
            // 
            // panel5
            // 
            panel5.BackColor = SystemColors.GradientActiveCaption;
            panel5.Controls.Add(label6);
            panel5.Location = new Point(206, 5);
            panel5.Name = "panel5";
            panel5.Size = new Size(124, 110);
            panel5.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label6.Location = new Point(33, 43);
            label6.Name = "label6";
            label6.Size = new Size(72, 25);
            label6.TabIndex = 8;
            label6.Text = "Weight";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.None;
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label12.Location = new Point(59, 274);
            label12.Name = "label12";
            label12.Size = new Size(85, 25);
            label12.TabIndex = 11;
            label12.Text = "Complex";
            // 
            // resultAverageUUCW
            // 
            resultAverageUUCW.Anchor = AnchorStyles.None;
            resultAverageUUCW.AutoSize = true;
            resultAverageUUCW.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            resultAverageUUCW.Location = new Point(657, 214);
            resultAverageUUCW.Name = "resultAverageUUCW";
            resultAverageUUCW.Size = new Size(22, 25);
            resultAverageUUCW.TabIndex = 12;
            resultAverageUUCW.Text = "0";
            // 
            // resultComplexUUCW
            // 
            resultComplexUUCW.Anchor = AnchorStyles.None;
            resultComplexUUCW.AutoSize = true;
            resultComplexUUCW.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            resultComplexUUCW.Location = new Point(657, 274);
            resultComplexUUCW.Name = "resultComplexUUCW";
            resultComplexUUCW.Size = new Size(22, 25);
            resultComplexUUCW.TabIndex = 13;
            resultComplexUUCW.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label4.Location = new Point(61, 279);
            label4.Name = "label4";
            label4.Size = new Size(143, 25);
            label4.TabIndex = 5;
            label4.Text = "Complex Actors";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label3.Location = new Point(61, 181);
            label3.Name = "label3";
            label3.Size = new Size(138, 25);
            label3.TabIndex = 4;
            label3.Text = "Average Actors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label2.Location = new Point(61, 81);
            label2.Name = "label2";
            label2.Size = new Size(127, 25);
            label2.TabIndex = 3;
            label2.Text = "Simple Actors";
            // 
            // textComplexUUCW
            // 
            textComplexUUCW.Location = new Point(209, 279);
            textComplexUUCW.Name = "textComplexUUCW";
            textComplexUUCW.Size = new Size(164, 31);
            textComplexUUCW.TabIndex = 2;
            textComplexUUCW.TextChanged += textComplexUAW_TextChanged;
            textComplexUUCW.KeyDown += keyDowntextComplexUAW;
            // 
            // textAverageUUCW
            // 
            textAverageUUCW.Location = new Point(209, 174);
            textAverageUUCW.Name = "textAverageUUCW";
            textAverageUUCW.Size = new Size(164, 31);
            textAverageUUCW.TabIndex = 1;
            textAverageUUCW.TextChanged += textAverageUAW_TextChanged;
            textAverageUUCW.KeyDown += keyDowntextAverageUAW;
            // 
            // textSimpleUUCW
            // 
            textSimpleUUCW.Location = new Point(209, 81);
            textSimpleUUCW.Name = "textSimpleUUCW";
            textSimpleUUCW.Size = new Size(164, 31);
            textSimpleUUCW.TabIndex = 0;
            textSimpleUUCW.TextChanged += textSimpleUAW_TextChanged;
            textSimpleUUCW.KeyDown += keyDownTextSimpleUAW;
            // 
            // UUCW
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 623);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "UUCW";
            Text = "UUCW";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TextBox textComplexUUCW;
        private TextBox textAverageUUCW;
        private TextBox textSimpleUUCW;
        private Label label3;
        private Label label2;
        private Label label4;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel5;
        private Panel panel4;
        private Panel panel3;
        private Panel panel2;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label label7;
        private Panel panel6;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label9;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label11;
        private Label label10;
        private Label label12;
        private Button button3;
        private Button button2;
        private Button btnCaculateUAW;
        private Label lbTotal;
        private Label lbComplex;
        private Label lbAverage;
        private Label lbSimple;
        private Label resultSimpleUUCW;
        private Label resultAverageUUCW;
        private Label resultComplexUUCW;
        private Button button1;
        private Label lbSuccess;
    }
}
