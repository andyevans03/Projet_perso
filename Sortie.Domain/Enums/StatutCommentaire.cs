namespace Sortie.Domain.Enums
{


    public enum StatutCommentaireEnum
    {
        Actif,
        Supprime,

    }



    public static class StatutCommentaireEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutCommentaireEnum statut)
        {
            return statut switch
            {
                StatutCommentaireEnum.Actif => "Actif",
                StatutCommentaireEnum.Supprime => "Supprimé",
                _ => "Inconnu"
            };
        }
    }

   
}