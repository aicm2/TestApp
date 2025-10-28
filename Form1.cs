using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TaskBarClone;

namespace TestApp
{
    public partial class Form1 : Form
    {
        // ロガーのインスタンスを作成
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         Pic2TextBox.Text   =  Properties.Settings.Default.Pic2Path;
         Pic1TextBox.Text   =  Properties.Settings.Default.Pic1Path;

        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Properties.Settings.Default.Save();
        }

        private void Pic1TextBox_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Pic1Path = Pic1TextBox.Text;
        }

        private void Pic2TextBox_TextChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Pic2Path = Pic2TextBox.Text;
        }

        private void GetDiffButton_Click(object sender, EventArgs e)
        {
            var bmp1 = new Bitmap(Pic1TextBox.Text);
            var bmp2 = new Bitmap(Pic2TextBox.Text);

            var t1 = DateTime.Now;
            var diff = ImageComparator.Compare(bmp1, bmp2, withoutTaskBar: false, isTestMode:true);
            var t2 = DateTime.Now;

            bmp1.Save(Pic1TextBox.Text + ".test.png");

            var ts = t2 - t1;

            var tsString = $"処理時間 = {ts.TotalMilliseconds}";
                DiffResultTextBox.Text = string.Empty;
            if (diff != null)
            {
                PicBox.Image = diff.Picture;

                DiffResultTextBox.Text = $"x={diff.Range.X}, y= {diff.Range.Y},処理時間={tsString}";

                MessageBox.Show("OK");
            }
            else
            {
                MessageBox.Show("差分無し");
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            var path = openFileDialog1.FileName;

            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }
            Pic1TextBox.Text = path;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            var path = openFileDialog1.FileName;

            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }
            Pic2TextBox.Text = path;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            var bmpPath1 = Pic1TextBox.Text;
            var bmpPath2 =Pic2TextBox.Text;

            var diff = ImageComparator.DiffRectBitmap(bmpPath1, bmpPath2);
            if (diff != null)
            {
                PicBox.Image = diff;

                //DiffResultTextBox.Text = $"x={diff.Range.X}, y= {diff.Range.Y},処理時間={tsString}";

                MessageBox.Show("OK");
            }
            else
            {
                MessageBox.Show("差分無し");
            }

        }
    }
}
