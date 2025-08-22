
namespace TodoApp.Domain.ValueObjects;
    public class Description
    {
        public string Value { get; private set; } = default!;
        private Description() { } // EF Core entegration

        public Description(string value)
        {
            if(value.Length > 500)
            
                throw new ArgumentException("Description cannot exceed 500 characters.");

            Value = value;
        }
        public override string ToString() => Value;

    }

