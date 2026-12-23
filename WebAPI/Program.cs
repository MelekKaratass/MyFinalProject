using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using Business.Abstract;
using Business.Concrete;
using Business.DependencyResolvers.Autofac;
using Core.Utilities.IoC;
using Core.Utilities.Security.Encryption;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Core.Extensions;
using Core.DependencyResolvers;


var builder = WebApplication.CreateBuilder(args);// 1. İnşaatçıyı başlat (Program.cs)
// Autofac modülünde muadil olan kodu ekledik. AutofacBusinessModule.cs dosyasında yaptığımız işlemleri burada da yapıyoruz. Bu sayede bağımlılıkları çözümlemiş oluyoruz.

// Sadece yerel Angular arayüzünün (localhost:4200) tüm başlık ve HTTP metotlarıyla API'ye erişmesine izin veren CORS politikası.

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowOrigin",
        builder => builder.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod());
});



builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new AutofacBusinessModule());
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Middleware pipeline kısmında:
app.UseExceptionHandler();


// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Autofac, Ninject, CastleWindsor, StructureMap, LightInject, DryInject --> IoC Container
//AOP --> Aspect Oriented Programming
//postsharp

// Autofac modülünde muadil olan kodu ekledik. AutofacBusinessModule.cs dosyasında yaptığımız işlemleri burada da yapıyoruz. Bu sayede bağımlılıkları çözümlemiş oluyoruz.
//builder.Services.AddSingleton<IProductService, ProductManager>();
//builder.Services.AddSingleton<IProductDal, EfProductDal>();
var tokenOptions = builder.Configuration.GetSection("TokenOptions").Get<TokenOptions>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
         .AddJwtBearer(options =>
         {
             options.TokenValidationParameters = new TokenValidationParameters
             {
                 ValidateIssuer = true,
                 ValidateAudience = true,
                 ValidateLifetime = true,
                 ValidIssuer = tokenOptions.Issuer,
                 ValidAudience = tokenOptions.Audience,
                 ValidateIssuerSigningKey = true,
                 IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(tokenOptions.SecurityKey)
             };
         });
//builder.Services.AddHttpContextAccessor();
//ServiceTool.Create(builder.Services);

builder.Services.AddDependencyResolvers(new ICoreModule[] {
    new CoreModule()
});
var app = builder.Build();// 2. Uygulamayı inşa et (Program.cs)

//Tanımlanan "AllowOrigin" CORS politikasını istek hattına (middleware) dahil eder.
app.UseCors("AllowOrigin");
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


//middleware 
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run(); // 3. Uygulamayı çalıştır (Program.cs)
