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

namespace netlab8
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fileName = GetFileName(textBoxFileName.Text);

            if (!File.Exists(fileName))
            {
                MessageBox.Show($"Ошибка: файл '{fileName}' не найден.");
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(fileName);

                double[] numbers = lines.Select(line => double.Parse(line.Trim())).ToArray();

                if (numbers.Length < 2)
                {
                    MessageBox.Show("Ошибка: в файле должно быть как минимум два числа.");
                    return;
                }

                double difference = numbers.Last() - numbers.First();

                textBoxResult.Text = $"{difference}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: в файле содержатся некорректные данные. Ожидаются только числа.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}");
            }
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
