using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp.Application.Services.Interfaces
{
    public interface IAppService<T> where T : class
    {
        // !!!!!! Unusing file !!!!!!!!!!
        Task<T> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<Guid> CreateAsync(T entity);

    }
}
