using SF6FrameApp1.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class MoveDataRepository
{
    public static List<MoveData>? AllMoves { get; private set; }
    static MoveDataRepository()
    {
        var jsonText = File.ReadAllText("Data/moves.json");
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        AllMoves = JsonSerializer.Deserialize<List<MoveData>>(jsonText, options);
    }
}