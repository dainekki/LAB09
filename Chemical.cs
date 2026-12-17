using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LAB09
{
    internal class Chemical : StoredObject, IDanger
    {
        public string ChemicalType { get; set; }
        public string HazardClass { get; set; }

        public Chemical(int invNum, string name, DateTime regDate, int term, string chemType, string hazardClass)
            : base(invNum, name, regDate, term)
        {
            ChemicalType = chemType;
            HazardClass = hazardClass;
        }

        public void Warning()
        {
            Console.WriteLine($"Внимание.{Name} (Химикат) - КЛАСС ОПАСНОСТИ: {HazardClass}! Требует особых условий хранения.");
        }

        public override string ToString()
        {
            return base.ToString() + $" | Тип: {ChemicalType}, Класс опасности: {HazardClass}";
        }
    }
}
