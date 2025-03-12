namespace Sortie.Domain.Enums
{


    public enum StatutUtilisateurEnum
    {
        Utilisateur,
        Moderateur,
        Administrateur,
        Bloque,
        Archive
    }



    public static class StatutUtilisateurEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutUtilisateurEnum statut)
        {
            return statut switch
            {
                StatutUtilisateurEnum.Utilisateur => "Utilisateur",
                StatutUtilisateurEnum.Moderateur => "Modérateur",
                StatutUtilisateurEnum.Administrateur => "Administrateur",
                StatutUtilisateurEnum.Bloque => "Bloqué",
                StatutUtilisateurEnum.Archive => "Archivé",
                _ => "Inconnu"
            };
        }
    }

   
}