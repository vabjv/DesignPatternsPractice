using System.Collections.Generic;
using System;

public abstract class DocElement
{
    public string Name { get; }

    public DocElement(string name) => Name = name;

    public abstract void Accept(IDocumentVisitor visitor);
}

public class TextElement : DocElement
{
    public string Content { get; }

    public TextElement(string name, string content)
        : base(name) { Content = content; }

    public override void Accept(IDocumentVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class ImageElement : DocElement
{
    public string FilePath { get; }
    public ImageElement(string name, string filePath) : base(name) => FilePath = filePath;

    public override void Accept(IDocumentVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public class TableElement : DocElement
{
    public int Rows { get; }
    public int Cols { get; }
    public TableElement(string name, int rows, int cols) : base(name) { Rows = rows; Cols = cols; }

    public override void Accept(IDocumentVisitor visitor)
    {
        visitor.Visit(this);
    }
}

public interface IDocumentVisitor
{
    void Visit(TextElement text);
    void Visit(ImageElement image);
    void Visit(TableElement table);
}


// ==================== 4. 具体访问者 A：导出 HTML ====================
public class HtmlExportVisitor : IDocumentVisitor
{
    public void Visit(TextElement text)
        => Console.WriteLine($"<p>{text.Content}</p>");

    public void Visit(ImageElement image)
        => Console.WriteLine($"<img src=\"{image.FilePath}\" />");

    public void Visit(TableElement table)
        => Console.WriteLine($"<table rows={table.Rows} cols={table.Cols}></table>");
}

// ==================== 5. 具体访问者 B：导出 Markdown ====================
public class MarkdownExportVisitor : IDocumentVisitor
{
    public void Visit(TextElement text)
        => Console.WriteLine(text.Content);

    public void Visit(ImageElement image)
        => Console.WriteLine($"![{image.Name}]({image.FilePath})");

    public void Visit(TableElement table)
        => Console.WriteLine($"| {"|".PadRight(table.Cols * 4)} |\n(共{table.Rows}行)");
}

// ==================== 6. 具体访问者 C：统计字数 ====================
public class WordCountVisitor : IDocumentVisitor
{
    private int _totalWords = 0;

    public void Visit(TextElement text)
        => _totalWords += text.Content.Split(' ').Length;

    public void Visit(ImageElement image)
        => _totalWords += 1; // 图片算1个词

    public void Visit(TableElement table)
        => _totalWords += table.Rows * table.Cols;

    public void ShowResult()
        => Console.WriteLine($"文档总词数：{_totalWords}");
}

public class Document
{
    private readonly List<DocElement> _elements = new();

    public void Add(DocElement element) => _elements.Add(element);

    public void Accept(IDocumentVisitor visitor)
    {
        foreach(var element in _elements)
        {
            element.Accept(visitor);
        }
    }
}

public class Program
{
    public static void Main()
    {
        var doc = new Document();
        doc.Add(new TextElement("标题", "Hello World"));
        doc.Add(new ImageElement("封面图", "/images/cover.png"));
        doc.Add(new TableElement("数据表", 3, 4));

        // 操作1：导出 HTML（随时加，不改元素类）
        Console.WriteLine("=== HTML 导出 ===");
        doc.Accept(new HtmlExportVisitor());

        // 操作2：导出 Markdown
        Console.WriteLine("\n=== Markdown 导出 ===");
        doc.Accept(new MarkdownExportVisitor());

        // 操作3：统计词数
        Console.WriteLine("\n=== 词数统计 ===");
        var counter = new WordCountVisitor();
        doc.Accept(counter);
        counter.ShowResult();
    }
}