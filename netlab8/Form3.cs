using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassLibrary1;

namespace netlab8
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string folderName = textBoxFolderName.Text;

            if (string.IsNullOrEmpty(folderName))
            {
                MessageBox.Show("Пожалуйста, введите имя папки.");
                return;
            }

            try
            {
                FolderCreator folderCreator = new FolderCreator();
                folderCreator.CreateFolder(folderName);
                MessageBox.Show($"Папка '{folderName}' успешно создана.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании папки: {ex.Message}");
            }
        }
    }
}
