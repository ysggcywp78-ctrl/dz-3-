using System;
using System.Collections.Generic;

public abstract class Document
{
    public string Author { get; }
    protected Document(string author) => Author = author;
    public abstract void Render();
}

public class TextDocument : Document
{
    public string Content { get; }
    public TextDocument(string author, string content) : base(author) => Content = content;
    public override void Render() => Console.WriteLine($"Текст (автор: {Author}): {Content}");
}

public class ImageDocument : Document
{
    public string Resolution { get; }
    public ImageDocument(string author, string resolution) : base(author) => Resolution = resolution;
    public override void Render() => Console.WriteLine($"Изображение (автор: {Author}), {Resolution}");
}

public class Program
{
    public static void Main()
    {
        var docs = new List<Document>
        {
            new TextDocument("Иван Петров", "Договор №17"),
            new ImageDocument("Анна Сидорова", "1920x1080"),
            new TextDocument("Олег Васильев", "Записка"),
            new ImageDocument("Мария Кузнецова", "3840x2160")
        };

        foreach (var d in docs) d.Render();
    }
}