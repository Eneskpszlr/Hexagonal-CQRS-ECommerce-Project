using HexagonalSample.Application.PrimaryPorts.AppUserPorts;
using HexagonalSample.Application.PrimaryPorts.AppUserProfiles;
using HexagonalSample.Application.PrimaryPorts.CategoryPorts;
using HexagonalSample.Application.PrimaryPorts.OrderDetailPorts;
using HexagonalSample.Application.PrimaryPorts.OrderPorts;
using HexagonalSample.Application.PrimaryPorts.ProductPorts;
using HexagonalSample.Application.UseCases.AppUserProfileUseCases;
using HexagonalSample.Application.UseCases.AppUserUseCases;
using HexagonalSample.Application.UseCases.CategoryUseCases;
using HexagonalSample.Application.UseCases.OrderDetailUseCases;
using HexagonalSample.Application.UseCases.OrderUseCases;
using HexagonalSample.Application.UseCases.ProductUseCases;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HexagonalSample.Application.DependencyResolvers
{
    public static class ApplicationResolver
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICreateCategoryUseCase, CreateCategoryUseCase>();
            services.AddScoped<IUpdateCategoryUseCase, UpdateCategoryUseCase>();
            services.AddScoped<IRemoveCategoryUseCase, RemoveCategoryUseCase>();
            services.AddScoped<IGetCategoryByIdUseCase, GetCategoryByIdUseCase>();
            services.AddScoped<IGetAllCategoriesUseCase, GetAllCategoriesUseCase>();

            services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
            services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
            services.AddScoped<IRemoveProductUseCase, RemoveProductUseCase>();
            services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
            services.AddScoped<IGetAllProductUseCase, GetAllProductUseCase>();

            services.AddScoped<ICreateAppUserProfileUseCase, CreateAppUserProfileUseCase>();
            services.AddScoped<IGetAppUserProfileByIdUseCase, GetAppUserProfileByIdUseCase>();
            services.AddScoped<IUpdateAppUserProfileUseCase, UpdateAppUserProfileUseCase>();
            services.AddScoped<IRemoveAppUserProfileUseCase, RemoveAppUserProfileUseCase>();
            services.AddScoped<IGetAllAppUserProfileUseCase, GetAllAppUserProfileUseCase>();

            services.AddScoped<ICreateAppUserUseCase, CreateAppUserUseCase>();
            services.AddScoped<IGetAppUserByIdUseCase, GetAppUserByIdUseCase>();
            services.AddScoped<IUpdateAppUserUseCase, UpdateAppUserUseCase>();
            services.AddScoped<IRemoveAppUserUseCase, RemoveAppUserUseCase>();
            services.AddScoped<IGetAllAppUserUseCase, GetAllAppUserUseCase>();

            services.AddScoped<ICreateOrderUseCase, CreateOrderUseCase>();
            services.AddScoped<IGetOrderByIdUseCase, GetOrderByIdUseCase>();
            services.AddScoped<IUpdateOrderUseCase, UpdateOrderUseCase>();
            services.AddScoped<IRemoveOrderUseCase, RemoveOrderUseCase>();
            services.AddScoped<IGetAllOrderUseCase, GetAllOrderUseCase>();

            services.AddScoped<ICreateOrderDetailUseCase, CreateOrderDetailUseCase>();
            services.AddScoped<IGetOrderDetailByIdUseCase, GetOrderDetailByIdUseCase>();
            services.AddScoped<IUpdateOrderDetailUseCase, UpdateOrderDetailUseCase>();
            services.AddScoped<IRemoveOrderDetailUseCase, RemoveOrderDetailUseCase>();
            services.AddScoped<IGetAllOrderDetailUseCase, GetAllOrderDetailUseCase>();

            return services;
        }
    }
}
