using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SearchStringForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void DirectoryButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files|*.txt";
            openFileDialog.Title = "Select a Text File";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                DirectoryBox.Text = openFileDialog.FileName;
            }
        }

        private void SearchButton_Click_1(object sender, EventArgs e)
        {
            string filePath = DirectoryBox.Text.Trim();
            string searchWord = SearchBox.Text.Trim();

            try
            {
                string text = File.ReadAllText(filePath);
                int totalCount = CountOccurrences(text, searchWord);
                OccurrencesBox.Text = totalCount.ToString();

                string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                List<string> occurrences = new List<string>();
                int count = 0;

                foreach (string line in lines)
                {
                    if (line.IndexOf(searchWord, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        occurrences.Add($"Word: \"{searchWord}\", sentence: {line}");
                        count++;
                        if (count >= 100)
                            break;
                    }
                    if (count >= 100)
                        break;
                }



                ResultBox.Clear();
                ResultBox.AppendText($"Occurrences of '{searchWord}' in the text: {count}{Environment.NewLine}{Environment.NewLine}");

                if (occurrences.Any())
                {
                    foreach (string occurrence in occurrences)
                    {
                        ResultBox.AppendText($"{occurrence}{Environment.NewLine}{Environment.NewLine}"); // Add Environment.NewLine for spacing
                    }
                }
                else
                {
                    ResultBox.AppendText("No occurrences found." + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int CountOccurrences(string text, string searchWord)
        {
            int count = 0;
            int index = text.IndexOf(searchWord, StringComparison.OrdinalIgnoreCase);
            while (index != -1)
            {
                count++;
                index = text.IndexOf(searchWord, index + searchWord.Length, StringComparison.OrdinalIgnoreCase);
            }
            return count;
        }
    }
}
