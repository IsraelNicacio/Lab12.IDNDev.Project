using System.Text.RegularExpressions;

namespace Lab12.IDNDev.Core.DomainObjects;

public class ValidationEntity
{
    private readonly List<string> _errors = new();
    public IReadOnlyCollection<string> Errors => _errors.AsReadOnly();
    public bool IsValid => _errors.Any();

    public ValidationEntity NotNullOrEmpty(string? value, string message)
    {
        if(string.IsNullOrEmpty(value))
            _errors.Add(message);

        return this;
    }

    public ValidationEntity HasMinLen(string? value, int min, string message)
    {
        if((value ?? string.Empty).Trim().Length < min)
            _errors.Add(message);

        return this;
    }

    public ValidationEntity HasMaxLen(string? value, int max, string message)
    {
        if((value ?? string.Empty).Trim().Length > max)
            _errors.Add(message);

        return this;
    }

    public ValidationEntity IsEmail(string? value, string message)
    {
        if(string.IsNullOrEmpty(value))
        {
            _errors.Add(message);
            return this;
        }

        var pattern = "^[^\\s@]+@[^\\s@]+\\.[^\\s@]+$";
        if (!Regex.IsMatch(value, pattern))
            _errors.Add(message);

        return this;
    }

    public ValidationEntity AreEquals(string? a, string? b, string message)
    {
        if (object.Equals(a, b))
            _errors.Add(message);

        return this;
    }

    public ValidationEntity GratedOrEqualsThan(decimal value, decimal comparer, string message)
    {
        if(value < comparer)
            _errors.Add(message);

        return this;
    }

    public ValidationEntity IsBetween(int value, int min, int max, string message)
    {
        if(value < min || value > max)
            _errors.Add(message);

        return this;
    }

    public ValidationEntity Matches(string? value, string pattern, string message)
    {
        if(string.IsNullOrEmpty(value) || !Regex.IsMatch(value, pattern))
            _errors.Add(message);

        return this;
    }

    public void ThrowIfInvalid()
    {
        if (_errors.Count > 0)
            throw new InvalidOperationException(string.Join("; ", _errors));
    }
}