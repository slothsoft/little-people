using System.Text;

namespace LP;

public class NameGenerator
{
    public const char PatternStartConsonants = 'S';
    public const char PatternVocals = 'V';
    public const char PatternEndConsonants = 'E';

    private static readonly string[] BirbPatterns = ["SVEv", "SVEEv"];
    private static readonly string[] SnailPatterns = ["SVE", "SVEE", "SVEe"];
    private static readonly string[] FishiPatterns = ["VSvE", "VEEve", "VSE", "VSS", "VEE"];
    
    // Vacals:      AEIOU (Y)
    // Consonants:  BCDFGHJKLMNPQRSTUVWXZ
    // never at the end: W, maybe B?
    
    public static NameGenerator BirbInstance = new()
    {
        Patterns = BirbPatterns,
        Vocals =  "aeiiiuyy",
        StartConsonants = "pppbmfttknw",
        EndConsonants = "pmftkn",
        SpecialPatterns = ["S-VEv", "S-VEEv"],
        SpecialPatternProbability = 0.1f,
    };
    public static NameGenerator SnailInstance = new()
    {
        Patterns = SnailPatterns,
        Vocals =  "aaaeeiou",
        StartConsonants = "kpmfmmmlwtb",
        EndConsonants = "kpmfmmmlt",
    };

    public static NameGenerator FishiInstance = new()
    {
        Patterns = FishiPatterns,
        Vocals = "aeioouu",
        StartConsonants = "lllnmsfpkbb",
        EndConsonants = "lnmsfpkb",
        SpecialPatterns = ["V'Ev", "V'SEv"],
        SpecialPatternProbability = 0.1f,
    };

    private static readonly Random DefaultRandom = new();
    
    public string StartConsonants { get; init; } = "pbmnlwtkf";  
    public string Vocals { get; init; } = "aeiouy";
    public string EndConsonants { get; init; } = "mnlpkfs";
    public string[] Patterns { get; init; } = BirbPatterns.Concat(SnailPatterns).Concat(FishiPatterns).ToArray();
    public string[] SpecialPatterns { get; init; } = [];
    public float SpecialPatternProbability { get; init; } = 0;

    private Dictionary<char, char[]>? _patternCharToAvailable;
    private IDictionary<char, char[]> PatternCharToAvailable
    {
        get
        {
            _patternCharToAvailable ??= new Dictionary<char, char[]>
            {
                { PatternStartConsonants, StartConsonants.ToCharArray() },
                { PatternVocals, Vocals.ToCharArray() },
                { PatternEndConsonants, EndConsonants.ToCharArray() },
            };
            return _patternCharToAvailable;
        }
    }

    public string GenerateName() => GenerateName(DefaultRandom);
    
    public string GenerateName(string guid) => GenerateName(new Random(guid.GetHashCode()));
    
    private string GenerateName(Random random)
    {
        var patterns = FetchPatterns(random);
        var pattern = random.RandomElement(patterns);
        
        var resultChars = new Dictionary<char, char>();
        var result = new StringBuilder();
        var nextCharIsUpper = true;
        
        foreach (var patternChar in pattern)
        {
            if (!resultChars.TryGetValue(patternChar, out var resultChar))
            {
                if (PatternCharToAvailable.TryGetValue(char.ToUpper(patternChar), out var available))
                {
                    resultChar = random.RandomElement(available);
                    resultChars.Add(patternChar, resultChar);
                }
                else
                {
                    result.Append(patternChar);
                    nextCharIsUpper = true;
                    continue;
                }
            }
            result.Append(nextCharIsUpper ? char.ToUpper(resultChar) : resultChar);
            nextCharIsUpper = false;
        }
        return result.ToString();
    }

    private string[] FetchPatterns(Random random)
    {
        if (SpecialPatterns.Length == 0)
            return Patterns;

        if (random.NextDouble() < SpecialPatternProbability) 
            return SpecialPatterns;

        return Patterns;
    }
}