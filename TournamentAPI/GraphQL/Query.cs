using TournamentAPI.Models;

namespace TournamentAPI.GraphQL;

public class Query
{
    public string Hello() => "API Turniejowe działa!";

    public List<Match> GetMyMatches()
    {
        return new List<Match>
        {
            new Match
            {
                Id = 1,
                Round = 1,
                Player1 = new User { FirstName = "Jan", LastName = "Kowalski", Email = "jan@kowalski.pl" },
                Player2 = new User { FirstName = "Marek", LastName = "Nowak", Email = "marek@nowak.pl" }
            },
            new Match
            {
                Id = 2,
                Round = 2,
                Player1 = new User { FirstName = "Jan", LastName = "Kowalski", Email = "jan@kowalski.pl" },
                Player2 = new User { FirstName = "Anna", LastName = "Zielińska", Email = "anna@zielinska.pl" }
            }
        };
    }
}