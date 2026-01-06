using TournamentAPI.Models;

namespace TournamentAPI.GraphQL;

public class Mutation
{
    public User Register(string firstName, string lastName, string email, string password)
    {
        return new User
        {
            Id = 1,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Password = password
        };
    }

    public string Login(string email, string password)
    {
        if (email == "jan@kowalski.pl" && password == "bezpiecznehaslo")
        {
            return "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkphbiJ9";
        }
        return "Błąd logowania: nieprawidłowe dane.";
    }

    public string AddParticipant(int tournamentId, int userId)
    {
        return $"Użytkownik o ID {userId} został dodany do turnieju {tournamentId}.";
    }

    public string Start(int tournamentId)
    {
        return $"Turniej {tournamentId} został rozpoczęty! Generowanie drabinki...";
    }

    public string Finish(int tournamentId)
    {
        return $"Turniej {tournamentId} został oficjalnie zakończony.";
    }

    public string GenerateBracket(int tournamentId)
    {
        return $"Wygenerowano nową drabinkę dla turnieju {tournamentId}.";
    }

    public List<Match> GetMatchesForRound(int round)
    {
        return new List<Match>();
    }

    public string Play(int matchId, int winnerId)
    {
        return $"Mecz {matchId} rozegrany. Zwycięzca: gracz o ID {winnerId}.";
    }
}