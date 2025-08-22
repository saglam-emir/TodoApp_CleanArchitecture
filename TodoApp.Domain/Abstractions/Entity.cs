
namespace TodoApp.Domain.Abstractions;

    public abstract class Entity
    {
        // abstractın kullanımı doğru mu ? 
        public Guid Id { get; protected set; }

        protected Entity()
        {
            Id = Guid.CreateVersion7();
        }
    }

