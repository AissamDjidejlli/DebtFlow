using DeptFlow.API._ُExceptions;
using DeptFlow.BL;
using DeptFlow.DAL;
using DeptFlow.DL.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();



builder.Services.AddBusiness();
builder.Services.AddDataAccess();

var assemblies = new[]
{
    typeof(PartyServices).Assembly,
    typeof(PartyRepository).Assembly
}.Distinct();

foreach (var assembly in assemblies)
{
    foreach (var implementation in assembly.GetTypes().Where(type =>
        type.IsClass && !type.IsAbstract && !type.IsGenericType))
    {
        foreach (var serviceInterface in implementation.GetInterfaces()
            .Where(serviceInterface =>
                serviceInterface.Name == $"I{implementation.Name}"))
        {
            builder.Services.AddScoped(
                serviceInterface,
                implementation);
        }
    }
}



builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
