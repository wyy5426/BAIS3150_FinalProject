namespace BAIS3150_ABC_Hardware
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddRazorPages();
            builder.Services.AddSession();
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())// check for production environment
            {
                app.UseDeveloperExceptionPage(); // not for production, remove for final release
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseSession();

            app.MapRazorPages();

            app.Run();
        }
    }
}
