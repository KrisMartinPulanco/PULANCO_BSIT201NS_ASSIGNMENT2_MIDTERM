using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PULANCO_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class NotesForm : Form
    {
        public NotesForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Text Files (*.txt)|*.txt";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {

                    System.IO.File.WriteAllText(saveFile.FileName, richTextBox1.Text);
                    MessageBox.Show("Notes saved successfully!", "Success");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving notes: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
        }
    }
}
