public static partial class LE12 {
	private static void Part1(IEnumerable<VideoGame> stock)
	{
		stock.OrderBy(s => s.Year)
			.ToList()
			.ForEach(Console.WriteLine);
	}

	private static void Part2(IEnumerable<VideoGame> stock) 
	{
		// TODO: Print only the names of all games cheaper than $20.00, sorted alphabetically
		stock.Where(s => s.Price < 20)
			.OrderBy(s => s.Title)
			.Select(s => s.Title)
            .ToList()
			.ForEach(Console.WriteLine);
	}

	private static void Part3(IEnumerable<VideoGame> stock)
	{
		stock.OrderByDescending(s => s.Price)
			.Take(5)
			.ToList()
			.ForEach(Console.WriteLine);
	}

	private static void Part4(IEnumerable<VideoGame> stock)
	{
		Console.WriteLine(stock.Count(s => s.Rating == Rating.T));
	}

	private static void Part5(IEnumerable<VideoGame> stock) {
		Console.WriteLine(stock
			.Where(s => s.Rating == Rating.M)
			.OrderBy(s => s.Price)
			.FirstOrDefault().Title);
	}

	private static void Part6(IEnumerable<VideoGame> stock) {
		stock.OrderByDescending(s => s.Year)
			.Select(s => s.Year)
			.Distinct()
			.ToList()
			.ForEach(Console.WriteLine);
	}
}

#region DO NOT MODIFY
public static partial class LE12 {
	public static void Main() {
		List<VideoGame> stock = new List<VideoGame>() {
			new VideoGame("Age of Empires II: The Age of Kings", 1999, 19.99, Rating.T),
			new VideoGame("RollerCoaster Tycoon", 1999, 19.99, Rating.E),
			new VideoGame("The Sims", 2000, 19.99, Rating.T),
			new VideoGame("Sid Meier's Civilization V", 2010, 29.99, Rating.T),
			new VideoGame("Fallout: New Vegas", 2010, 19.99, Rating.M),
			new VideoGame("Battlefield 1", 2016, 59.99, Rating.M),
			new VideoGame("Final Fantasy Tactics Advance", 2003, 49.99, Rating.T),
			new VideoGame("Persona 5: Royal", 2020, 59.99, Rating.M),
			new VideoGame("Halo: Reach", 2010, 19.99, Rating.M),
			new VideoGame("Pokémon Emerald", 2005, 29.99, Rating.E),
			new VideoGame("Call of Duty 4: Modern Warfare", 2007, 19.99, Rating.M),
			new VideoGame("Control", 2019, 9.99, Rating.M),
			new VideoGame("007: Nightfire", 2002, 4.99, Rating.T),
			new VideoGame("Star Wars: Knights of the Old Republic", 2003, 9.99, Rating.T),
			new VideoGame("Cubivore: Survival of the Fittest", 2002, 399.99, Rating.E),
		};

		Console.WriteLine("Games (Oldest -> Newest):");
		Part1(stock);

		Console.WriteLine("\nNames of Games Cheaper than $20.00:");
		Part2(stock);

		Console.WriteLine("\nTop 5 Most Expensive Games:");
		Part3(stock);

		Console.WriteLine("\nNumber of T Rated Games:");
		Part4(stock);

		Console.WriteLine("\nThe Name of the Cheapest M Rated Game:");
		Part5(stock);

		Console.WriteLine("\nAll Years in Database (Most Recent -> Oldest):");
		Part6(stock);
	}
}

public sealed class VideoGame {
	private string title;
	private int year;
	private double price;

	public VideoGame(string title, int year, double price, Rating rating) {
		Title = title;
		Year = year;
		Price = price;
		Rating = rating;
	}

	public override string ToString() {
		return $"{title} ({year}) - {price:C} - ESRB {Rating}";
	}

	public string Title {
		get => title;
		set {
			if (string.IsNullOrWhiteSpace(value)) {
				throw new ArgumentException(nameof(Title));
			}
			title = value;
		}
	}

	public int Year {
		get => year;
		set {
			if (value < 1980 || value > DateTime.Now.Year) {
				throw new ArgumentOutOfRangeException(nameof(Year));
			}
			year = value;
		}
	}

	public double Price {
		get => price;
		set {
			if (value < 0 || value > 1000) {
				throw new ArgumentOutOfRangeException(nameof(Price));
			}
			price = value;
		}
	}

	public Rating Rating { get; set; }
}

public enum Rating : byte {
	E, E10, T, M, AO
}
#endregion