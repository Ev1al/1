using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace _4Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // 👇 Теперь публичные — доступны для тестов
        public bool IsValidInput(string login, string password)
        {
            return !string.IsNullOrWhiteSpace(login) && !string.IsNullOrWhiteSpace(password);
        }

        public string GetTargetFormName(string login)
        {
            if (string.IsNullOrWhiteSpace(login))
                return null;

            switch (login.ToLower().Trim())
            {
                case "admin":
                    return "Form2";
                case "manager":
                    return "Form4";
                case "klad":
                    return "Form3";
                default:
                    return null;
            }
        }

        public bool IsLoginTooLong(string login, int maxLength = 20)
        {
            return login?.Length > maxLength;
        }

        public void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;

            if (!IsValidInput(login, password))
            {
                MessageBox.Show("Будьте добры, заполните все данные. Спасибо.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (IsLoginTooLong(login))
            {
                MessageBox.Show("Логин слишком длинный.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = @"Server=ADCLG1;Database=Абакумова Евгения УП 02.01;Trusted_Connection=True;";
            string query = "SELECT COUNT(*) FROM Пользователи WHERE логин = @Login AND пароль = @Password";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);

                        connection.Open();
                        int count = (int)command.ExecuteScalar();

                        if (count > 0)
                        {
                            string targetFormName = GetTargetFormName(login);

                            if (targetFormName == null)
                            {
                                MessageBox.Show("У этого пользователя не назначена должность.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            Form targetForm = null;

                            switch (targetFormName)
                            {
                                case "Form2":
                                    targetForm = new Form2();
                                    break;
                                case "Form4":
                                    targetForm = new Form4();
                                    break;
                                case "Form3":
                                    targetForm = new Form3();
                                    break;
                            }

                            targetForm?.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Неправильный логин или пароль.", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}