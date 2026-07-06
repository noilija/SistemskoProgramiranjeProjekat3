namespace zad36.Services;

using zad36.Extracted;

public static class TeamStatsCalculator
{
    public static List<TeamStats> Calculate(List<MatchResult> matches)
    {
        var stats= new List<TeamStats>();

        foreach (var match in matches)
        {
            if (match.TeamAId == null || match.TeamBId == null || match.WinnerTeamId == null)
            {
                continue;
            }

             var teamA = GetOrCreateTeam(stats, match.TeamAId.Value, match.TeamAName);
             var teamB = GetOrCreateTeam(stats, match.TeamBId.Value, match.TeamBName);    

            if (match.WinnerTeamId == match.TeamAId)
            {
                teamA.Wins++;
                teamB.Losses++;
            }
            else if (match.WinnerTeamId == match.TeamBId)
            {
                teamB.Wins++;
                teamA.Losses++;
            }
            

            foreach (var team in stats)
            {
                var totalMatches = team.Wins + team.Losses;

                if (totalMatches == 0)
                {
                    team.WinRate = 0;
                }
                else
                {
                    team.WinRate = Math.Round((double)team.Wins / totalMatches * 100, 2);
                }
            }




        }
            return stats
            .OrderByDescending(team => team.Wins)
            .ToList();
    }


    private static TeamStats GetOrCreateTeam(
        List<TeamStats> stats,
        int teamId,
        string teamName)
    {
        var postojeciTim=stats.FirstOrDefault(team=>team.TeamId==teamId);

        if(postojeciTim!=null)
        {
            return postojeciTim;
        }

        var noviTeam = new TeamStats
        {
            TeamId = teamId,
            TeamName = teamName
        };

        stats.Add(noviTeam);
        return noviTeam;
    }
}