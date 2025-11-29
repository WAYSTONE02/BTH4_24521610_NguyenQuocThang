using System;
using System.IO;
using System.Windows.Forms;

namespace CopyFileDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            progressBar1.Minimum = 0;
            progressBar1.Value = 0;
        }


        private void btnSrc_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog f = new FolderBrowserDialog())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    txtSrc.Text = f.SelectedPath;
            }
        }

        private void btnDest_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog f = new FolderBrowserDialog())
            {
                if (f.ShowDialog() == DialogResult.OK)
                    txtDest.Text = f.SelectedPath;
            }
        }


        private void btnCopy_Click(object sender, EventArgs e)
        {
            string src = txtSrc.Text.Trim();
            string dest = txtDest.Text.Trim();

            if (!Directory.Exists(src))
            {
                MessageBox.Show("Thư mục nguồn không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Directory.Exists(dest))
            {
                MessageBox.Show("Thư mục đích không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] files = Directory.GetFiles(src);
            if (files.Length == 0)
            {
                MessageBox.Show("Thư mục nguồn không có file nào để copy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            progressBar1.Maximum = files.Length;
            progressBar1.Value = 0;

            foreach (string f in files)
            {
                string fileName = Path.GetFileName(f);
                string destFile = Path.Combine(dest, fileName);

                toolStripStatusLabel1.Text = "Đang sao chép: " + fileName;

            
                toolTip1.SetToolTip(progressBar1, "Đang sao chép: " + fileName);

                
                File.Copy(f, destFile, true);

                progressBar1.Value++;
                Application.DoEvents();
                System.Threading.Thread.Sleep(500);
            }

            toolStripStatusLabel1.Text = "Hoàn thành!";
            MessageBox.Show("Sao chép xong!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

     
    }
}
