using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace zd2_YanitzkiAntonAlekseevich
{
    static class PhoneBookLoader
    {
        //Загрузка контактов из файла
        public static void Load(PhoneBook phoneBook, string fileName)
        {
            if (!File.Exists(fileName)) return;

            phoneBook.Clear();
            using (StreamReader sr = File.OpenText(fileName))
            {
                while (!sr.EndOfStream)
                {
                    var line = sr.ReadLine();
                    var values = line.Split(';');
                    if (values.Length >= 2)
                    {
                        phoneBook.AddContact(values[0].Trim(), values[1].Trim());
                    }
                }
            }
        }
        //Сохранение контаков в файл
        public static void Save(PhoneBook phoneBook, string fileName)
        {
            using (StreamWriter sw = File.AppendText(fileName))
            {
                foreach (var contact in phoneBook.GetAllContacts())
                {
                    sw.WriteLine($"{contact.Name};{contact.Phone}");
                }
            }
        }
    }
}
