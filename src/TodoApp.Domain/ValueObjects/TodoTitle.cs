namespace TodoApp.Domain.ValueObjects
{
    public class TodoTitle
    {
        public string Value { get; }

        public TodoTitle(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Title can not be empty or whitespace.");
            }
            if (value.Length > 100)
            {
                throw new ArgumentException("Title can not be longer than 100 characters.");
            }

            Value = value;
        }

        public override string ToString()
        {
            return Value;
        }

        public override bool Equals(object? obj)
        {
            if (obj is TodoTitle other)
            {
                return this.Value == other.Value;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }
    }
}