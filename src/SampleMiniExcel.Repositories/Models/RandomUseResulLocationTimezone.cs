using System.Text.Json.Serialization;

namespace SampleMiniExcel.Repositories.Models;

public record RandomUseResulLocationTimezone
{
	[JsonPropertyName("offset")]
	public required string Offset { get; set; }
	[JsonPropertyName("description")]
	public required string Description { get; set; }
}
