namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            {
                this.Font = new Font("Times New Roman", 12.0F);
                this.Text = "Грек харфлари"; button1.Text = "Хисоблаш";
                // бета = 2 х Пи х R
                label1.Text = String.Format("Айлана узунлигини топамиз: \n" +
                   " {0} = 2{1}{2}{1}R, \n" + "бу ерда {2} = {3}",
                   Convert.ToChar(0x3B2), Convert.ToChar(0x2219),
                   Convert.ToChar(0x3C0), Math.PI);
                // Бу ерда: 0=бета, 1 - нукта, 2 - Пи, 3 - Пи
                label2.Text = "Радиусни киритинг R:";
                textBox1.Clear();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // Сон киритилганлигини текшириш:
            Single R; // - радиус
            var Число_ли = Single.TryParse(textBox1.Text,
                      System.Globalization.NumberStyles.Number,
                      System.Globalization.NumberFormatInfo.CurrentInfo,
                      out R);
            if (Число_ли == false)
            {
                MessageBox.Show("Сони киритилиши лозим!", "Хатолик",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // - Агар хатолик юзага келган булса, процедурадан чикиш лозим
            }
            var beta = 2 * Math.PI * R;
            // 0x3B2 - бета грек харфи
            MessageBox.Show(String.Format("Айлана узунлиги {0} = {1:F4}",
                           Convert.ToChar(0x3B2), beta), "Грек харфи");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
