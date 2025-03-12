namespace Sortie.Domain.Enums
{


    public enum StatutUtilisateurEnum
    {
        Utilisateur,
        Refuse,
        Valide,
        Supprime
    }



    public static class StatutUtilisateurEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutUtilisateurEnum statut)
        {
            return statut switch
            {
                StatutUtilisateurEnum.Utilisateur => "Utilisateur",
                StatutUtilisateurEnum.Refuse => "Refusé",
                StatutUtilisateurEnum.Valide => "Validé",
                StatutUtilisateurEnum.Supprime => "Supprimé",
                _ => "Inconnu"
            };
        }
    }

   
}