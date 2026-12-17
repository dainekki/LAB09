using System;
using System.Collections.Generic;
using System.Text;

namespace LAB09
{
    internal class Store
    {
        private List<StoredObject> objects = new List<StoredObject>();

        private bool HasWooden()
        {
            foreach (var obj in objects)
                if (obj is Wooden) return true;
            return false;
        }

        private bool HasChemical()
        {
            foreach (var obj in objects)
                if (obj is Chemical) return true;
            return false;
        }

        public void AddToStore(StoredObject s)
        {
            if (s is Wooden && HasChemical())
            {
                Console.WriteLine($"Нельзя добавить {s.Name} (Дерево), так как на складе уже есть Химикаты!");
                return;
            }
            if (s is Chemical && HasWooden())
            {
                Console.WriteLine($"Нельзя добавить {s.Name} (Химикат), так как на складе уже есть Дерево!");
                return;
            }

            if (s is IDanger dangerObject)
            {
                dangerObject.Warning();
            }

            objects.Add(s);
        }

        public void RemoveFromStore(StoredObject s)
        {
            bool isDangerous = s is IDanger;
            bool isExpired = DateTime.Now > s.RegistrationDate.AddDays(s.StorageTermDays);

            if (isDangerous || isExpired)
            {
                objects.Remove(s);
                Console.WriteLine($"{s.Name} удален со склада. (Опасный: {isDangerous}, Просрочен: {isExpired})");
            }
            else
            {
                Console.WriteLine($"Нельзя удалить {s.Name}. Он не опасен и срок хранения еще не истек!");
            }
        }

        public override string ToString()
        {
            string result = "содержимое склада";
            if (objects.Count == 0) result += "(Склад пуст)\n";

            foreach (var obj in objects)
            {
                result += obj.ToString() + "\n";
            }
            return result;
        }
    }
}
