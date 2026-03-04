using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LineCounter;

namespace loc_form
{
    public partial class Loc_Form : Form
    {
        string filePath;
        private static string[] codeFileExtensions = { ".cs", ".java", ".cpp", ".c", ".py", ".rb", ".js", ".php", ".html", ".css" };
        public Loc_Form()
        {
            InitializeComponent();
        }
        public bool IsCodeFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return codeFileExtensions.Contains(extension);
        }
        private void SelectCodeFile()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Select a code file";
            openFileDialog.Filter = "Code files (*.cs, *.java, *.cpp, *.c, *.py, *.rb, *.js, *.php, *.html, *.css)|*.cs;*.java;*.cpp;*.c;*.py;*.rb;*.js;*.php;*.html;*.css";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (IsCodeFile(openFileDialog.FileName))
                {
                    filePath = openFileDialog.FileName;
                }
                else 
                {
                    MessageBox.Show("You have selected the wrong code file format. Please choose another file with tail (*.cs, *.java, *.cpp, *.c, *.py, *.rb, *.js, *.php, *.html, *.css)");
                    filePath = "";
                }
            }
        }

        private void exit_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clear_btn_Click(object sender, EventArgs e)
        {
            Sumlinestbox.Clear();
            CodeLinestbox.Clear();
            CommentLinestbox.Clear();
            BlankLinestbox.Clear();
        }

        private void importF_btn_Click(object sender, EventArgs e)
        {
            
            SelectCodeFile();
            int[] Linestats = new int[4];
            LineCounter lineCounter = new LineCounter();
            Linestats = lineCounter.CountLines(filePath);
            Sumlinestbox.Text = Linestats[0].ToString();
            CodeLinestbox.Text = Linestats[1].ToString();
            BlankLinestbox.Text = Linestats[2].ToString();
            CommentLinestbox.Text = Linestats[3].ToString();
        }

        private void refresh_btn_Click(object sender, EventArgs e)
        {
            int[] Linestats = new int[4];
            LineCounter lineCounter = new LineCounter();
            Linestats = lineCounter.CountLines(filePath);
            Sumlinestbox.Text = Linestats[0].ToString();
            CodeLinestbox.Text = Linestats[1].ToString();
            BlankLinestbox.Text = Linestats[2].ToString();
            CommentLinestbox.Text = Linestats[3].ToString();
        }
    }
}
