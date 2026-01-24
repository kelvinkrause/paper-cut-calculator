using Microsoft.Extensions.DependencyInjection;
using PaperCutCalculator.Application.UseCase.PaperCut.Calculate;

namespace PaperCutCalculator.Application
{
    public static class DependencyInjectionExtension
    {
        public static void AddApplication(this IServiceCollection service)
        {
            RegisterUseCases(service);

        }

        private static void RegisterUseCases(this IServiceCollection service)
        {
            service.AddScoped<IPaperCutCalculateUseCase, PaperCutCalculateUseCase>();
        }
    }
}
