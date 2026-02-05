using System;
using System.IO;

namespace Practical_Lesson__13.Models
{
    // Успадковуємося від Fruit
    public class Citrus : Fruit
    {
        private double _vitaminC;

        public double VitaminC
        {
            get => _vitaminC;
            // Перевірка на від'ємне значення
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(VitaminC), "Vitamin C cannot be negative.");
                _vitaminC = value;
            }
        }

        public Citrus() { } // для серіалізації

        public Citrus(string name, string color, double vitaminC)
            : base(name, color)
        {
            VitaminC = vitaminC;
        }

        public override void Input(TextReader reader)
        {

            // Спочатку викликаємо батьківський метод для введення загальних властивостей
            base.Input(reader);

            bool isConsole = ReferenceEquals(reader, Console.In);
            if (isConsole) Console.Write("Enter vitamin C (grams): ");
            string? s = reader.ReadLine();
            if (s is null) throw new EndOfStreamException("Unexpected end of input (VitaminC).");

            if (!double.TryParse(s, out double v))
                throw new FormatException("Vitamin C must be a number.");

            VitaminC = v;
        }

        public override string ToString()
            => $"{base.ToString()}, VitaminC={VitaminC:0.###}g";
    }
}
