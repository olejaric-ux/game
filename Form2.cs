using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 game = new Form1();
            this.Hide(); // Прячем меню

            // снова показываем это же меню
            game.FormClosed += (s, args) => this.Show();

            game.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();       // Полностью закрываем
        }
    }
}
