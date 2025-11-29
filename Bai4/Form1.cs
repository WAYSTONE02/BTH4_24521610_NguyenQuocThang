using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;


namespace Bai42
{
    public partial class Form1 : Form
    {
        string currentFile = "";

        public Form1()
        {
            InitializeComponent();
            LoadFontList();
            LoadSizeList();
            SetDefault();
        }

        void LoadFontList()
        {
            foreach (FontFamily f in FontFamily.Families)
                toolStripComboBox1.Items.Add(f.Name);

            toolStripComboBox1.Text = "Times New Roman";
        }

        void LoadSizeList()
        {
            int[] sizes =
            {
                8, 9, 10, 11, 12,
                14, 16, 18, 20,
                22, 24, 26, 28, 36, 48, 72
            };

            foreach (int s in sizes)
                toolStripComboBox2.Items.Add(s.ToString());

            toolStripComboBox2.Text = "14";
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFont();
        }

        private void toolStripComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFont();
        }

        void ApplyFont()
        {
            if (toolStripComboBox1.Text == "" || toolStripComboBox2.Text == "") return;

            try
            {
                float size = float.Parse(toolStripComboBox2.Text);

                if (richTextBox1.SelectionFont != null)
                {
                    richTextBox1.SelectionFont =
                        new Font(toolStripComboBox1.Text, size, richTextBox1.SelectionFont.Style);
                }
                else
                {
                    
                    richTextBox1.Font = new Font(toolStripComboBox1.Text, size);
                }
            }
            catch { }
        }

        void SetDefault()
        {
            richTextBox1.Text = "";
            richTextBox1.Font = new Font("Times New Roman", 14);
            richTextBox1.Modified = false;
        }

        private bool AskSaveIfNeeded()
        {
            if (!richTextBox1.Modified) return true;

            var ask = MessageBox.Show(
                "Bạn có muốn lưu thay đổi?",
                "Thông báo",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning
            );

            if (ask == DialogResult.Yes)
            {
                lưuVănBảnToolStripMenuItem_Click(null, null);
                return true;
            }

            if (ask == DialogResult.No)
                return true;

            return false;
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!AskSaveIfNeeded()) return;

            richTextBox1.Clear();
            currentFile = "";
            SetDefault();
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!AskSaveIfNeeded()) return;

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Text (*.txt)|*.txt|Rich Text (*.rtf)|*.rtf|All files (*.*)|*.*";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                currentFile = dlg.FileName;

                string first5 = File.ReadAllText(currentFile).TrimStart().Substring(0, 5);

                if (first5.StartsWith(@"{\rtf"))
                    richTextBox1.LoadFile(currentFile, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(currentFile, RichTextBoxStreamType.PlainText);

                toolStripComboBox1.Text = richTextBox1.Font.Name;
                toolStripComboBox2.Text = ((int)richTextBox1.Font.Size).ToString();
                richTextBox1.Modified = false;
            }
        }


        private void lưuVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (currentFile == "")
            {
                SaveFileDialog dlg = new SaveFileDialog();
                dlg.Filter = "Rich Text (*.rtf)|*.rtf|Text (*.txt)|*.txt";
                dlg.DefaultExt = "rtf"; 

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    currentFile = dlg.FileName;

              
                    string selectedExtension = "";
                    if (dlg.FilterIndex == 1) selectedExtension = ".rtf";
                    if (dlg.FilterIndex == 2) selectedExtension = ".txt";

                    if (Path.GetExtension(currentFile).Length == 0)
                    {
                        currentFile += selectedExtension;
                    }

                    currentFile = dlg.FileName;
                }
                else return;
            }

            string ext = Path.GetExtension(currentFile).ToLower();

            if (ext == ".rtf")
            {
               
                richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.RichText);
            }
            else
            {
                
                richTextBox1.SaveFile(currentFile, RichTextBoxStreamType.PlainText);
            }

            richTextBox1.Modified = false;
            MessageBox.Show("Lưu thành công");
        }




        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }

        void ToggleStyle(FontStyle style)
        {

            Font baseFont = richTextBox1.SelectionFont ?? richTextBox1.Font;

            FontStyle newStyle;

            if (baseFont.Style.HasFlag(style))
                newStyle = baseFont.Style & ~style;
            else
                newStyle = baseFont.Style | style;

            richTextBox1.SelectionFont =
                new Font(baseFont.FontFamily, baseFont.Size, newStyle);
        }


        private void Font_Click(object sender, EventArgs e)
        {
            using (FontDialog fd = new FontDialog())
            {
                fd.ShowColor = true;
                fd.Font = richTextBox1.SelectionFont ?? richTextBox1.Font;
                fd.Color = richTextBox1.ForeColor;

                if (fd.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SelectionFont = fd.Font;
                    richTextBox1.SelectionColor = fd.Color;

                    toolStripComboBox1.Text = fd.Font.Name;
                    toolStripComboBox2.Text = ((int)fd.Font.Size).ToString();
                }
            }
        }

        private void mởTậpTin_Click(object sender, EventArgs e)
        {
            tạoVănBảnMớiToolStripMenuItem_Click(sender, e);
        }

        private void lưuTậpTin_Click(object sender, EventArgs e)
        {
            lưuVănBảnToolStripMenuItem_Click(sender, e);
        }

    }
}
