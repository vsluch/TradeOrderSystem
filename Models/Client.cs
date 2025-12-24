using System;
using System.Xml.Serialization;

namespace TradeOrderSystem.Models
{
    [Serializable]
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public Client() { }

        public Client(string name, string phone, string email = "", string address = "")
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Phone = phone ?? throw new ArgumentNullException(nameof(phone));
            Email = email;
            Address = address;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) &&
                   !string.IsNullOrWhiteSpace(Phone);
        }

        public string GetValidationErrors()
        {
            var errors = new System.Collections.Generic.List<string>();

            if (string.IsNullOrWhiteSpace(Name))
                errors.Add("Имя клиента обязательно");
            if (string.IsNullOrWhiteSpace(Phone))
                errors.Add("Телефон клиента обязателен");

            return string.Join(", ", errors);
        }

        [XmlIgnore]
        public string DisplayInfo => $"{Name} ({Phone})";

        public override string ToString() => DisplayInfo;
    }
}