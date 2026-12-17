using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LAB09
{
    internal class Plastic : StoredObject, IDanger
    {
        public string PlasticType { get; set; }
        public double Density { get; set; }

        public Plastic(int invNum, string name, DateTime regDate, int term, string plasticType, double density)
            : base(invNum, name, regDate, term)
        {
            PlasticType = plasticType;
            Density = density;
        }

        public void Warning()
        {
            Console.WriteLine($"Внимание.{Name} (Пластик) - может выделять вредные вещества при нагреве.");
        }

        public override string ToString()
        {
            return base.ToString() + $" | Тип пластика: {PlasticType}, Плотность: {Density}";
        }
    }
}
