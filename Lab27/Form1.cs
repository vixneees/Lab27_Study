using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab27
{
    public partial class Form1 : Form
    {
        FileSystem fs = new FileSystem();
        PreviewService preview = new PreviewService();

        string currentPath = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = fs.GetDrives();
            comboBox1.DisplayMember = "Name";
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            this.WindowState = FormWindowState.Maximized;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                return;
            }

            var drive = (DriveInfo)comboBox1.SelectedItem;
            currentPath = drive.Name;

            LoadData();
            ShowDriveInfo(drive);
        }

        void LoadData()
        {
            try
            {
                listBox1.DataSource = null;
                listBox2.DataSource = null;

                listBox1.DataSource = fs.GetDirectories(currentPath);
                listBox2.DataSource = fs.GetFiles(currentPath);

                listBox2.DisplayMember = "Name";
            }
            catch
            {
                MessageBox.Show("Помилка доступу до папки");
            }
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
            {
                return;
            }

            string path = listBox1.SelectedItem.ToString();
            currentPath = path;

            LoadData();
            label6.Text = path;
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem is FileInfo file)
            {
                pictureBox1.Image = preview.LoadImage(file.FullName);
                textBox1.Text = preview.ReadText(file.FullName);
                label1.Text = preview.GetAttributes(file.FullName);
            }
        }

        void ShowFileInfo(FileInfo file)
        {
            label6.Text = $"Name: {file.Name}\n" + $"Size: {file.Length} bytes\n" + $"Extension: {file.Extension}\n" + $"Path: {file.FullName}";
        }

        void ShowDriveInfo(DriveInfo drive)
        {
            label6.Text = $"Drive: {drive.Name}\n" + $"Type: {drive.DriveType}\n" + $"Total: {drive.TotalSize}\n" + $"Free: {drive.TotalFreeSpace}";
        }

        void ShowPreview(string path)
        {
            var img = preview.LoadImage(path);
            pictureBox1.Image = img;

            textBox1.Text = preview.ReadText(path);

            label6.Text += "\n\nAttributes: " + preview.GetAttributes(path);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            listBox2.DataSource = fs.FilterFiles(currentPath, "*" + textBox2.Text + "*");
            listBox2.DisplayMember = "Name";
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(currentPath))
            {
                return;
            }

            try
            {
                listBox1.DataSource = fs.FilterDirectories(currentPath, "*" + textBox3.Text + "*");
            }
            catch 
            { 

            }
        }

        private void listBox2_DoubleClick(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem == null)
            {
                return;
            }

            var file = (FileInfo)listBox2.SelectedItem;
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = file.FullName,
                UseShellExecute = true
            });
        }
    }
}
