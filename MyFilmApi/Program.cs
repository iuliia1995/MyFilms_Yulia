using Microsoft.AspNetCore.Cors;
using Microsoft.EntityFrameworkCore;
using MyFilmApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Настройка CORS (чтобы к API можно было обращаться из любого места)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Добавляем контроллеры (API-методы)
builder.Services.AddControllers();

// Добавляем Swagger (для тестирования)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Подключаем базу данных SQLite (файл myfilms.db в папке проекта)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=myfilms.db"));

var app = builder.Build();

// Если мы в режиме разработки — показываем Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Разрешаем запросы с других сайтов
app.UseCors("AllowAll");

// Раздаём статические файлы (HTML, CSS, картинки) из папки wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Включаем маршруты для API-контроллеров
app.MapControllers();

app.Run();