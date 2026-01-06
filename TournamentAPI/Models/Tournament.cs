using System;
using System.Collections.Generic;

namespace TournamentAPI.Models;

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public string Status { get; set; } = "Planned"; 

    public List<User> Participants { get; set; } = new();

    public Bracket? Bracket { get; set; }
}