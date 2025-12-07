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
using ClassLibrary3;

namespace netlab8
{
    public partial class Form5 : Form
    {
        private FileReader fileReader = new FileReader();
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName = GetFileName(textBoxFileName.Text);

            if (!File.Exists(fileName))
            {
                MessageBox.Show($"Ошибка: Файл '{fileName}' не найден.");
                return;
            }

            string content = fileReader.ReadFile(fileName);
            textBoxFileContent.Text = content;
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
