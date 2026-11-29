using System.ComponentModel.DataAnnotations;

public sealed class CreateSubscription : IValidatableObject
{
    [Required]
    [EmailAddress]
    public string? Email { get; init; }

    [Required]
    [AllowedValues("starter", "team")]
    public string? Plan { get; init; }

    [Range(1, 10)]
    public int Seats { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Plan == "starter" && Seats > 3)
        {
            yield return new ValidationResult("The starter plan allows up to three seats.", [nameof(Seats)]);
        }
    }
}
