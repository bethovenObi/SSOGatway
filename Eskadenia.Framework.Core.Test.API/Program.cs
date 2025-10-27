using Eskadenia.Framework.Core.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/********************* Mazen Abu Shehab**********************/

// Inject Http Accessor into Core Integration
// Inject RestClientFactory to be Scoped (Per Request) HttpClient
// This is a must to be available in the host projects :

/***********************************************************/

builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
CoreIntegrationConfigurationManager.Initialize(builder.Configuration);
builder.Services.AddScoped<RestClientFactory>();
builder.Services.AddSingleton<ICoreIntegrationProviderFactory, CoreIntegrationProviderFactory>();

var app = builder.Build();

CoreIntegrationManager.Init(app.Services); // For API
                                           // or
                                           //CoreIntegrationManager.Init(serviceProvider); // For Windows Service

//***********************************************************

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
