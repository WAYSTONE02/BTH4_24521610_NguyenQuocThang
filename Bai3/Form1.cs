using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace Bai3
{
    public partial class Form1 : Form
    {
        private Timer timer = new Timer();
        public Form1()
        {
            InitializeComponent();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            statusLabel.Text =" Hôm nay là ngày " + DateTime.Now.ToString("dd/MM/yyyy") +" - Bây giờ là " + DateTime.Now.ToString("HH:mm:ss tt");
        }


        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter =
                "AVI file|*.avi|" +
                "MPEG file|*.mpeg|" +
                "MIDI file|*.mid|" +
                "MP4 file|*.mp4|" +
                "MP3 file|*.mp3|" +
                "WAV file|*.wav";

            if (dlg.ShowDialog() == DialogResult.OK)
                WMPlayer.URL = dlg.FileName;
        }


       
    }
}
