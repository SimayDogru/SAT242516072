using System.ComponentModel.DataAnnotations;

namespace ApiServices;

public class ShelfApiInput
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string? Name { get; set; }
}

public sealed class ShelfApiRow : ShelfApiInput
{
    public ShelfApiRow() { }

    public ShelfApiRow(int id, string? name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime CreatedDateTime { get; set; }
}
