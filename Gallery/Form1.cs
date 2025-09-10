using System;
using System.Windows.Forms;

namespace Gallery
{
    public partial class Form1 : Form
    {
        int currentIndex = 1;

        private readonly object[] images =
        {
            Properties.Resources.photo_1_2025_09_10_14_42_53,
            Properties.Resources.photo_2_2025_09_10_14_42_53,
            Properties.Resources.photo_3_2025_09_10_14_42_53,
            Properties.Resources.photo_4_2025_09_10_14_42_53,
        };

        private void ShowImage()
        {
            pictureBox1.Image = (System.Drawing.Image)images[currentIndex];
        }
        public Form1()
        {
            InitializeComponent();
            ShowImage();
        }

        private void backBTN_Click(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = images.Length - 1;
            ShowImage();
        }

        private void nextBTN_Click(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= images.Length) currentIndex = 0;
            ShowImage();
        }
    }
}
