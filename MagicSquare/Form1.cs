using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MagicSquare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        public int[,] GenerateMagicSquare(int n)
        {
            int[,] magicSquare = new int[n, n];

            int r = 0, c = n / 2;

            for (int i = 1; i <= n * n; ++i)
            {
                magicSquare[r, c] = i;

                if (i % n == 0)
                {
                    r = r + 1;
                }
                else
                {
                    r = (r == 0 ? n - 1 : r - 1);
                    c = (c + 1) % n;
                }
            }

            return magicSquare;
        }

        private void GenButton_Click(object sender, EventArgs e)
        {
            int n;
            if (int.TryParse(InputBox.Text, out n) && n > 0)
            {
                int[,] magicSquare = GenerateMagicSquare(n);

                // Clear the text box from previous outputs
                OutputBox.Text = "";

                // Clear the panel
                panelOutput.Controls.Clear();

                // For loop to output the Magic Square values in order
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        OutputBox.Text += $"{magicSquare[i, j],-4} ";
                    }
                    OutputBox.Text += Environment.NewLine;
                }


     /////// Code below referenced from github to make the right-side panel graphics because it was difficult to make the green boxes///////
                
                const int cellSize = 30;
                const int margin = 5;
                int totalWidth = n * (cellSize + margin) - margin;
                int totalHeight = n * (cellSize + margin) - margin;
                int offsetX = (panelOutput.Width - totalWidth) / 2;
                int offsetY = (panelOutput.Height - totalHeight) / 2;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        Label label = new Label();
                        label.Text = magicSquare[i, j].ToString();
                        label.AutoSize = false;
                        label.Size = new Size(cellSize, cellSize);
                        label.TextAlign = ContentAlignment.MiddleCenter;
                        label.BackColor = Color.LimeGreen;
                        label.BorderStyle = BorderStyle.FixedSingle;
                        int x = offsetX + j * (cellSize + margin);
                        int y = offsetY + i * (cellSize + margin);
                        label.Location = new Point(x, y);
                        panelOutput.Controls.Add(label);
                    }
                }

            }
        }
    }
}
