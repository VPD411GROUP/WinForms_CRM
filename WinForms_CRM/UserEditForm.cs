using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinForms_CRM
{
    // Окно для редактирования пользовталей
    public partial class UserEditForm : Form
    {
        // Храним каких-то юзеров
        public User User { get; private set; }

        // Конструктор для добавления нового пользователя
        public UserEditForm()
        {
            InitializeComponent();
            User = new User();
        }

        // Конструктор для редактирования существующего пользователя
        public UserEditForm(User user)
        {
            InitializeComponent();
            User = user;
            textBoxName.Text = user.Name;
            textBoxEmail.Text = user.Email;
            numericUpDownAge.Value = user.Age;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Валидация данных
            // IsNullOrWhiteSpace - если пустота или пробел
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя пользователя");
                return;
            }

            // Сохранение данных
            User.Name = textBoxName.Text;
            User.Email = textBoxEmail.Text;
            User.Age = (int)numericUpDownAge.Value;

            // Говорим, что всё ОК
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Если происходит отмена
        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Диалоговое окно - отменить / Закрываем окно
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void UserEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}
