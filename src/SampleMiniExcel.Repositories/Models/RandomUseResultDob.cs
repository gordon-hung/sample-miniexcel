using System.Text.Json.Serialization;

namespace SampleMiniExcel.Repositories.Models;

public record RandomUseResultDob
{
	[JsonPropertyName("date")]
	public DateTimeOffset Date { get; set; }
	[JsonPropertyName("age")]
	public int Age { get; set; }
}
