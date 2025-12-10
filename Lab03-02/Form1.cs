using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab03_02
{
    public partial class Form1 : Form
    {
        private string currentFile;
        private bool isSaved;
        

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // load font
            foreach (FontFamily font in new InstalledFontCollection().Families)
                cmbFonts.Items.Add(font.Name);

            // load size
            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
                cmbSizes.Items.Add(s);

            // mặc định
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            // đặt lại font mặc định
            richTextBox1.Font = new Font("Tahoma", 14);
            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";

            currentFile = "";
            isSaved = false;
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (currentFile == "")
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text File (*.rtf)|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(sfd.FileName);
                    currentFile = sfd.FileName;
                    isSaved = true;

                    MessageBox.Show("Đã lưu tập tin!", "Thông báo");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFile);
                MessageBox.Show("Lưu thành công!", "Thông báo");
            }
        }

        private void btnBold_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;
            if (currentFont == null) return;

            FontStyle newStyle = currentFont.Style;

            
            if (currentFont.Bold)
                newStyle &= ~FontStyle.Bold;
            else
                newStyle |= FontStyle.Bold;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void btnItalic_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;
            if (currentFont == null) return;

            FontStyle newStyle = currentFont.Style;

            
            if (currentFont.Italic)
                newStyle &= ~FontStyle.Italic;
            else
                newStyle |= FontStyle.Italic;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);

        }

        private void btnUnderline_Click(object sender, EventArgs e)
        {
            Font currentFont = richTextBox1.SelectionFont;
            if (currentFont == null) return;

            FontStyle newStyle = currentFont.Style;

            
            if (currentFont.Underline)
                newStyle &= ~FontStyle.Underline;
            else
                newStyle |= FontStyle.Underline;

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text File (*.rtf)|*.rtf|Text File (*.txt)|*.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string ext = System.IO.Path.GetExtension(ofd.FileName);

                if (ext == ".rtf")
                    richTextBox1.LoadFile(ofd.FileName);
                else
                    richTextBox1.Text = File.ReadAllText(ofd.FileName);

                currentFile = ofd.FileName;
                isSaved = true;

            }
        }

        private void cmbFonts_Click(object sender, EventArgs e)
        {

        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.ForeColor = fontDlg.Color;
                richTextBox1.Font = fontDlg.Font;
            }
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox1.Font = new Font("Tahoma", 14);

            cmbFonts.Text = "Tahoma";
            cmbSizes.Text = "14";

            currentFile = "";
            isSaved = false;

            MessageBox.Show("Đã tạo văn bản mới!", "Thông báo");

        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text File (*.rtf)|*.rtf|Text File (*.txt)|*.txt";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string ext = Path.GetExtension(ofd.FileName);

                if (ext.ToLower() == ".rtf")
                    richTextBox1.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.Text = File.ReadAllText(ofd.FileName);

                currentFile = ofd.FileName;
                isSaved = true;

                MessageBox.Show("Đã mở tập tin thành công!", "Thông báo");
            }

        }

        private void lưuNộiDungToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text File (*.rtf)|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFile = sfd.FileName;
                    richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.RichText);
                    isSaved = true;

                    MessageBox.Show("Đã lưu văn bản!", "Thông báo");
                }
            }
            else
            {
                
                richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.RichText);
                MessageBox.Show("Đã lưu thay đổi!", "Thông báo");
            }


        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
