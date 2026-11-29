namespace ass4;

internal class Program
{
    static void Main(string[] args)
    {
        book b = new book();
        //q1
        // Console.WriteLine(b.password); //مش هينفع عشان هي praivet
        //q2
        Console.WriteLine(b.copiesinstock);//5 عشان internal بيتشاف جوه المشروع
        //q3
        b.title = "c#";
        Console.WriteLine(b.title);
        //q4
        b.bookgenre = genre.science;
        Console.WriteLine(b.bookgenre);
        //q5
        Console.WriteLine((int)genre.fiction);
        Console.WriteLine((int)genre.nofiction);
        Console.WriteLine((int)genre.science);
        //q6
        int g = 1;//nofiction
        Console.WriteLine((genre)g);
        //q7
        genre ge = genre.fiction;
        string s = ge.ToString();
        Console.WriteLine(s);
        //q8
        string genretext = "science";
        genre d = (genre)Enum.Parse(typeof(genre), genretext);
        Console.WriteLine(d);
        //q9
        string genreText = "Mystery";

        if (Enum.TryParse<genre>(genreText, out genre result))
        {
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Unknown genre");
        }
    }
}
