using Microsoft.EntityFrameworkCore;
using Tarker.Booking.Application.DataBase;
using Tarker.Booking.Persistence.DataBase;
using Tarker.Booking.Persistence;
using Tarker.Booking.External;
using Tarker.Booking.Common;
using Tarker.Booking.Api;
using Tarker.Booking.Application;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataBaseService>( option =>
option.UseSqlServer(builder.Configuration["SQLConectionString"]));

//Agregar los servicios de Injection de Dependencias
//Cuando inicie la aplicación


builder.Services.AddScoped<IDataBaseService, DataBaseService>();

builder.Services
    .AddWebApi()
    .AddCommon()
    .AddAplication()
    .AddExternal(builder.Configuration)
    .AddPersistence(builder.Configuration);

var app = builder.Build();


//Creando MiniAppi para probarlo

app.MapPost("/createTest", async (IDataBaseService _databaseService) =>
{
    var entity = new Tarker.Booking.Domain.Entities.User.UserEntity
    {
      FirstName =  "Ezequiel",
      LastName  =  "Torres",
      UserName  =  "Chikorita98",
      Password  =  "hola123"
   
    };
    await _databaseService.User.AddAsync(entity);
    await _databaseService.SaveAsync();

    return "Te la Rifaste Ciber Galgo";
});

app.Run();
