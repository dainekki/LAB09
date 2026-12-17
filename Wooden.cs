using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace LAB09
{
    internal class Wooden : StoredObject, IDanger
    {
        public string WoodType { get; set; }
        public bool IsFlammable { get; set; }

        public Wooden(int invNum, string name, DateTime regDate, int term, string woodType, bool isFlammable)
            : base(invNum, name, regDate, term)
        {
            WoodType = woodType;
            IsFlammable = isFlammable;
        }

        public void Warning()
        {
            if (IsFlammable)
                Console.WriteLine($"Внимание.{Name} (Дерево) - ЛЕГКОВОСПЛАМЕНЯЕМО! Опасность пожара.");
        }

        public override string ToString()
        {
            return base.ToString() + $" | Тип дерева: {WoodType}, Горючесть: {IsFlammable}";
        }
    }
}
