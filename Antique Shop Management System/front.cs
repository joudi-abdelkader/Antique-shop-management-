namespace Antique_Shop_Management_System
{
    public partial class front : Form
    {
        public front()
        {
            InitializeComponent();
            timer1.Start();
        }

        private void front_Load(object sender, EventArgs e)
        {

        }

        int startprog = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            startprog++;
            progressBar1.Value = startprog;
            percentage.Text = startprog.ToString()+" %";
            if(progressBar1.Value == 100)
            {
                progressBar1.Value = 0;
                Login ob = new Login();
                ob.Show();
                this.Hide();
                timer1.Stop();

            }

        }
    }
}
