using AutoMapper;
using System.Linq;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TaskManagement.Application.Mappings
{
    public class TaskMappingProfile : Profile
    {
        public TaskMappingProfile()
        {
            CreateMap<TaskItem, TaskDto>()
                .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                .ForMember(d => d.Priority, o => o.MapFrom(s => s.Priority.ToString()))
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category != null ? s.Category.Name : null))
                .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category != null ? s.Category.ColorHex : null))
                .ForMember(d => d.IsOverdue, o => o.MapFrom(s => s.IsOverdue()));

            CreateMap<CreateTaskDto, TaskItem>()
                .ForMember(d => d.Priority, o => o.MapFrom(s => (Priority)s.Priority))
                .ForMember(d => d.Status, o => o.MapFrom(s => TaskStatus.Todo));

            CreateMap<UpdateTaskDto, TaskItem>()
                .ForMember(d => d.Priority, o => o.MapFrom(s => (Priority)s.Priority))
                .ForMember(d => d.Status, o => o.MapFrom(s => (TaskStatus)s.Status));

            CreateMap<Category, CategoryDto>()
                .ForMember(d => d.TaskCount, o => o.MapFrom(s => s.Tasks.Count(t => !t.IsDeleted)));

            CreateMap<CreateCategoryDto, Category>();
        }
    }
}