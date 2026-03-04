namespace loc_form
{
    partial class Loc_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loc_Form));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            Sumlinestbox = new TextBox();
            CodeLinestbox = new TextBox();
            BlankLinestbox = new TextBox();
            CommentLinestbox = new TextBox();
            importF_btn = new Button();
            refresh_btn = new Button();
            clear_btn = new Button();
            exit_btn = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(586, 26);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(329, 42);
            label1.TabIndex = 0;
            label1.Text = "Lines of code tool";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(313, 102);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(936, 25);
            label2.TabIndex = 1;
            label2.Text = "Lines of Code (LOC):As the name suggest, LOC count the total number of lines of source code in a project.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(313, 162);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(481, 25);
            label3.TabIndex = 2;
            label3.Text = "Sum lines = Code lines + Blank lines + Comment lines";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(313, 240);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(841, 25);
            label4.TabIndex = 3;
            label4.Text = "Only choose code file format (*.cs, *.java, *.cpp, *.c, *.py, *.rb, *.js, *.php, *.html, *.css)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(36, 237);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(161, 36);
            label5.TabIndex = 4;
            label5.Text = "Sum lines :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(36, 60);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(209, 36);
            label6.TabIndex = 5;
            label6.Text = "Lines of code :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(36, 123);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(176, 36);
            label7.TabIndex = 6;
            label7.Text = "Blank lines :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(36, 180);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(226, 36);
            label8.TabIndex = 7;
            label8.Text = "Comment lines :";
            // 
            // Sumlinestbox
            // 
            Sumlinestbox.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Sumlinestbox.Location = new Point(321, 232);
            Sumlinestbox.Margin = new Padding(4, 5, 4, 5);
            Sumlinestbox.Name = "Sumlinestbox";
            Sumlinestbox.Size = new Size(391, 37);
            Sumlinestbox.TabIndex = 8;
            // 
            // CodeLinestbox
            // 
            CodeLinestbox.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CodeLinestbox.Location = new Point(321, 61);
            CodeLinestbox.Margin = new Padding(4, 5, 4, 5);
            CodeLinestbox.Name = "CodeLinestbox";
            CodeLinestbox.Size = new Size(391, 37);
            CodeLinestbox.TabIndex = 9;
            // 
            // BlankLinestbox
            // 
            BlankLinestbox.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            BlankLinestbox.Location = new Point(321, 118);
            BlankLinestbox.Margin = new Padding(4, 5, 4, 5);
            BlankLinestbox.Name = "BlankLinestbox";
            BlankLinestbox.Size = new Size(391, 37);
            BlankLinestbox.TabIndex = 10;
            // 
            // CommentLinestbox
            // 
            CommentLinestbox.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CommentLinestbox.Location = new Point(321, 175);
            CommentLinestbox.Margin = new Padding(4, 5, 4, 5);
            CommentLinestbox.Name = "CommentLinestbox";
            CommentLinestbox.Size = new Size(391, 37);
            CommentLinestbox.TabIndex = 11;
            // 
            // importF_btn
            // 
            importF_btn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            importF_btn.Location = new Point(37, 341);
            importF_btn.Margin = new Padding(4, 5, 4, 5);
            importF_btn.Name = "importF_btn";
            importF_btn.Size = new Size(157, 60);
            importF_btn.TabIndex = 12;
            importF_btn.Text = "Import File";
            importF_btn.UseVisualStyleBackColor = true;
            importF_btn.Click += importF_btn_Click;
            // 
            // refresh_btn
            // 
            refresh_btn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            refresh_btn.Location = new Point(273, 341);
            refresh_btn.Margin = new Padding(4, 5, 4, 5);
            refresh_btn.Name = "refresh_btn";
            refresh_btn.Size = new Size(157, 60);
            refresh_btn.TabIndex = 13;
            refresh_btn.Text = "Refresh";
            refresh_btn.UseVisualStyleBackColor = true;
            refresh_btn.Click += refresh_btn_Click;
            // 
            // clear_btn
            // 
            clear_btn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clear_btn.Location = new Point(515, 341);
            clear_btn.Margin = new Padding(4, 5, 4, 5);
            clear_btn.Name = "clear_btn";
            clear_btn.Size = new Size(157, 60);
            clear_btn.TabIndex = 14;
            clear_btn.Text = "Clear";
            clear_btn.UseVisualStyleBackColor = true;
            clear_btn.Click += clear_btn_Click;
            // 
            // exit_btn
            // 
            exit_btn.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit_btn.Location = new Point(755, 341);
            exit_btn.Margin = new Padding(4, 5, 4, 5);
            exit_btn.Name = "exit_btn";
            exit_btn.Size = new Size(157, 60);
            exit_btn.TabIndex = 15;
            exit_btn.Text = "Back";
            exit_btn.UseVisualStyleBackColor = true;
            exit_btn.Click += exit_btn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(exit_btn);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(refresh_btn);
            panel1.Controls.Add(clear_btn);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(importF_btn);
            panel1.Controls.Add(Sumlinestbox);
            panel1.Controls.Add(CommentLinestbox);
            panel1.Controls.Add(CodeLinestbox);
            panel1.Controls.Add(BlankLinestbox);
            panel1.Location = new Point(313, 278);
            panel1.Name = "panel1";
            panel1.Size = new Size(1083, 476);
            panel1.TabIndex = 16;
            // 
            // Loc_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1205, 707);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "Loc_Form";
            Text = "Lines of code";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox Sumlinestbox;
        private System.Windows.Forms.TextBox CodeLinestbox;
        private System.Windows.Forms.TextBox BlankLinestbox;
        private System.Windows.Forms.TextBox CommentLinestbox;
        private System.Windows.Forms.Button importF_btn;
        private System.Windows.Forms.Button refresh_btn;
        private System.Windows.Forms.Button clear_btn;
        private System.Windows.Forms.Button exit_btn;
        private Panel panel1;
    }
}

