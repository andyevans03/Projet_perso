namespace Sortie.Domain.Enums
{


    public enum StatutSignalementSortieEnum
    {
        EnAttente,
        Resolu,
        Archive
    }



    public static class StatutSignalementSortieEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutSignalementSortieEnum statut)
        {
            return statut switch
            {
                StatutSignalementSortieEnum.EnAttente => "En Attente",
                StatutSignalementSortieEnum.Resolu => "Résolu",
                StatutSignalementSortieEnum.Archive => "Archivé",
                _ => "Inconnu"
            };
        }
    }

   
}