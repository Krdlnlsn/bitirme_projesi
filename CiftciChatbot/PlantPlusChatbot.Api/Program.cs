using PlantPlusChatbot.Api.Services;
using PlantPlusChatbot.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// ─── Ayarlar — appsettings.json bağlantısı ──────────────────────────────────
// "Urls" anahtarı ASP.NET Core tarafından otomatik okunur (port 8000)
builder.Services.Configure<ChatbotSettings>(
    builder.Configuration.GetSection(ChatbotSettings.SectionName));

// ─── Servisler ───────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // snake_case — Python API ile geriye dönük JSON uyumluluğu
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    });

// ML.NET intent servisi — Singleton (model bir kez yüklenir)
builder.Services.AddSingleton<MlIntentService>();
builder.Services.AddSingleton<DiseaseService>();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "PlantPlus Chatbot API",
        Version     = "v3.0",
        Description = "Çiftçilerin sorularını ML.NET modeli ile analiz edip " +
                      "hastalığa ve niyete uygun çiftçi dostu yanıtlar veren servis."
    });

    // XML yorumlarını Swagger'a dahil et
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// ─── Pipeline ────────────────────────────────────────────────────────────────
var app = builder.Build();

// ML.NET modelini uygulama başlangıcında hazırla (eğit veya yükle)
var mlIntentService = app.Services.GetRequiredService<MlIntentService>();
mlIntentService.Initialize();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PlantPlus Chatbot API v3.0");
    c.RoutePrefix = "swagger";
});

app.UseAuthorization();
app.MapControllers();

app.Run();
