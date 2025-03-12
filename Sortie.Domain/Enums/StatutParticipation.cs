namespace Sortie.Domain.Enums
{


    public enum StatutParticipationEnum
    {
        EnAttente,
        Resolu,
        Archive
    }



    public static class StatutParticipationEnumExtensions //Classe statique au niveau supérieur
    {
        public static string ToFriendlyString(this StatutParticipationEnum statut)
        {
            return statut switch
            {
                StatutParticipationEnum.EnAttente => "En Attente",
                StatutParticipationEnum.Resolu => "Résolu",
                StatutParticipationEnum.Archive => "Archivé",
                _ => "Inconnu"
            };
        }
    }

   
}