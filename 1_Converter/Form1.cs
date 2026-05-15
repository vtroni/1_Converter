namespace _1_Converter
{
    public partial class frmConv : Form
    {
        public frmConv()
        {
            InitializeComponent();
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            double pUSD, course, pUAH;

            pUSD = double.Parse(txtUSD.Text);
            course = double.Parse(txtCourse.Text);

            pUAH = pUSD * course;

            lblUAH.Text = pUAH.ToString();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}