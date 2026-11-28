
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(options => options
    .AddDocumentTransformer<BearerSecuritySchemeTransformer>()
    .AddOperationTransformer<BearerOperationSecurityTransformer>());
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IAppRepository, AppRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IPasswordService, BCryptPasswordService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IIngredientService, IngredientService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IReportService, ReportService>();

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? throw new InvalidOperationException("JWT secret-i User Secrets və ya environment variable ilə təyin edin.");
if (Encoding.UTF8.GetByteCount(jwtSecret) < 32)
    throw new InvalidOperationException("JWT secret ən azı 32 byte olmalıdır.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();
await SeedAdminAsync(app);
app.UseExceptionHandler();
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference(options => options.AddHttpAuthentication("Bearer", _ => { }));
app.Run();

/// <summary>Creates an administrator from local secrets when all required seed values are configured.</summary>
static async Task SeedAdminAsync(WebApplication app)
{
    var email = app.Configuration["AdminSeed:Email"];
    var password = app.Configuration["AdminSeed:Password"];
    var fullName = app.Configuration["AdminSeed:FullName"];
    var valuesProvided = new[] { email, password, fullName }.Count(value => !string.IsNullOrWhiteSpace(value));
    if (valuesProvided == 0)
        return;
    if (valuesProvided != 3)
        throw new InvalidOperationException("AdminSeed üçün Email, FullName və Password üçü də təyin edilməlidir.");
    if (!new EmailAddressAttribute().IsValid(email) || password!.Length < 12 || fullName!.Length > 120)
        throw new InvalidOperationException("AdminSeed email-i düzgün olmalı, şifrə ən azı 12 simvol və ad ən çoxu 120 simvol olmalıdır.");

    var normalizedEmail = email!.Trim().ToLowerInvariant();
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (await db.Users.AnyAsync(user => user.Email == normalizedEmail))
        return;

    db.Users.Add(new User
    {
        Email = normalizedEmail,
        FullName = fullName.Trim(),
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
        Role = UserRole.Admin
    });
    await db.SaveChangesAsync();
}
