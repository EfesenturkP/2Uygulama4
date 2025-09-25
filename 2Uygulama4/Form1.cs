namespace _2Uygulama4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Int32 sayi1, sayi2;
            sayi1 = Convert.ToInt32(textBox1.Text); 
            sayi2 = Convert.ToInt32(textBox2.Text);

            if (sayi1 > sayi2) 
            {
                MessageBox.Show("1. Sayý büyüktür.");
            }
            else if (sayi2 > sayi1)
            {
                MessageBox.Show("2. Sayý büyüktür.");
            }
            else
            { 
                MessageBox.Show("Sayýlar Eþittir.");
            }
        }
    }
}
