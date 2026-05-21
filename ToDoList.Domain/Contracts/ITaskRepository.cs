using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Domain.Entities;

namespace ToDoList.Domain.Contracts
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TodoTask>> GetAllAsync(bool? isCompleted, int page, int pageSize);
        Task<TodoTask?> GetByIdAsync(int id);
        Task AddAsync(TodoTask task);
        void Update(TodoTask task);
        void Delete(TodoTask task);
        Task<bool> SaveChangesAsync();
    }
}
