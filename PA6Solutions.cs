public static partial class PA6 {
	private static void Task1(List<Division> nhl)
	{
        nhl.ForEach(d =>
        {
			Console.WriteLine($"{d.Name} Division");
            d.Members.ForEach(t => Console.WriteLine($"\t{t.Name} {t.City}, {t.Province} ({t.Country}) - Founded {t.YearFounded}"));
        });
    }

	private static void Task2(List<Division> nhl) 
	{
		nhl.SelectMany(d => d.Members)
			.OrderBy(t => t.YearFounded)
			.Take(6)
			.ToList()
			.ForEach(t => Console.WriteLine(t.Name));
	}

	private static void Task3(List<Division> nhl)
	{
		nhl.SelectMany(d => d.Members)
			.Select(p => p.Province)
			.OrderBy(p => p)
			.Distinct()
			.ToList()
			.ForEach(Console.WriteLine);
	}

	private static void Task4(List<Division> nhl)
	{
		Console.WriteLine(nhl.SelectMany(d => d.Members)
			.Count(t => t.Province == "NY"));
	}

	private static void Task5(List<Division> nhl) 
	{
		Console.WriteLine(nhl.SelectMany(d => d.Members)
			.Where(t => t.Country == Country.CAN)
			.MaxBy(t => t.YearFounded)
			.Name);
	}

	private static void Task6(List<Division> nhl) 
	{
		nhl.OrderByDescending(d => d.Members
			.Average(t => DateTime.Now.Year - t.YearFounded))
			.ToList()
			.ForEach(d => Console.WriteLine(d.Name));
	}

	private static void Task7(List<Division> nhl) 
	{
		Console.WriteLine(nhl.MaxBy(d => d.Members
			.Count(t => t.Country == Country.CAN))
			.Name);
	}

	private static void Task8(List<Division> nhl)
	{
		Console.WriteLine(2006 - nhl.SelectMany(d => d.Members)
			.First(t => t.Name == "Carolina Hurricanes")
			.YearFounded);
	}
}