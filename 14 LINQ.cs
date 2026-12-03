namespace COMPSCI221
{
    public static partial class _14_LINQ //Massive amount of extension methods for IEnumerable
    {
        private static void Main()
        {
            IEnumerable<Album> albums = LoadAlbumsFromFile("Rolling-Stone-Top-500-Albums.csv");

            // Print all artists represented in the list without duplicates
            Console.WriteLine("All Artists:");

            albums.Select(a => a.Artist) //(Have => Want), Does not change original
                .Distinct() //No duplicate <strings>
                .ToList() //Iterate and put result into a list
                .ForEach(Console.WriteLine); //Print out every unique artist

            // Print all albums released in the 1970s
            Console.WriteLine("\nAlbums Released in the 1970s:");

            albums.Where(a => a.Year >= 1970 && a.Year < 1980) //returns albums that fit predicate, still does not change original
                .ToList()
                .ForEach(Console.WriteLine);

            // Print the top 10 albums in the rock genre
            Console.WriteLine("\nTop 10 Albums in the Rock Genre");

            albums.Where(a => a.Genre == Genre.Rock) //return albums of genre rock
                .OrderBy(a => a.Rank) //order by the album ranks ascending
                .Take(10) //take the first 10 albums in that order
                .ToList()
                .ForEach(Console.WriteLine);

            // Print the number of albums released by The Beatles
            Console.WriteLine("\nNumber of Albums by The Beatles");

            //.Count() - returns how many elements satisfy the condition in predicate form
            Console.WriteLine(albums.Count(a => a.Artist == "The Beatles"));

            // Print the average release year of all albums in the rock genre
            Console.WriteLine("\nAverage release year of albums in the Rock genre: ");

            Console.WriteLine(albums.Where(a => a.Genre == Genre.Rock)
                .Average(a => a.Year)); //return average of rock genre albums by year

            // Print the longest album title
            Console.WriteLine("\nLongest album title:");

            //returns maximum value according to specified key selector
            Console.WriteLine(albums.MaxBy(a => a.Title.Length).Title);

            // Print the shortest album title
            Console.WriteLine("\nShortest album title:");

            //returns minimum value according to specified key selector
            Console.WriteLine(albums.MinBy(a => a.Title.Length).Title);

            // Print the 5 most recent rock albums with the word 'love' in the title, sorted by rank
            Console.WriteLine("\n5 most recent rock albums with the word 'Love' in the title sorted by rank: ");

            albums.Where(a => a.Genre == Genre.Rock && a.Title.Contains("Love")) //filter all albums with rock and "Love"
                .OrderByDescending(a => a.Year) //sort by year recent
                .Take(5) //take 5 most recent
                .OrderBy(a => a.Rank) //order those by rank
                .ToList()
                .ForEach(Console.WriteLine);

            // Print all albums sorted by artist and then by release year
            Console.WriteLine("\nAlbums sorted by artist then year:");

            albums.OrderBy(a => a.Artist)
                .ThenBy(a => a.Year) //subsequent ordering of elements
                .ToList()
                .ForEach(Console.WriteLine);
        }

        private static IEnumerable<Album> LoadAlbumsFromFile(string v)
        {
            throw new NotImplementedException();
        }
    }
    #region UNRELATED TO LECTURE CONTENT
    public static partial class LINQ
    {
        // This method loads the albums from the file and returns them as a list.
        // Its implementation is not important for this example and is best treated as a black box.
    public static IEnumerable<Album> LoadAlbumsFromFile(string path)
        {
            List<Album> albums = new List<Album>();
            using StreamReader reader = new StreamReader(path);
            reader.ReadLine();
            while (!reader.EndOfStream)
            {
                string[] cols = reader.ReadLine().Split(',');
                int rank = int.Parse(cols[0]);
                int year = int.Parse(cols[1]);
                string title = cols[2];
                string artist = cols[3];
                Genre genre = Enum.Parse<Genre>(cols[4]);
                albums.Add(new Album(title, artist, rank, year, genre));
            }
            return albums;
        }
    }
    public sealed class Album
    {
        private string title;
        private string artist;
        private int rank;
        private int year;
        public Album(string title, string artist, int rank, int year, Genre
        genre)
        {
            Title = title;
            Artist = artist;
            Rank = rank;
            Year = year;
            Genre = genre;
        }
        public override string ToString()
        {
            return $"#{Rank:000}: {Title} by {Artist} ({Year}) [{Genre}]";
        }
        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(Title), "Title cannot be null or empty");
                }
                title = value;
            }
        }
        public string Artist
        {
            get => artist;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException(nameof(Artist),
                    "Artist cannot be null or empty");
                }
                artist = value;
            }
        }
        public int Rank
        {
            get => rank;
            set
            {
                if (value < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(Rank),
                    "Rank must be a positive integer greater than 1");
                }
                rank = value;
            }
        }
        public int Year
        {
            get => year;
            set
            {
                if (value < 1900 || value > DateTime.Now.Year + 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(Year),
                    $"Year must be between 1900 and {DateTime.Now.Year + 1}");
                }
                year = value;
            }
        }
        public Genre Genre
        {
            get;
            set;
        }
    }
    public enum Genre : byte
    {
        Blues,
        Classical,
        Electronic,
        Folk,
        Funk,
        HipHop,
        Jazz,
        Latin,
        Pop,
        Reggae,
        Rock,
    }
    #endregion
}