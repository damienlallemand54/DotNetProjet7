namespace P7CreateRestApi.Data
{
    public static class SeedData
    {
        public static void Initialize(LocalDbContext context)
        {
            if (context.Roles.Any())
                return;

            context.Roles.Add(new Microsoft.AspNetCore.Identity.IdentityRole<int>()
            {
                Name = "Admin",
                NormalizedName = "ADMIN"
            });

            context.SaveChanges();
        }
    }
}
