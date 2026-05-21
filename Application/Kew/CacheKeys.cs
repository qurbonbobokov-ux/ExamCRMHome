namespace Application.Kew;

public class CacheKeys
{
        public const string ClientsVersionKey = "cache:version:clients";
    public const string ProjectsVersionKey = "cache:version:projects";
    public const string ProjectDetailsVersionKey = "cache:version:project-details";
    public const string DashboardVersionKey = "cache:version:dashboard";

    public static string ClientsList(int version, string suffix) => $"clients:list:v{version}:{suffix}";
    public static string ProjectsList(int version, string suffix) => $"projects:list:v{version}:{suffix}";
    public static string ProjectDetails(int version, int id) => $"projects:details:v{version}:{id}";
    public static string DashboardStats(int version) => $"dashboard:stats:v{version}";
}
