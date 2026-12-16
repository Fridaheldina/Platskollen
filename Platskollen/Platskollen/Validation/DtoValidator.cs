using System.ComponentModel.DataAnnotations;
using Platskollen;
public static class DtoValidator
{
    public static Dictionary<string, string[]> Validate<T>(T dto)
    {
        var errors = new Dictionary<string, List<string>>();
        var properties = typeof(T).GetProperties();

        foreach (var property in properties)
        {
            var context = new ValidationContext(dto!)
            {
                MemberName = property.Name
            };

            var results = new List<ValidationResult>();
            var value = property.GetValue(dto);

            Validator.TryValidateProperty(value, context, results);

            // Kontrollerar att kategorin finns i den tillåtna listan.
            if (property.Name == "Category" &&
            value is string category &&
            !string.IsNullOrWhiteSpace(category) &&
            !PlaceCategories.Allowed.Contains(category))
            {
                results.Add(new ValidationResult(
                    "Välj en giltig kategori!",
                    [property.Name]));
            }

            if (results.Count > 0)
            {
                errors[property.Name] = results
                    .Select(result => result.ErrorMessage!)
                    .ToList();
            }
        }

        return errors.ToDictionary(
            entry => entry.Key,
            entry => entry.Value.ToArray());
    }
}
