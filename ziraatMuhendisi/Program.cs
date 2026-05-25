using AgricultureChatbot.Application.Interfaces;
using AgricultureChatbot.Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// ── Servisler ─────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v2", new() 
    { 
        Title    = "Ziraat Mühendisi Chatbot API",
        Version  = "v2",
        Description = "Teknik Şartname V2 – PlantPlus Projesi. " +
                      "Görüntü modeli çıktısını (label + confidence) alarak tarımsal danışmanlık yanıtı üretir."
    });
    var xmlFile = Path.Combine(AppContext.BaseDirectory, "AgricultureChatbot.xml");
    if (File.Exists(xmlFile)) c.IncludeXmlComments(xmlFile);
});

// ── Bağımlılık Enjeksiyonu ────────────────────────────────────────────────
// sinif_etiketleri.json dosyasının yolunu bul
string jsonPath = Path.Combine(AppContext.BaseDirectory, "sinif_etiketleri.json");
if (!File.Exists(jsonPath))
{
    // Geliştirme ortamında proje kökünde arayalım
    jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "sinif_etiketleri.json");
}

builder.Services.AddSingleton<IDiseaseKnowledgeBase>(
    _ => new DiseaseKnowledgeBase(jsonPath));

builder.Services.AddScoped<AgricultureChatbotService>();

// ── Uygulama ──────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v2/swagger.json", "Ziraat Mühendisi API v2"));
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseAuthorization();
app.MapControllers();

app.Run();
