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
    // Основное окно
    public partial class MainForm : Form
    {
        // Список для хранения юзеров
        private BindingList<User> users = new BindingList<User>();

        public MainForm()
        {
            InitializeComponent();
            listBoxUsers.DataSource = users; // Получаем данные из users

            users.Add(new User { Name = "Иван Иванов", Email = "ivan@mail.ru", Age = 25 });
            users.Add(new User { Name = "Петр Петров", Email = "petr@mail.ru", Age = 30 });
        }

        // Обработка нажатия кнопки "Добавить"
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Вызываем форму для редактирования
            UserEditForm editForm = new UserEditForm();

            // Если всё ОК
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Добавляем User из editForm
                users.Add(editForm.User);

                // Оповещаем, что пользователь добавлен
                toolStripStatusLabel.Text = $"Пользователь {editForm.User.Name} добавлен";
            }
        }

        // Обработка нажатия кнопки "Изменить"
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            // Если пользователь не выбран
            if (listBoxUsers.SelectedItems == null)
            {
                MessageBox.Show("Выберите пользователя для редактирования");
                return;
            }

            // Получаем выбранного юзера (через конвертацию)
            User selectedUser = (User)listBoxUsers.SelectedItem;
            
            // Передаем юзера в конструктор формы редактирования
            UserEditForm editForm = new UserEditForm(selectedUser);

            // Если всё ОК
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                int index = listBoxUsers.SelectedIndex; // Запоминаем индекс юзера
                users.ResetItem(index);                 // Обновляем пользователя по этому индексу
                toolStripStatusLabel.Text = $"Пользователь {selectedUser.Name} изменен"; // Оповещаем
            }
        }
    }

    // Класс для хранения юзеров
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Age} лет)";
        }
    }


}
