using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PULANCO_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class DailyPlannerForm : Form
    {
        public DailyPlannerForm()
        {
            InitializeComponent();
        }

        private void DailyPlannerForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please enter a task and select a priority!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                string taskEntry = $"[{comboBox1.Text}] {textBox1.Text}";
                listBox1.Items.Add(taskEntry);

                
                textBox1.Clear();
                comboBox1.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
