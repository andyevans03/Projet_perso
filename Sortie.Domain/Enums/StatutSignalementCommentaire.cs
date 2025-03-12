namespace Sortie.Domain.Enums
{


    public enum StatutSignalementCommentaireEnum
    {
        EnAttente,
        Resolu,
        Archive
    }



    public static class StatutSignalementCommentaireEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutSignalementCommentaireEnum statut)
        {
            return statut switch
            {
                StatutSignalementCommentaireEnum.EnAttente => "En Attente",
                StatutSignalementCommentaireEnum.Resolu => "Résolu",
                StatutSignalementCommentaireEnum.Archive => "Archivé",
                _ => "Inconnu"
            };
        }
    }

   
}