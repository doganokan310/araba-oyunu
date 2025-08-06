using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace araba_oyunu
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            int arabaHizi = 5;
            int dusmanHizi = 5;
            Random rnd = new Random();
            private void gameTimer_Tick(object sender, EventArgs e)
        {
            enemyCar1.Top += dusmanHizi;
            enemyCar2.Top += dusmanHizi;

            if (enemyCar1.Top > this.Height)
            {
                enemyCar1.Top = -enemyCar1.Height;
                enemyCar1.Left = rnd.Next(0, this.ClientSize.Width - enemyCar1.Width);
            }
            if (enemyCar2.Top > this.Height)
            {
                enemyCar2.Top = -enemyCar2.Height;
                enemyCar2.Left = rnd.Next(0, this.ClientSize.Width - enemyCar2.Width);
            }
            // Çarpışma kontrolü
            if (playerCar.Bounds.IntersectsWith(enemyCar1.Bounds) || playerCar.Bounds.IntersectsWith(enemyCar2.Bounds))
            {
                gameTimer.Stop();
                labelGameOver.Visible = true;
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && playerCar.Left > 0)
                playerCar.Left -= arabaHizi;
            if (e.KeyCode == Keys.Right && playerCar.Right < this.ClientSize.Width)
                playerCar.Left += arabaHizi;
            if (e.KeyCode == Keys.Up && playerCar.Top > 0)
                playerCar.Top -= arabaHizi;
            if (e.KeyCode == Keys.Down && playerCar.Bottom < this.ClientSize.Height)
                playerCar.Top += arabaHizi;
        }
    }


}
    }
}
