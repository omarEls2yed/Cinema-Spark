namespace CinemaSpark.ViewModel
{
    public class HomeActorViewModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public int NumberOfRoles { get; set; } 
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
