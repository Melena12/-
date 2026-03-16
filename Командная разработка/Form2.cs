using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Командная_разработка
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Устанавливаем текст из нашей "умной" сессии
            lblPlayerName.Text = "Игрок: " + Session.Nickname;
            lblPlayerBalance.Text = "Баланс: " + Session.CurrentBalance.ToString("N0") + " $";

            // Уровень мы пока в сессию не записывали, давайте добавим его прямо сейчас
            // (Если в Session еще нет переменной Level, можно просто написать "Уровень: 1")
            lblPlayerLevel.Text = "Уровень: " + Session.PlayerLevel;
        }
    }
}
