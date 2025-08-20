
namespace TodoApp.Domain.ValueObjects;

    public class Title
    {
        public string Value { get; private set; } = default!;
        private Title() { }

        public Title(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Title cannot be null or empty.");
            }
            if (value.Length > 100)
            {
                throw new ArgumentException("Title cannot exceed 100 characters.");
            }
            Value = value;
        }
        public override string ToString() => Value;
        
    }

