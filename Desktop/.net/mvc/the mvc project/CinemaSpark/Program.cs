using BusinessLogicLayer.Interfaces;
using BusinessLogicLayer.Repositories;
using BusinessLogicLayer.Repositorys;
using CinemaSpark.MappingProfile;
using DataAccessLayer;
using DataAccessLayer.dbContext;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllersWithViews();
    builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
    }).AddEntityFrameworkStores<CinemaSparkDbContext>().AddDefaultTokenProviders();

    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.AccessDeniedPath = "Home/Error";
        options.LoginPath = "Account/Login";
    });

    builder.Services.AddDbContext<CinemaSparkDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("connection1")).UseLazyLoadingProxies();
    });

    builder.Services.AddAutoMapper(typeof(AwardProfile));
    builder.Services.AddAutoMapper(typeof(GenreProfile));
    builder.Services.AddAutoMapper(typeof(PersonProfile));
    builder.Services.AddAutoMapper(typeof(MovieProfile));
    builder.Services.AddAutoMapper(typeof(MovieCastProfile));
    builder.Services.AddAutoMapper(typeof(RatingProfile));
    builder.Services.AddAutoMapper(typeof(WatchlistProfile));


builder.Services.AddScoped<IAwardRepository, AwardRepository>();
    builder.Services.AddScoped<IEmailSenderRepository, EmailSenderRepository>();
    builder.Services.AddScoped<IGenreRepository, GenreRepository>();
    builder.Services.AddScoped<IMovieRepository, MovieRepository>();
    builder.Services.AddScoped<IPersonRepository, PersonRepository>();
    builder.Services.AddScoped<IRatingRepository, RatingRepository>();
    builder.Services.AddScoped<IMovieCastRepository, MovieCastRepository>();
    builder.Services.AddScoped<IUnitOfWorkRepository, UnitOfWorkRepository>();
    builder.Services.AddScoped<IWatchlistItemRepository, WatchlistItemRepository>();

    var app = builder.Build();
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            await DbSeeder.SeedRolesAndAdminAsync(services);
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "An error occurred while seeding the database.");
        }
    }
    if (!app.Environment.IsDevelopment()) 
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
            name: "default",
            pattern: "{controller=AccountServices}/{action=Login}/{id?}")
            .WithStaticAssets();

    app.Run();
