using System.ComponentModel.DataAnnotations;

namespace Movies.Contracts;

public record CreateMovieRequest(
    [property: Required(AllowEmptyStrings = false)] string Title,
    int ReleaseYear,
    [property: Required(AllowEmptyStrings = false)] string Genre
) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var maxYear = DateTime.UtcNow.Year + 1;
        if (ReleaseYear < 1888 || ReleaseYear > maxYear)
        {
            yield return new ValidationResult(
                $"ReleaseYear must be between 1888 and {maxYear}.",
                [nameof(ReleaseYear)]);
        }
    }
}
