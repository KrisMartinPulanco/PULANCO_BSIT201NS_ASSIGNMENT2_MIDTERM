using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PULANCO_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class FocusTimerForm : Form
    {
        int totalSeconds;
        public FocusTimerForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Remove 'int' from here, just use the variable
                totalSeconds = int.Parse(textBox1.Text) * 60;
                timer1.Enabled = true;
                timer1.Interval = 1000;
                timer1.Start();
            }
            catch
            {
                MessageBox.Show("Please enter a valid number of minutes!");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (totalSeconds > 0)
            {
                totalSeconds--;
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60;
                lblDisplay.Text = $"{minutes:D2}:{seconds:D2}";
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Focus time is over! Take a break.");
            }
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
    }
}
