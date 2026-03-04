using System;
using System.IO;
using System.Linq;

public class LineCounter
{
    private static string[] codeFileExtensions = { ".cs", ".java", ".cpp", ".c", ".py", ".rb", ".js", ".php", ".html", ".css" };


    public int[] CountLines(string filePath)
    {
        int[] statsArray = new int[4];
        if (!string.IsNullOrEmpty(filePath))
        {
            if (IsCodeFile(filePath))
            {
                LineStats stats = CountLinesInFile(filePath);

                statsArray[0] = stats.SumLines; // Sum of lines
                statsArray[1] = stats.CodeLines;  // Number of lines of code
                statsArray[2] = stats.BlankLines; // Number of blank lines
                statsArray[3] = stats.CommentLines; // Number of comment lines

                return statsArray;
            }
        }
        return statsArray;
    }


    private bool IsCodeFile(string filePath)
    {
        string extension = Path.GetExtension(filePath).ToLower();
        return codeFileExtensions.Contains(extension);
    }

    private LineStats CountLinesInFile(string filePath)
    {
        LineStats stats = new LineStats();
        try
        {
            CountLines(filePath, stats);
        }
        catch (IOException e)
        {
            Console.WriteLine(e.StackTrace);
        }
        return stats;
    }

    private void CountLines(string file, LineStats stats)
    {
        using (StreamReader reader = new StreamReader(file))
        {
            string line;
            bool inBlockComment = false;

            while ((line = reader.ReadLine()) != null)
            {
                string trimmedLine = line.Trim();

                if (string.IsNullOrWhiteSpace(trimmedLine))
                {
                    stats.BlankLines++;
                    stats.SumLines++;
                }
                else if (inBlockComment)
                {
                    stats.CommentLines++;
                    if (trimmedLine.EndsWith("*/"))
                    {
                        inBlockComment = false;
                    }
                }
                else if (trimmedLine.StartsWith("/*"))
                {
                    stats.CommentLines++;
                    stats.SumLines++;
                    inBlockComment = !trimmedLine.EndsWith("*/");
                }
                else if (trimmedLine.StartsWith("//"))
                {
                    stats.CommentLines++;
                    stats.SumLines++;
                }
                else
                {
                    stats.CodeLines++;
                    stats.SumLines++;
                    // Check for inline comments within code lines, excluding those within string literals
                    if (ContainsNonLiteralComment(trimmedLine))
                    {
                        stats.CommentLines++;
                    }
                }
            }
        }
    }

    private bool ContainsNonLiteralComment(string line)
    {
        // Check if the line contains "//" outside of string literals
        bool inStringLiteral = false;
        for (int i = 0; i < line.Length; i++)
        {
            if (line[i] == '"')
            {
                inStringLiteral = !inStringLiteral;
            }
            else if (!inStringLiteral && line.Substring(i).StartsWith("//"))
            {
                return true;
            }
        }
        return false;
    }


    public class LineStats
    {
        public int SumLines { get; set; } = 0;
        public int CodeLines { get; set; } = 0;
        public int BlankLines { get; set; } = 0;
        public int CommentLines { get; set; } = 0;
    }
}
