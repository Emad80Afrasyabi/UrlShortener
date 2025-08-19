using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UrlShortener.TokenRangeService.Data;

public class TokenRange
{
    public int Id { get; set; }
    public string MachineIdentifier { get; set; } = string.Empty;
    public long Start { get; set; }
    public long End { get; set; }
    public DateTimeOffset CreatedOn { get; set; }
}
