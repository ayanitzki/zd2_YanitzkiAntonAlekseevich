using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_YanitzkiAntonAlekseevich
{
    public class PhoneBook
    {
        private List<Contact> contacts = new List<Contact>();

        public List<Contact> GetAllContacts()
        {
            return contacts;
        }
        //Поиск по имени
        public List<Contact> FindByName(string name)
        {
            return contacts.Where(c => c.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }
        //Добавление контакта
        public void AddContact(Contact contact)
        {
            if (contact != null) contacts.Add(contact);
        }
        //Перегрузка добавления контакта
        public void AddContact(string name, string phone)
        {
            contacts.Add(new Contact(name, phone));
        }
        //Удаление контакта по объекту
        public void RemoveContact(Contact contact)
        {
            contacts.Remove(contact);
        }
        //Удаление контакта по имени
        public void RemoveContact(string name)
        {
            contacts.RemoveAll(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        //Очистка телефонной книги
        public void Clear()
        {
            contacts.Clear();
        }
    }
}
