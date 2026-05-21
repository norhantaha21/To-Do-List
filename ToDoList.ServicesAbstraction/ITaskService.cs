using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Shared;

namespace ToDoList.ServicesAbstraction
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskDto>> GetAllTasksAsync(bool? isCompleted, int page, int pageSize);

        Task<TaskDto?> GetTaskByIdAsync(int id);

        Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto);

        Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);

        Task<TaskDto?> ToggleTaskStatusAsync(int id);
        Task<bool> DeleteTaskAsync(int id);

    }
}
