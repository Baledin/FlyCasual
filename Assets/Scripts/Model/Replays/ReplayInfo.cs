using Editions;
using GameCommands;
using Players;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

/// <summary>
/// Description of a saved replay, helps to find the needed one in the list
/// </summary>
public class ReplayInfo
{
    // All players plan in the same subphase, so each round has its own ID
    private static readonly Regex PlanningOfRound = new Regex("\"subphase\":\"SubPhases\\.PlanningSubPhase\",\"subphaseId\":(\\d+)");

    // Squads of both players must fit into the window
    private const int MAX_SQUAD_LENGTH = 450;
    private static readonly Regex Upgrades = new Regex(@" \+ .*?(?= \| |$)");

    public string Path { get; }
    public string Name => System.IO.Path.GetFileNameWithoutExtension(Path);
    /// <summary> Two lines: the game and its players </summary>
    public string Summary { get; }
    /// <summary> Squads of both players </summary>
    public string Details { get; }

    public ReplayInfo(string path)
    {
        Path = path;

        try
        {
            string[] lines = File.ReadAllLines(path);

            // The header is absent in replays of older versions
            JSONObject header = new JSONObject(lines[0])["header"];
            List<JSONObject> players = lines
                .Where(n => n.Contains($"\"command\":\"{GameCommandTypes.SquadsSync}\""))
                .Select(n => new JSONObject(n)["parameters"])
                .OrderBy(n => n["player"].str)
                .ToList();
            int rounds = lines.Select(n => PlanningOfRound.Match(n)).Where(n => n.Success).Select(n => n.Groups[1].Value).Distinct().Count();

            string format = header != null ? header["format"].str : players[0]["list"]["ruleset"].str;
            string roundsText = rounds switch { 0 => "setup only", 1 => "1 round", _ => $"{rounds} rounds" };
            Summary = $"{Name}   {roundsText}, {format}\n{string.Join("  vs  ", players.Select(GetPlayer))}";
            Details = string.Join("\n", players.Select(GetSquad)) + (header != null ? "\n" + GetOrigin(header) : "");
        }
        catch (Exception)
        {
            // Files can be added or changed by the player
            Summary = $"{Name}\n(cannot be read)";
            Details = "";
        }
    }

    private static string GetPlayer(JSONObject player)
    {
        JSONObject squad = player["list"];
        return $"{GetPlayerName(player)} ({GetFaction(squad)}, {squad["points"].n:0})";
    }

    private static string GetPlayerName(JSONObject player)
    {
        // AI has the nickname of the human player
        if (typeof(GenericAiPlayer).IsAssignableFrom(Type.GetType(player["type"].str))) return "AI";

        return player["list"]["PlayerInfo"]?["NickName"]?.str ?? player["player"].str;
    }

    private static string GetFaction(JSONObject squad)
    {
        Faction faction = Edition.Current.XwsToFaction(squad["faction"].str);
        return faction == Faction.FirstOrder ? "First Order" : faction.ToString();
    }

    private static string GetSquad(JSONObject player)
    {
        string squad = player["list"]["description"]?.str ?? "";
        if (squad.Length > MAX_SQUAD_LENGTH) squad = Upgrades.Replace(squad, "") + " (upgrades are not shown)";
        return $"{GetPlayerName(player)}: {squad}";
    }

    private static string GetOrigin(JSONObject header)
    {
        string started = DateTime.TryParse(header["started"]?.str, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time) ? time.ToString("g") : "unknown time";
        return $"Started {started}, version {header["version"].str}, {header["os"].str}";
    }
}
