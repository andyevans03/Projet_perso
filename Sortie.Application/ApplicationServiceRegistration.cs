using Microsoft.Extensions.DependencyInjection;

namespace Sortie.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUtilisateurService, UtilisateurService>();

            services.AddScoped<ISortieService, SortieService>();

            services.AddScoped<ICategorieService, CategorieService>();

            services.AddScoped<ITagService, TagService>();

            services.AddScoped<IParticipationService, ParticipationService>();

            services.AddScoped<ICommentaireService, CommentaireService>();
            
            services.AddScoped<ISortieFavoriteService, SortieFavoriteService>();

            services.AddScoped<ISignalementSortieService, SignalementSortieService>();

            services.AddScoped<INoterSortieService, NoterSortieService>();

            services.AddScoped<ISignalementCommentaireService, SignalementCommentaireService>();
            return services;
        }
    }
}
