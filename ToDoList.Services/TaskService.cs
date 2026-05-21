using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Domain.Contracts;
using ToDoList.Domain.Entities;
using ToDoList.ServicesAbstraction;
using ToDoList.Shared;

namespace ToDoList.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskDto>> GetAllTasksAsync(bool? isCompleted, int page, int pageSize)
        {
            var tasks = await _taskRepository.GetAllAsync(isCompleted, page, pageSize);

            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                IsCompleted = t.IsCompleted,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            }).ToList();
        }

        public async Task<TaskDto?> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt 
            };
        }

        public async Task<TaskDto?> ToggleTaskStatusAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return null;

            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow; 

            _taskRepository.Update(task);
            await _taskRepository.SaveChangesAsync();

            return new TaskDto
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                CreatedAt = task.CreatedAt,
                UpdatedAt = task.UpdatedAt 
            };
        }

        public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var todoTask = new TodoTask
            {
                Title = createTaskDto.Title,
                Description = createTaskDto.Description,
                IsCompleted = false
            };

            await _taskRepository.AddAsync(todoTask);
            await _taskRepository.SaveChangesAsync();

            return new TaskDto
            {
                Id = todoTask.Id,
                Title = todoTask.Title,
                Description = todoTask.Description,
                IsCompleted = todoTask.IsCompleted,
                CreatedAt = todoTask.CreatedAt,
                UpdatedAt = todoTask.UpdatedAt 
            };
        }

        public async Task<TaskDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            var existingTask = await _taskRepository.GetByIdAsync(id);
            if (existingTask == null) return null;

            existingTask.Title = updateTaskDto.Title;
            existingTask.Description = updateTaskDto.Description;
            existingTask.IsCompleted = updateTaskDto.IsCompleted;
            existingTask.UpdatedAt = DateTime.UtcNow; 

            _taskRepository.Update(existingTask);
            await _taskRepository.SaveChangesAsync();

            return new TaskDto
            {
                Id = existingTask.Id,
                Title = existingTask.Title,
                Description = existingTask.Description,
                IsCompleted = existingTask.IsCompleted,
                CreatedAt = existingTask.CreatedAt,
                UpdatedAt = existingTask.UpdatedAt 
            };
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task == null) return false;

            _taskRepository.Delete(task);
            return await _taskRepository.SaveChangesAsync();
        }
    }
}