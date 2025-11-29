using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            thêmMớiToolStripMenuItem.Click += (s, e) => OpenThemSV();
            ThemMoiBtn.Click += (s, e) => OpenThemSV();
            TimKiemTxtBox.TextChanged += TimKiemTxtBox_TextChanged;
            thoátToolStripMenuItem.Click += (s, e) => this.Close();
        }

        private void OpenThemSV()
        {
            ThemSV f = new ThemSV();
            if (f.ShowDialog() == DialogResult.OK)
            {
                var sv = (string[])f.Tag;

                int stt = dataGridView1.Rows.Count;

                dataGridView1.Rows.Add(
                    stt,
                    sv[0], 
                    sv[1], 
                    sv[2], 
                    sv[3]  
                );
            }
        }


        private void TimKiemTxtBox_TextChanged(object sender, EventArgs e)
        {
            string keyword = TimKiemTxtBox.Text.ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                string tenSV = row.Cells[2].Value?.ToString().ToLower() ?? "";

                row.Visible = tenSV.Contains(keyword);
            }
        }
    }
}
