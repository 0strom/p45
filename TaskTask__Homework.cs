using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace LazyXmlTasks
{
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }
    }

    public class Article
    {
        public string Title { get; set; }
        public int Chars { get; set; }
        public string Summary { get; set; }
    }

    public class Magazine
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }
        public List<Article> Articles { get; set; } = new List<Article>();
    }

    class Program
    {
        static void SaveXml<T>(string file, T obj)
        {
            var s = new XmlSerializer(typeof(T));
            using var w = new StreamWriter(file);
            s.Serialize(w, obj);
        }

        static T LoadXml<T>(string file)
        {
            var s = new XmlSerializer(typeof(T));
            using var r = new StreamReader(file);
            return (T)s.Deserialize(r);
        }

        static void Main()
        {
            Console.Write("How many fractions: ");
            int n = int.Parse(Console.ReadLine());
            var fracs = new Fraction[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write("Numerator: ");
                int top = int.Parse(Console.ReadLine());
                Console.Write("Denominator: ");
                int bot = int.Parse(Console.ReadLine());
                fracs[i] = new Fraction { Numerator = top, Denominator = bot };
            }

            SaveXml("fracs.xml", fracs);
            var loadedFracs = LoadXml<Fraction[]>("fracs.xml");
            foreach (var f in loadedFracs)
                Console.WriteLine(f.Numerator + "/" + f.Denominator);

            Console.Write("Magazine title: ");
            string mTitle = Console.ReadLine();
            Console.Write("Publisher: ");
            string pub = Console.ReadLine();
            Console.Write("Date (yyyy mm dd): ");
            DateTime dt = DateTime.Parse(Console.ReadLine());
            Console.Write("Pages: ");
            int pages = int.Parse(Console.ReadLine());

            var mag = new Magazine { Title = mTitle, Publisher = pub, ReleaseDate = dt, Pages = pages };
            SaveXml("mag.xml", mag);
            var loadedMag = LoadXml<Magazine>("mag.xml");
            Console.WriteLine(loadedMag.Title + " " + loadedMag.Publisher + " " + loadedMag.ReleaseDate.ToShortDateString() + " " + loadedMag.Pages);

            Console.Write("How many articles for this magazine: ");
            int aCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < aCount; i++)
            {
                Console.Write("Article title: ");
                string aTitle = Console.ReadLine();
                Console.Write("Chars: ");
                int ch = int.Parse(Console.ReadLine());
                Console.Write("Summary: ");
                string sum = Console.ReadLine();
                mag.Articles.Add(new Article { Title = aTitle, Chars = ch, Summary = sum });
            }

            SaveXml("mag_articles.xml", mag);
            var loadedMagArt = LoadXml<Magazine>("mag_articles.xml");
            Console.WriteLine(loadedMagArt.Title + " " + loadedMagArt.Publisher + " " + loadedMagArt.ReleaseDate.ToShortDateString() + " " + loadedMagArt.Pages);
            foreach (var a in loadedMagArt.Articles)
                Console.WriteLine(a.Title + " " + a.Chars + " " + a.Summary);

            Console.Write("How many magazines in array: ");
            int mCount = int.Parse(Console.ReadLine());
            var mags = new Magazine[mCount];

            for (int i = 0; i < mCount; i++)
            {
                Console.Write("Title: ");
                string t = Console.ReadLine();
                Console.Write("Publisher: ");
                string p = Console.ReadLine();
                Console.Write("Date (yyyy mm dd): ");
                DateTime rdt = DateTime.Parse(Console.ReadLine());
                Console.Write("Pages: ");
                int pg = int.Parse(Console.ReadLine());
                mags[i] = new Magazine { Title = t, Publisher = p, ReleaseDate = rdt, Pages = pg };
            }

            SaveXml("mags.xml", mags);
            var loadedMags = LoadXml<Magazine[]>("mags.xml");
            foreach (var m in loadedMags)
                Console.WriteLine(m.Title + " " + m.Publisher + " " + m.ReleaseDate.ToShortDateString() + " " + m.Pages);
        }
    }
}