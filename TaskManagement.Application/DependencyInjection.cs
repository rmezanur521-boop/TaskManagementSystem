using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Mappings;
using TaskManagement.Application.Services;
using TaskManagement.Application.Services.Interfaces;

namespace TaskManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(TaskMappingProfile));
            services.AddValidatorsFromAssemblyContaining<TaskMappingProfile>();
            services.AddScoped<ITaskService, TaskService>();
            services.AddScoped<ICategoryService, CategoryService>();
            return services;
        }
    }
}