using System;
using System.Collections.Generic;
using System.Text;

namespace LAB09
{
    internal class Metal : StoredObject
    {
        public string MetalType { get; set; }
        public double Weight { get; set; }

        public Metal(int invNum, string name, DateTime regDate, int term, string metalType, double weight)
            : base(invNum, name, regDate, term)
        {
            MetalType = metalType;
            Weight = weight;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Тип металла: {MetalType}, Вес: {Weight} кг";
        }
    }
}
