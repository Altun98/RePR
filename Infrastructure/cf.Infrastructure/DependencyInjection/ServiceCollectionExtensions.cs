using cf.Application.Common;
using cf.Application.Halpers;
using cf.Application.Interfaces;
using cf.Application.Services.Abstract;
using cf.Application.Services.Concrete;
using cf.Persistance.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cf.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {


            #region RepositoryRegister

            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ITableRepository, TableRepository>();
            services.AddScoped<IMenuItemRepository, MenuItemRepository>();
            services.AddScoped<IUserRepository, UserRepository>();


            #endregion


            #region ServiceRegister

            services.AddScoped<ICategoryServices, CategoryService>();
            services.AddScoped<IMenuItemService, MenuItemService>();
            services.AddScoped<IResponseFactory, ResponseFactory>();
            services.AddScoped<ITableServices, TableService>();
            services.AddScoped<IOrderItemServices, OrderItemService>();
            services.AddScoped<IOrderServices, OrderService>();
            services.AddScoped<IAuthServices, AuthService>();
            services.AddScoped<IUserServices, UserService>();
            services.AddScoped<ICafeInfoServices, CafeInfoService>();
            services.AddScoped<IReviewServices, ReviewService>();

            #endregion


            #region ClassRegister

            services.AddScoped<TokenHalpers>();
            #endregion

            return services;
        }
    }
}
