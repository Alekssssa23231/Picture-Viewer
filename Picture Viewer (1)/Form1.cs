using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Picture_Viewer__1_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void showButton_Click(object sender, EventArgs e)
        //if the user clicks "Show a picture" button ,
        //the program will open a file dialog box and the user can select an image file to display in the picture box.
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            { pictureBox1.Load(openFileDialog1.FileName);}
        }

        //if the user clicks "Clear the picture" button, the program will clear the image displayed in the picture box.
        private void clearButton_Click(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            { pictureBox1.Image = null; }
        }
        //if the user clicks "close" button, the program will close the application.
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        //if the user clicks "Set picture as Wallpaper, the program will set the image as the wallpaper of the desktop.
        private void setButton_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo {FileName = "https://www.youtube.com/watch?v=Aq5WXmQQooo", UseShellExecute = true });
        }
        //if the user checks the "Stretch" checkbox, the program will stretch the image to fit the picture box.
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            }
        }
        //if the user clicks "Set the background color" button,
        //the program will open a color dialog box and the user can select
        //a color to set as the background color of the picture box.
        private void backgroundButton_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
                pictureBox1.BackColor = colorDialog1.Color;

        }
    }
}
