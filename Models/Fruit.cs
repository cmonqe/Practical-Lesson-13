namespace Practical_Lesson__13.Models;

using System;
using System.IO;

public class Fruit
{
    private string _name = "";
    private string _color = "";

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.");
            _name = value.Trim();
        }
    }

    public string Color
    {
        get => _color;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Color cannot be empty.");
            _color = value.Trim();
        }
    }

    public Fruit() { } // параметри конструктора для серіалізації

    public Fruit(string name, string color)
    {
        Name = name;
        Color = color;
    }

    // Друк на консоль
    public virtual void Input()
    {
        Input(Console.In);
    }

    // Оверлоад для файлів/потоків
    public virtual void Input(TextReader reader)
    {
        if (reader is null) throw new ArgumentNullException(nameof(reader));

        // If reading from console — show prompts
        bool isConsole = ReferenceEquals(reader, Console.In);

        if (isConsole) Console.Write("Enter fruit name: ");
        string? name = reader.ReadLine();
        if (name is null) throw new EndOfStreamException("Unexpected end of input (Name).");

        if (isConsole) Console.Write("Enter fruit color: ");
        string? color = reader.ReadLine();
        if (color is null) throw new EndOfStreamException("Unexpected end of input (Color).");

        Name = name;
        Color = color;
    }

    // Друк на консоль
    public virtual void Print()
    {
        Print(Console.Out);
    }

    // Оверлоад для писачів (файли/тести)
    public virtual void Print(TextWriter writer)
    {
        if (writer is null) throw new ArgumentNullException(nameof(writer));
        writer.WriteLine(ToString());
    }

    public override string ToString()
        => $"{GetType().Name}: Name={Name}, Color={Color}";
}
