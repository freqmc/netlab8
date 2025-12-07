using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using ClassLibrary2;

namespace netlab8
{
    public partial class Form4 : Form
    {
        private FileCreator fileCreator = new FileCreator();
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName = GetFileName(textBoxFileName.Text);
            string content = "Данный файл создан методом 1.";
            fileCreator.CreateFileStreamWriter(fileName, content);
            MessageBox.Show($"Файл '{fileName}' создан методом 1.");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string fileName = GetFileName(textBoxFileName.Text);

            string content = "Данный файл создан методом 2.";
            fileCreator.CreateFileWriteAllText(fileName, content);
            MessageBox.Show($"Файл '{fileName}' создан методом 2.");
        }
        private string GetFileName(string fileName)
        {
            if (!fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                fileName += ".txt";
            }
            return fileName;
        }
    }
}
