using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ed1702_1
{

    enum PolType { MALE, FEMALE };

    internal class User
    {
        public string Fio {  get; set; }
        public string City { get; set; }
        public string Pol {  get; set; }

        public string Languages { get; set; }

        public User(string fio, string city, PolType pol, string languages)
        {
            Fio = fio;
            City = city;
            Pol = (pol == PolType.FEMALE ? "Женский\n" : "Мужской\n");
            Languages = languages;
        }

        public override string ToString() {
            return 
                "ФИО: " + Fio + "\n" +
                "Город: " + City + "\n" +
                "Пол: " + Pol + "\n" +
                "Выбранные языки:\n" + Languages;
        }
    }
}
