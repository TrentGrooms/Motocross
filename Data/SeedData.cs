using MotocrossHistory.Data.Models;

namespace MotocrossHistory.Data;

public static class SeedData
{
    public static void Initialize(MotoContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Riders.Any())
        {
            context.Riders.AddRange(
                new Rider { Name="Ricky Carmichael", Nationality="USA", BirthYear=1979, Wins250=7, Wins450=48, ChampionshipsCount=10, Bio="Widely known as the GOAT of motocross." },
                new Rider { Name="James Stewart", Nationality="USA", BirthYear=1985, Wins250=7, Wins450=28, ChampionshipsCount=3, Bio="Innovator of the scrub, one of the fastest riders ever." },
                new Rider { Name="Ryan Villopoto", Nationality="USA", BirthYear=1988, Wins250=12, Wins450=23, ChampionshipsCount=4, Bio="Dominant rider with multiple championships." },
                new Rider { Name="Ryan Dungey", Nationality="USA", BirthYear=1989, Wins250=1, Wins450=34, ChampionshipsCount=4, Bio="Known for consistency, championships in both classes." },
                new Rider { Name="Eli Tomac", Nationality="USA", BirthYear=1992, Wins250=15, Wins450=35, ChampionshipsCount=4, Bio="Modern powerhouse with dominant outdoor seasons." },
                new Rider { Name="Ken Roczen", Nationality="Germany", BirthYear=1994, Wins250=12, Wins450=20, ChampionshipsCount=2, Bio="World champion and AMA outdoor champion." },
                new Rider { Name="Jett Lawrence", Nationality="Australia", BirthYear=2003, Wins250=14, Wins450=24, ChampionshipsCount=4, Bio="Only 22 years old and is already on his way to becoming a great." }
            );
        }

        if (!context.Championships.Any())
        {
            context.Championships.AddRange(
                new Championship { SeasonYear = 1994, Class = "250(2-stroke)", Champion = "Mike LaRoco", Notes = "Kawasaki" },
                new Championship { SeasonYear = 1994, Class = "125(2-stroke)", Champion = "Doug Henry", Notes = "Honda" },

                new Championship { SeasonYear = 1995, Class = "250(2-stroke)", Champion = "Jeremy McGrath", Notes = "Honda" },
                new Championship { SeasonYear = 1995, Class = "125(2-stroke)", Champion = "Steve Larmson", Notes = "Honda" },

                new Championship { SeasonYear = 1996, Class = "250(2-stroke)", Champion = "Jeff Emig", Notes = "Kawasaki" }, 
                new Championship { SeasonYear = 1996, Class = "125(2-stroke)", Champion = "Steve Larmson", Notes = "Honda" },

                new Championship { SeasonYear = 1997, Class = "250(2-stroke)", Champion = "Jeff Emig", Notes = "Kawasaki" },
                new Championship { SeasonYear = 1997, Class = "125(2-stroke)", Champion = "Ricky Carmichael", Notes = "Kawasaki" },

                new Championship { SeasonYear = 1998, Class = "250(2-stroke)", Champion = "Doug Henry", Notes = "Yamaha" },
                new Championship { SeasonYear = 1998, Class = "125(2-stroke)", Champion = "Ricky Carmichael", Notes = "Kawasaki" },

                new Championship { SeasonYear = 1999, Class = "250(2-stroke)", Champion = "Greg Albertyn", Notes = "Suzuki" }, 
                new Championship { SeasonYear = 1999, Class = "125(2-stroke)", Champion = "Ricky Carmichael", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2000, Class = "450", Champion = "Ricky Carmichael", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2000, Class = "125(2-stroke)", Champion = "Travis Pastrana", Notes = "Suzuki" },

                new Championship { SeasonYear = 2001, Class = "450", Champion = "Ricky Carmichael", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2001, Class = "125(2-stroke)", Champion = "Grant Langston", Notes = "KTM" },

                new Championship { SeasonYear = 2002, Class = "450", Champion = "Ricky Carmichael", Notes = "Honda" }, 
                new Championship { SeasonYear = 2002, Class = "125(2-stroke)", Champion = "James Stewart Jr.", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2003, Class = "450", Champion = "Ricky Carmichael", Notes = "Honda" },
                new Championship { SeasonYear = 2003, Class = "125(2-stroke)", Champion = "Grant Langston", Notes = "KTM" },

                new Championship { SeasonYear = 2004, Class = "450", Champion = "Ricky Carmichael", Notes = "Honda" },
                new Championship { SeasonYear = 2004, Class = "125(2-stroke)", Champion = "James Stewart Jr.", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2005, Class = "450", Champion = "Ricky Carmichael", Notes = "Suzuki" },
                new Championship { SeasonYear = 2005, Class = "125(2-stroke)", Champion = "Ivan Tedesco", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2006, Class = "450", Champion = "Ricky Carmichael", Notes = "Suzuki" },
                new Championship { SeasonYear = 2006, Class = "250(4-stroke)", Champion = "Ryan Villopoto", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2007, Class = "450", Champion = "Grant Langston", Notes = "Yamaha" },
                new Championship { SeasonYear = 2007, Class = "250(4-stroke)", Champion = "Ryan Villopoto", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2008, Class = "450", Champion = "James Stewart Jr.", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2008, Class = "250(4-stroke)", Champion = "Ryan Villopoto", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2009, Class = "450", Champion = "Chad Reed", Notes = "Suzuki" },
                new Championship { SeasonYear = 2009, Class = "250(4-stroke)", Champion = "Ryan Dungey", Notes = "Suzuki" },

                new Championship { SeasonYear = 2010, Class = "450", Champion = "Ryan Dungey", Notes = "Suzuki" },
                new Championship { SeasonYear = 2010, Class = "250(4-stroke)", Champion = "Trey Canard", Notes = "Honda" },

                new Championship { SeasonYear = 2011, Class = "450", Champion = "Ryan Villopoto", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2011, Class = "250(4-stroke)", Champion = "Dean Wilson", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2012, Class = "450", Champion = "Ryan Dungey", Notes = "KTM" },
                new Championship { SeasonYear = 2012, Class = "250(4-stroke)", Champion = "Blake Baggett", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2013, Class = "450", Champion = "Ryan Villopoto", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2013, Class = "250(4-stroke)", Champion = "Eli Tomac", Notes = "Honda" },

                new Championship { SeasonYear = 2014, Class = "450", Champion = "Ken Roczen", Notes = "KTM" },
                new Championship { SeasonYear = 2014, Class = "250(4-stroke)", Champion = "Jeremy Martin", Notes = "Yamaha" },

                new Championship { SeasonYear = 2015, Class = "450", Champion = "Ryan Dungey", Notes = "KTM" },
                new Championship { SeasonYear = 2015, Class = "250(4-stroke)", Champion = "Jeremy Martin", Notes = "Yamaha" },

                new Championship { SeasonYear = 2016, Class = "450", Champion = "Ken Roczen", Notes = "Suzuki" },
                new Championship { SeasonYear = 2016, Class = "250(4-stroke)", Champion = "Cooper Webb", Notes = "Yamaha" },

                new Championship { SeasonYear = 2017, Class = "450", Champion = "Eli Tomac", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2017, Class = "250(4-stroke)", Champion = "Zach Osborne", Notes = "Husqvarna" },

                new Championship { SeasonYear = 2018, Class = "450", Champion = "Eli Tomac", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2018, Class = "250(4-stroke)", Champion = "Aaron Plessinger", Notes = "Yamaha" },

                new Championship { SeasonYear = 2019, Class = "450", Champion = "Eli Tomac", Notes = "Kawasaki" },
                new Championship { SeasonYear = 2019, Class = "250(4-stroke)", Champion = "Adam Cianciarulo", Notes = "Kawasaki" },

                new Championship { SeasonYear = 2020, Class = "450", Champion = "Zach Osborne", Notes = "Husqvarna" },
                new Championship { SeasonYear = 2020, Class = "250(4-stroke)", Champion = "Dylan Ferrandis", Notes = "Yamaha" },

                new Championship { SeasonYear = 2021, Class = "450", Champion = "Dylan Ferrandis", Notes = "Yamaha" },
                new Championship { SeasonYear = 2021, Class = "250(4-stroke)", Champion = "Jett Lawrence", Notes = "Honda" },

                new Championship { SeasonYear = 2022, Class = "450", Champion = "Eli Tomac", Notes = "Yamaha" },
                new Championship { SeasonYear = 2022, Class = "250(4-stroke)", Champion = "Jett Lawrence", Notes = "Honda" },

                new Championship { SeasonYear = 2023, Class = "450", Champion = "Jett Lawrence", Notes = "Honda" },
                new Championship { SeasonYear = 2023, Class = "250(4-stroke)", Champion = "Hunter Lawrence", Notes = "Honda" },

                new Championship { SeasonYear = 2024, Class = "450", Champion = "Chase Sexton", Notes = "KTM" },
                new Championship { SeasonYear = 2024, Class = "250(4-stroke)", Champion = "Haiden Deegan", Notes = "Yamaha" },

                new Championship { SeasonYear = 2025, Class = "450", Champion = "Jett Lawrence", Notes = "Honda" },
                new Championship { SeasonYear = 2025, Class = "250(4-stroke)", Champion = "Haiden Deegan", Notes = "Yamaha" }

                
            );
        }

        context.SaveChanges();
    }
}
