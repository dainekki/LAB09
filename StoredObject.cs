using System;
using System.Collections.Generic;
using System.Text;

namespace LAB09
{
    internal class StoredObject
    {
        public int InventoryNumber { get; set; }
        public string Name { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int StorageTermDays { get; set; }

        public StoredObject(int inventoryNumber, string name, DateTime registrationDate, int storageTermDays)
        {
            InventoryNumber = inventoryNumber;
            Name = name;
            RegistrationDate = registrationDate;
            StorageTermDays = storageTermDays;
        }

        public override string ToString()
        {
            return $"[{InventoryNumber}] {Name} (Зарегистрирован: {RegistrationDate.ToShortDateString()}, Срок хранения: {StorageTermDays} дн.)";
        }
    }
}
