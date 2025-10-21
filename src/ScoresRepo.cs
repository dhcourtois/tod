using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TOD
{
    // T033, T034, T035, T036, T038: ScoresRepo - Dual persistence with recovery
    class ScoresRepo
    {
        private readonly string scoresPath;
        private readonly string jsonPath;
        private readonly string txtPath;
        
        public ScoresRepo(string scoresPath)
        {
            this.scoresPath = scoresPath;
            this.jsonPath = Path.Combine(scoresPath, "scores.json");
            this.txtPath = Path.Combine(scoresPath, "scores.txt");
            
            // Ensure directory exists
            Directory.CreateDirectory(scoresPath);
        }
        
        public void AppendScore(ScoreEntry entry)
        {
            // T033: Append to JSON
            AppendToJson(entry);
            
            // T034: Append to TXT
            AppendToTxt(entry);
        }
        
        private void AppendToJson(ScoreEntry entry)
        {
            try
            {
                List<ScoreEntry> scores;
                
                if (File.Exists(jsonPath))
                {
                    try
                    {
                        var json = File.ReadAllText(jsonPath);
                        scores = JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
                    }
                    catch (JsonException)
                    {
                        // T035: Handle JSON corruption - rotate to .bak
                        var bakPath = jsonPath + ".bak";
                        if (File.Exists(bakPath))
                            File.Delete(bakPath);
                        File.Move(jsonPath, bakPath);
                        Console.WriteLine($"Warning: Corrupted scores.json rotated to {bakPath}");
                        scores = new List<ScoreEntry>();
                    }
                }
                else
                {
                    scores = new List<ScoreEntry>();
                }
                
                scores.Add(entry);
                
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(jsonPath, JsonSerializer.Serialize(scores, options));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing JSON: {ex.Message}");
            }
        }
        
        private void AppendToTxt(ScoreEntry entry)
        {
            try
            {
                // T036: Handle TXT locked - warn but continue
                var line = $"{entry.Timestamp} | {entry.Initials} | {entry.Score} | {entry.Difficulty} | L{entry.TrackLevel} | {entry.Car}\n";
                File.AppendAllText(txtPath, line);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Warning: Could not write to scores.txt (file may be locked): {ex.Message}");
                Console.WriteLine("Score saved to JSON only.");
            }
        }
        
        public List<ScoreEntry> GetTopScores(int count = 10)
        {
            try
            {
                if (!File.Exists(jsonPath))
                    return new List<ScoreEntry>();
                
                var json = File.ReadAllText(jsonPath);
                var scores = JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
                
                // T038: Sort by score desc, tie-break by newest timestamp
                return scores
                    .OrderByDescending(s => s.Score)
                    .ThenByDescending(s => s.Timestamp)
                    .Take(count)
                    .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading scores: {ex.Message}");
                return new List<ScoreEntry>();
            }
        }
    }
    
    class ScoreEntry
    {
        public string Timestamp { get; set; }
        public string Initials { get; set; }
        public int Score { get; set; }
        public string Difficulty { get; set; }
        public int TrackLevel { get; set; }
        public string Car { get; set; }
    }
}
