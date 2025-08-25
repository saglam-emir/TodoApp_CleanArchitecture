using AutoMapper;
using TodoApp.Application.DTOs.Todo;
using TodoApp.Domain.Models;
using TodoApp.Domain.ValueObjects;

namespace TodoApp.Application.Mappings;

    public class MappingProfile : Profile
    {   
        public MappingProfile()
        {
        // Entity to DTO mappings
        CreateMap<Todo, TodoDto>()
                .ForMember(d => d.Title, m => m.MapFrom(s => s.Title.Value))
                .ForMember(d => d.Description, m => m.MapFrom(s => s.Description != null ? s.Description.Value : null))
                .ForMember(d => d.StartDate, m => m.MapFrom(s => s.DateRange.StartDate))
                .ForMember(d => d.EndDate, m => m.MapFrom(s => s.DateRange.EndDate));

        // Create request -> Entity
        CreateMap<CreateTodoRequest, Todo>()
                .ConstructUsing(src =>
                    new Todo(
                        new Title(src.Title),
                        string.IsNullOrWhiteSpace(src.Description) ? null : new Description(src.Description),
                        src.Status,
                        new DateRange(src.StartDate, src.EndDate)
                    )
                );

            // Update request -> Entity (NOT: Mevcut entity üzerinde davranış metodlarıyla güncelleyeceğiz;
            // bu mapping sadece alan kopyalamak gerekirse referans, doğrudan kullanılmayacak.)
            CreateMap<UpdateTodoRequest, Todo>()
                .ForAllMembers(opt => opt.Ignore());
        }
    }