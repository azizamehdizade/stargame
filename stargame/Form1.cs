using System.Windows.Forms;

namespace stargame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Random r = new Random();
        int xal = 0;
        int vaxt = 30;

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            timer1.Interval = 1000;
            timer2.Interval = 800;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            label1.Text = "Xal: " + xal;
            label2.Text = "Vaxt: " + vaxt;

            pictureBox1.Visible = true;
            button1.Enabled = false;

            YerDeyis();
            timer1.Start();
            timer2.Start();
        }

        void YerDeyis()
        {
            int x = r.Next(10, this.ClientSize.Width - pictureBox1.Width - 10);
            int y = r.Next(60, this.ClientSize.Height - pictureBox1.Height - 10);
            pictureBox1.Location = new Point(x, y);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            YerDeyis();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            xal++;
            label1.Text = "Xal: " + xal;
            YerDeyis();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label2.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();
                pictureBox1.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Yekun xalınız: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}