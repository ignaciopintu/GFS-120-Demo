using GFS120.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure GFS120Manager as singleton
var serialPort = builder.Configuration["GFS120:SerialPort"] ?? 
    (OperatingSystem.IsWindows() ? "COM6" : "/dev/ttyUSB0");

var baudRate = builder.Configuration.GetValue<int>("GFS120:BaudRate", 2400);

builder.Services.AddSingleton(sp =>
{
    var manager = new GFS120Manager(serialPort, baudRate);
    manager.Connect();
    return manager;
});

// Add CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// Serve static files from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

Console.WriteLine($"=========================================");
Console.WriteLine($"GFS120 Web Server Starting");
Console.WriteLine($"Serial Port: {serialPort}");
Console.WriteLine($"Baud Rate: {baudRate}");
Console.WriteLine($"=========================================");

app.Run();
