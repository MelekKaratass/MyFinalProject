using Autofac;
using Autofac.Extensions.DependencyInjection;
using Business.Abstract;
using Business.Concrete;
using Business.DependencyResolvers.Autofac;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;



var builder = WebApplication.CreateBuilder(args);// 1. İnşaatçıyı başlat (Program.cs)
// Autofac modülünde muadil olan kodu ekledik. AutofacBusinessModule.cs dosyasında yaptığımız işlemleri burada da yapıyoruz. Bu sayede bağımlılıkları çözümlemiş oluyoruz.
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new AutofacBusinessModule());
});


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

var app = builder.Build();// 2. Uygulamayı inşa et (Program.cs)

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run(); // 3. Uygulamayı çalıştır (Program.cs)
