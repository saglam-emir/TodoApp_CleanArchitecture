

namespace TodoApp.Contracts.Interfaces;
    public interface IAppRepo<T> where T : class
    {
        Task<T> GetByIdAsync(Guid id); // ? login(User user) {_repo.GetById(user.Id)} kullanımı gerçekleşebilir
        Task<IEnumerable<T>> GetAllAsync(); // user list
        Task AddAsync(T entity); // register / signup
        Task UpdateAsync(T entity); // update user
        Task DeleteAsync(Guid id); // remove user 
    }

