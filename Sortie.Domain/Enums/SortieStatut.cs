namespace Sortie.Domain.Enums
{


    public enum StatutSortieEnum
    {
        Brouillon,
        Publiee,
        Archive,
        Refuse,
        EnAttente
    }



    public static class StatutSortieEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutSortieEnum statut)
        {
            return statut switch
            {
                StatutSortieEnum.Brouillon => "Brouillon",
                StatutSortieEnum.Publiee => "Publiée",
                StatutSortieEnum.Archive => "Archivé",
                StatutSortieEnum.Refuse => "Refusé",
                StatutSortieEnum.EnAttente => "En Attente",
                _ => "Inconnu"
            };
        }
    }

   
}