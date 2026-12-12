using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.Entities.Identity;
using MVC02.Extensions;
using MVC02.Interfaces;
using MVC02.MailHelper;
using MVC02.Profiles;
using MVC02.Repository;
using MVC02.Services.Classes;
using MVC02.Services.Interfaces;

namespace MVC02
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //registration dbContext

            builder.Services.AddDbContext<GymDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
            );

            //builder.Services.AddDbContext<GymDbContext>(options =>
            //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings0")["DefaultConnection"])
            //);

            //  builder.Services.AddDbContext<GymDbContext>(options =>
            //options.UseSqlServer(builder.Configuration["ConnectionStrings0 : DefaultConnection"]));




            //builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IMembershipService, MembershipService>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();
            builder.Services.AddScoped<IAnalyticService, AnalyticService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IMailService, MailService>();
            builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opt =>
            {
                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                opt.Lockout.MaxFailedAccessAttempts = 5;
                opt.Password.RequiredLength = 6;
                opt.User.RequireUniqueEmail = true;

            }
            ).AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();

            builder.Services.Configure<DataProtectionTokenProviderOptions>
                (opt => opt.TokenLifespan = TimeSpan.FromHours(2));


            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

            builder.Services.ConfigureApplicationCookie(opt =>
            {

                opt.AccessDeniedPath = "/Account/AccessDenied";
                opt.LoginPath = "/Account/Login";

            });


           

            var app = builder.Build();

           await app.MigrateAndSeedAsync(); //extensionMethod


            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }


}
