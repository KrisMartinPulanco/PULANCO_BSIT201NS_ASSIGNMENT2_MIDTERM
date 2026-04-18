namespace PULANCO_BSIT201NS_ASSIGNMENT2_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

            if (Application.OpenForms["DailyPlannerForm"] == null)
            {
                DailyPlannerForm frm = new DailyPlannerForm();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                Application.OpenForms["DailyPlannerForm"]!.Activate();
            }

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms["HabitTrackerForm"] == null)
            {
                HabitTrackerForm frm = new HabitTrackerForm();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                Application.OpenForms["HabitTrackerForm"]!.Activate();
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms["FocusTimerForm"] == null)
            {
                FocusTimerForm frm = new FocusTimerForm();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                Application.OpenForms["FocusTimerForm"]!.Activate();
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms["NotesForm"] == null)
            {
                NotesForm frm = new NotesForm();
                frm.MdiParent = this;
                frm.Show();
            }
            else
            {
                Application.OpenForms["NotesForm"]!.Activate();
            }
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}


