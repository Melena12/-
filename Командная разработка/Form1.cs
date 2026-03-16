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
using static System.Collections.Specialized.BitVector32;
using Командная_разработка;


namespace Командная_разработка
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnВойти_Click(object sender, EventArgs e)
        {
            // Используем нашу "прозрачную" Session!
            using (SqlConnection conn = new SqlConnection(Session.ConnectionString))
                try
                {
                    conn.Open();
                    // Ищем игрока по нику из TextBox (проверьте имя вашего поля, например txtLogin)
                    string sql = "SELECT PlayerId, Nickname, Balance FROM Players WHERE Nickname = @name";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@name", txtLogin.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Заменяем старые строки на эти (с Convert):
                        Session.PlayerId = Convert.ToInt32(reader["PlayerId"]);
                        Session.Nickname = reader["Nickname"].ToString();
                        Session.CurrentBalance = Convert.ToDecimal(reader["Balance"]);
                        Session.PlayerLevel = Convert.ToInt32(reader["LevelId"]);

                        MessageBox.Show($"Добро пожаловать, {Session.Nickname}!");

                        // ПЕРЕХОД НА ВТОРУЮ ФОРМУ
                        Form2 mainForm = new Form2();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Такой логин не найден. Нажмите 'Регистрация'");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка подключения: " + ex.Message);
                }
            }

        private void btnРегистрация_Click(object sender, EventArgs e)
        {
            
        }
    }
}

