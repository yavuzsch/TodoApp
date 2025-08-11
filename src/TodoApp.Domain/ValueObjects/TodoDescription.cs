namespace TodoApp.Domain.ValueObjects
{
    public class TodoDescription
    {
        public string? Value { get; }

        public TodoDescription(string? value)
        {
            if (value != null && value.Length > 500)
            {
                throw new ArgumentException("Description can not be longer than 500 characters.");
            }

            Value = value;
        }

        public override string ToString()
        {
            return Value ?? string.Empty;
        }

        public override bool Equals(object? obj)
        {
            if (obj is TodoDescription other)
            {
                return this.Value == other.Value;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Value?.GetHashCode() ?? 0;
        }
    }
}