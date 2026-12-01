using System.ComponentModel.DataAnnotations;

public class TeamMember
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public DateTime BirthDate { get; set; }

    [Required]
    public string CollegeProgram { get; set; } = string.Empty;

    [Required]
    public string YearInProgram { get; set; } = string.Empty;
}
public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Author { get; set; } = string.Empty;

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Required]
    public string PublishedYear { get; set; } = string.Empty;
}

public class Song
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Artist { get; set; } = string.Empty;

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Required]
    public string Album { get; set; } = string.Empty;
}

public class FavoriteBreakfast
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string MainIngredient { get; set; } = string.Empty;

    [Required]
    public string Rating { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
}


