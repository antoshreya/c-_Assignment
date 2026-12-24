using System.Text.Json.Serialization;
using CourseRosterApp.Models;

namespace CourseRosterApp.Serialization
{
    [JsonSourceGenerationOptions(WriteIndented = true)]
    [JsonSerializable(typeof(List<Learner>))]
    public partial class RosterJsonContext : JsonSerializerContext
    {
    }
}