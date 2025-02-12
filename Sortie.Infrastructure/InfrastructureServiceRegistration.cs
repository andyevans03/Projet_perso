using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sortie.Application.Contracts;
using Sortie.Infrastructure.Persistence.Entities;
using Sortie.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Infrastructure
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
            //services.AddMediatR(Assembly.GetExecutingAssembly());

            services.AddDbContext<M1i2425DbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("OrderingConnectionString")));

            services.AddScoped(typeof(IAsyncRepository<>), typeof(RepositoryBase<>));
            services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
            services.AddScoped<ISortieRepository, SortieRepository>();
            services.AddScoped<ICategorieRepository, CategorieRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IParticipationRepository, ParticipationRepository>();
            services.AddScoped<ISortieFavoriteRepository, SortieFavoriteRepository>();
            services.AddScoped<ISignalementSortieRepository, SignalementSortieRepository>();
            services.AddScoped<ICommentaireRepository, CommentaireRepository>();
            services.AddScoped<INoterSortieRepository, NoterSortieRepository>();
            services.AddScoped<ISignalementCommentaireRepository, SignalementCommentaireRepository>();

            return services;
        }
    }
}
