using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace zd2_YanitzkiAntonAlekseevich
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PhoneBook book = new PhoneBook();
        private string currentFile = "contacts.csv";
        public MainWindow()
        {
            InitializeComponent();
            // Автоматическая загрузка базы при запуске
            PhoneBookLoader.Load(book, currentFile);
            RefreshGrid();
        }
        private bool ValidateInput()
        {
            //1.Очистка от случайных пробелов по краям
            string name = TxtName.Text.Trim();
            string phone = TxtPhone.Text.Trim();

            //2.Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Ошибка: Поля 'Имя' и 'Телефон' не должны быть пустыми!",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            //3.Проверка формата Имени (разрешены только буквы, пробелы и дефис)
            bool isNameValid = name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-');
            if (!isNameValid)
            {
                MessageBox.Show("Ошибка: Имя должно содержать только буквы!",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            //4.Проверка формата Телефона (разрешены только цифры и знаки(, ), пробел)
            bool isPhoneValid = phone.All(c => char.IsDigit(c) || c == '(' || c == ')' || char.IsWhiteSpace(c));
            if (!isPhoneValid)
            {
                MessageBox.Show("Ошибка: Телефон должен содержать только цифры и знаки +, -, (), пробелы!",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            // Если все проверки пройдены successfully
            return true;
        }
        //Обновление таблицы
        private void RefreshGrid()
        {
            DgvContacts.ItemsSource = null;
            DgvContacts.ItemsSource = book.GetAllContacts();
        }
        //Кнопка вывода всех контактов
        private void MenuShowAll_Click(object sender, RoutedEventArgs e)
        {
            RefreshGrid();
        }
        //Поиск по имени
        private void MenuFindByName_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите имя для поиска в поле 'Имя'!");
                return;
            }
            DgvContacts.ItemsSource = null;
            DgvContacts.ItemsSource = book.FindByName(TxtName.Text);
        }
        //Добавление через объект
        private void MenuAddObj_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;
            Contact newContact = new Contact(TxtName.Text, TxtPhone.Text);
            book.AddContact(newContact);
            RefreshGrid();
            ClearInputs();
        }
        //Перегрузка добавления (строки напрямую)
        private void MenuAddStrings_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;
            book.AddContact(TxtName.Text, TxtPhone.Text);
            RefreshGrid();
            ClearInputs();
        }
        //Удаление выделенного в таблице объекта
        private void MenuRemoveObj_Click(object sender, RoutedEventArgs e)
        {
            if (DgvContacts.SelectedItem is Contact selectedContact)
            {
                book.RemoveContact(selectedContact);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Выберите контакт в таблице для его удаления!");
            }
        }
        //Перегрузка удаления по имени из текстового поля
        private void MenuRemoveName_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите имя для удаления в поле 'Имя'!");
                return;
            }
            book.RemoveContact(TxtName.Text);
            RefreshGrid();
            ClearInputs();
        }
        //Сохранение изменений в CSV файл
        private void MenuSave_Click(object sender, RoutedEventArgs e)
        {
            PhoneBookLoader.Save(book, currentFile);
            MessageBox.Show("Данные сохранены в файл contacts.csv!");
        }
        //Закрытие программы
        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ClearInputs()
        {
            TxtName.Clear();
            TxtPhone.Clear();
        }
    }
}
