var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//Första steget är att lägga på CORS i service containern
builder.Services.AddCors();


var app = builder.Build();

//Routing måste läggas på i request pipeline innan CORS konfigureras 
app.UseRouting();

//Vi skall tillåta anrop från den domain som heter http://127.0.0.1:5500/
//Detta hämtar en lista med alla tillåtna origins från appsettings.json
var origins = builder.Configuration.GetSection("Origins").Get<string[]>();

//Här sätter vi upp en policy som bara tillåter vissa origins men alla
//typer av metoder och headers
app.UseCors(options =>
                options.WithOrigins(origins)
                .AllowAnyMethod()
                .AllowAnyHeader()

    );


app.UseEndpoints(endpoints => {  endpoints.MapControllers(); });

app.Run();
