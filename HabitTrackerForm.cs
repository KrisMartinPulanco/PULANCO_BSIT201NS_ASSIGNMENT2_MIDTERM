using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PULANCO_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class HabitTrackerForm : Form
    {
        public HabitTrackerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please enter the habit you completed!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                string currentTime = DateTime.Now.ToShortTimeString();


                listBox1.Items.Add($"✅ {textBox1.Text} - Completed at {currentTime}");


                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
