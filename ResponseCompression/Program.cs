using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Response compression logic

builder.Services.AddResponseCompression(options =>
{ 
  options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes=ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/json" });
});

// Configure Brotli compression options

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Fastest;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Enable response compression middleware

app.UseResponseCompression();

app.MapGet("/ResponseZip", () =>
{
    var data = Enumerable.Range(1, 10000)
    .Select(j => new { id = j, name = "Jaimie " + j });
    return Results.Ok(data);
});

app.MapControllers();

app.Run();
