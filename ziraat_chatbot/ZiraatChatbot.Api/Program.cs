using ZiraatChatbot.Api.Services;
using ZiraatChatbot.Api.Settings;

var builder = WebApplication.CreateBuilder(args);

// ─── Ayarlar ─────────────────────────────────────────────────────────────────
builder.Services.Configure<ChatbotSettings>(
    builder.Configuration.GetSection(ChatbotSettings.SectionName));

// ─── Servisler ───────────────────────────────────────────────────────────────
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // snake_case — Flutter/Python API ile JSON uyumluluğu
        options.JsonSerializerOptions.PropertyNamingPolicy =
            System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    });

// ML.NET intent servisi — Singleton (model bir kez yüklenir/eğitilir)
builder.Services.AddSingleton<MlIntentService>();
builder.Services.AddSingleton<DiseaseService>();

// CORS — Flutter uygulaması ve ana API erişimi için
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "Ziraat Mühendisi Chatbot API",
        Version     = "v1.0",
        Description = "Bitki hastalıklarına yönelik ziraat mühendisi düzeyinde teknik ve bilimsel " +
                      "danışma servisi. ML.NET intent modeli ile kullanıcı sorularını sınıflandırır; " +
                      "kimyasal/biyolojik mücadele, etiyoloji ve profilaksi konularında yanıt verir. " +
                      "Kültürel sorularda Çiftçi Chatbotuna yönlendirir."
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// ─── Pipeline ────────────────────────────────────────────────────────────────
var app = builder.Build();

// ML.NET modelini uygulama başlangıcında hazırla
var mlIntentService = app.Services.GetRequiredService<MlIntentService>();
mlIntentService.Initialize();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ziraat Mühendisi Chatbot API v1.0");
    c.RoutePrefix = "swagger";
});

app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();
