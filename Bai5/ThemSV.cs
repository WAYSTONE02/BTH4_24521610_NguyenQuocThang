using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ThemSV : Form
    {
        public ThemSV()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += (s, e) => this.Close();
        }

        private void ThemSV_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Công nghệ thông tin");
            comboBox1.Items.Add("Kỹ thuật phần mềm");
            comboBox1.Items.Add("Hệ thống thông tin");
            comboBox1.Items.Add("An toàn thông tin");
        
            comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                comboBox1.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Vui long nhap day du thong tin!");
                return;
            }

            float diemTB;
            if (!float.TryParse(textBox4.Text, out diemTB))
            {
                MessageBox.Show("Diem TB phai la so!");
                return;
            }

            this.Tag = new string[]
            {
                textBox1.Text,
                textBox2.Text,
                comboBox1.SelectedItem.ToString(),
                diemTB.ToString()
            };

            this.DialogResult = DialogResult.OK;
        }
    }
}
