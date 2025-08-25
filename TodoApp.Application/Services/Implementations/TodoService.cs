using AutoMapper;
using FluentValidation;
using TodoApp.Application.DTOs.Todo;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Contracts.Interfaces;
using TodoApp.Domain.Enums;
using TodoApp.Domain.Models;
using TodoApp.Domain.Services;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Application.Services.Implementations;

    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repo;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateTodoRequest> _createValidator;
        private readonly IValidator<UpdateTodoRequest> _updateValidator;
        private readonly TodoManager _manager;

        public TodoService(
                ITodoRepository repo,
                IMapper mapper,
                IValidator<CreateTodoRequest> createValidator,
                IValidator<UpdateTodoRequest> updateValidator,
                TodoManager manager)
        {
            _repo = repo;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _manager = manager;
        }

        public async Task<IEnumerable<TodoDto>> GetAllAsync()
        {
            var entities = await _repo.GetAllAsync();
            return entities.Select(e => _mapper.Map<TodoDto>(e));
        }

        public async Task<TodoDto?> GetByIdAsync(Guid id)
        {
            var entity = await _repo.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<TodoDto>(entity);
        }

        public async Task<IEnumerable<TodoDto>> GetByStatusAsync(TodoStatus status)
        {
            var entities = await _repo.GetTodosByStatusAsync(status);
            return entities.Select(e => _mapper.Map<TodoDto>(e));
        }

        public async Task<Guid> CreateAsync(CreateTodoRequest request)
        {
            // Application validation (erken uyarı)
            await _createValidator.ValidateAndThrowAsync(request);

        // DTO -> Domain (VO’lar)
        var entity = new Todo(
            new Title(request.Title),
            string.IsNullOrWhiteSpace(request.Description) ? null : new Description(request.Description),
            request.Status,
            new DateRange(request.StartDate, request.EndDate)
        );

            await _repo.AddAsync(entity);
            return entity.Id;
        }

        public async Task<bool> UpdateAsync(UpdateTodoRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);

            var entity = await _repo.GetByIdAsync(request.Id);

            if (entity == null) return false;

            // Domain davranışları ile güncelle
            _manager.UpdateTitle(entity, new Title(request.Title));
            _manager.UpdateDescription(entity, string.IsNullOrWhiteSpace(request.Description) ? null : new Description(request.Description));
            _manager.ChangeStatus(entity, request.Status);
            _manager.UpdateDateRange(entity, request.StartDate, request.EndDate);

            await _repo.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }