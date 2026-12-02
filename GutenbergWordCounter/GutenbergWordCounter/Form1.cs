using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GutenbergWordCounter
{
    public partial class Form1 : Form
    {
        private Label lblBook1;
        private Label lblBook2;
        private TextBox txtFile1;
        private TextBox txtFile2;
        private Button btnBrowse1;
        private Button btnBrowse2;
        private Button btnSubmit;
        private Button btnExit;
        private ListBox lstBoxBook1;
        private ListBox lstBoxBook2;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        private void InitializeCustomControls()
        {
            this.Width = 830;
            this.Height = 550;
            this.Text = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;

            lblBook1 = new Label { Left = 30, Top = 42, Text = "Book 1", Width = 45, Height = 20 };
            txtFile1 = new TextBox { Left = 80, Top = 40, Width = 220, Height = 22 };
            btnBrowse1 = new Button { Left = 310, Top = 38, Text = "Browse", Width = 80, Height = 26 };
            btnBrowse1.Click += btnBrowse1_Click;

            lblBook2 = new Label { Left = 430, Top = 42, Text = "Book 2", Width = 45, Height = 20 };
            txtFile2 = new TextBox { Left = 480, Top = 40, Width = 220, Height = 22 };
            btnBrowse2 = new Button { Left = 710, Top = 38, Text = "Browse", Width = 80, Height = 26 };
            btnBrowse2.Click += btnBrowse2_Click;

            btnSubmit = new Button { Left = 175, Top = 85, Text = "Submit", Width = 90, Height = 28 };
            btnSubmit.Click += btnProcess_Click;

            btnExit = new Button { Left = 575, Top = 85, Text = "Exit", Width = 90, Height = 28 };
            btnExit.Click += (sender, e) => this.Close();

            lstBoxBook1 = new ListBox { Left = 30, Top = 135, Width = 370, Height = 340 };
            lstBoxBook2 = new ListBox { Left = 430, Top = 135, Width = 370, Height = 340 };

            this.Controls.Add(lblBook1);
            this.Controls.Add(txtFile1);
            this.Controls.Add(btnBrowse1);
            this.Controls.Add(lblBook2);
            this.Controls.Add(txtFile2);
            this.Controls.Add(btnBrowse2);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnExit);
            this.Controls.Add(lstBoxBook1);
            this.Controls.Add(lstBoxBook2);
        }

        private void btnBrowse1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFile1.Text = ofd.FileName;
                }
            }
        }

        private void btnBrowse2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFile2.Text = ofd.FileName;
                }
            }
        }

        private async void btnProcess_Click(object sender, EventArgs e)
        {
            string file1 = txtFile1.Text.Trim();
            string file2 = txtFile2.Text.Trim();

            if (string.IsNullOrEmpty(file1) || string.IsNullOrEmpty(file2) || !File.Exists(file1) || !File.Exists(file2))
            {
                MessageBox.Show("Please provide valid file paths for both books.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSubmit.Enabled = false;
            lstBoxBook1.Items.Clear();
            lstBoxBook2.Items.Clear();

            var task1 = ProcessFileAsync(file1);
            var task2 = ProcessFileAsync(file2);

            var results = await Task.WhenAll(task1, task2);

            foreach (var item in results[0])
            {
                lstBoxBook1.Items.Add($"{item.Key} - {item.Value}");
            }

            foreach (var item in results[1])
            {
                lstBoxBook2.Items.Add($"{item.Key} - {item.Value}");
            }

            btnSubmit.Enabled = true;
        }

        // Mary Metzger
        private async Task<KeyValuePair<string, int>[]> ProcessFileAsync(string filePath)
        {
            return await Task.Run(() =>
            {
                string text = File.ReadAllText(filePath);

                var words = text.Split(new char[] { ' ', '\r', '\n', '\t', '.', ',', '!', '?', '(', ')', '[', ']', ';', ':', '"', '-', '_', '*', '—', '‘', '’', '“', '”' },
                                       StringSplitOptions.RemoveEmptyEntries)
                                .Select(w => w.ToLower().Trim())
                                .Where(w => w.Length > 2 && w.All(char.IsLetter));

                var topWords = words.GroupBy(w => w)
                                    .OrderByDescending(g => g.Count())
                                    .Take(10)
                                    .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                                    .ToArray();

                return topWords;
            });
        }
    }
}