
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MVQRSystems.API.Authorization;
using MVQRSystems.API.Configurations;
using MVQRSystems.API.Services;
using MVQRSystems.Application.DTOs.Usuarios;
using MVQRSystems.Application.Interfaces;
using MVQRSystems.Application.Interfaces.Documentos;
using MVQRSystems.Infrastructure.Configuration.QuestPdf;
using MVQRSystems.Infrastructure.Persistence;
using MVQRSystems.Infrastructure.Services;
using System.Text;


var builder = WebApplication.CreateBuilder(args);
// Configurar la licencia de QuestPDF al iniciar la aplicación.
QuestPdfConfiguration.Configure();

// ============================================================
// 1. REGISTRO DE SERVICIOS
// ============================================================

// Registra los controladores que atenderán las solicitudes HTTP.
// Los controladores reciben las peticiones del frontend y
// coordinan la ejecución de las operaciones de la aplicación.
builder.Services.AddControllers();

// Habilitar el sistema de autorización de ASP.NET Core.
builder.Services.AddAuthorization();

// Proveedor que crea políticas dinámicas a partir
// del código del permiso solicitado.
builder.Services.AddSingleton<
    IAuthorizationPolicyProvider,
    PermissionPolicyProvider>();

// Componente que consulta la base de datos para
// comprobar si el usuario tiene el permiso requerido.
builder.Services.AddScoped<
    IAuthorizationHandler,
    PermissionAuthorizationHandler>();
// Personaliza el mensaje que recibe el usuario
// cuando no tiene permiso para realizar una operación.
builder.Services.AddSingleton<
    IAuthorizationMiddlewareResultHandler,
    PermissionAuthorizationResultHandler>();
// Registra el servicio encargado del registro inicial de la empresa.
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
// Registra el servicio encargado de proteger y verificar contraseñas.
builder.Services.AddScoped<IPasswordService, PasswordService>();
// Servicio encargado de validar las credenciales de acceso.
builder.Services.AddScoped<IAuthService, AuthService>();
// Registra y vincula la configuración JWT desde appsettings.json y User Secrets.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
// Registra el servicio encargado de generar tokens JWT.
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
// Servicio encargado del registro y administración de usuarios.
builder.Services.AddScoped<IUserService, UserService>();
// Servicio encargado de consultar el catálogo de permisos.
builder.Services.AddScoped<IPermisoService, PermisoService>();
// Servicio encargado de consultar y administrar los roles por empresa.
builder.Services.AddScoped<IRolService, RolService>();
// Servicio encargado de administrar los clientes de cada empresa.
builder.Services.AddScoped<IClienteService, ClienteService>();
// Registra el servicio encargado de administrar las categorías.
builder.Services.AddScoped<ICategoriaProductoService, CategoriaProductoService>();
// Registra el servicio encargado de administrar los productos.
builder.Services.AddScoped<IProductoService, ProductoService>();
// Registra el servicio encargado de administrar los impuestos
builder.Services.AddScoped<IImpuestoService, ImpuestoService>();
// Registra el servicio encargado de administrar las cotizaciones.
builder.Services.AddScoped<ICotizacionService, CotizacionService>();
// Registrar el servicio de preparación de datos para el PDF de cotizaciones.
builder.Services.AddScoped<CotizacionPdfDataService>();
// Registrar el servicio generador de PDF de cotizaciones.
builder.Services.AddScoped<ICotizacionPdfService, CotizacionPdfService>();
// ============================================================
// CONFIGURACIÓN DE AUTENTICACIÓN JWT
// ============================================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwtSettings = builder.Configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()
            ?? throw new InvalidOperationException(
                "No se encontró la configuración JWT.");

        if (string.IsNullOrWhiteSpace(jwtSettings.Secret))
        {
            throw new InvalidOperationException(
                "No se encontró la clave secreta JWT.");
        }

        var keyBytes = Convert.FromBase64String(jwtSettings.Secret);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "La clave secreta JWT debe tener al menos 32 bytes.");
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Validar quién emitió el token.
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,

            // Validar para quién fue emitido.
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,

            // Validar la firma digital.
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

            // Validar expiración.
            ValidateLifetime = true,

            // Margen de tolerancia del reloj.
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
// ======================================================
// CONFIGURACIÓN DE SWAGGER / OPENAPI
// ======================================================

// Permite descubrir los endpoints disponibles en la API.
builder.Services.AddEndpointsApiExplorer();

// Configura la generación de documentación de Swagger.
builder.Services.AddSwaggerGen(options =>
{
    // Definimos el esquema de seguridad para autenticación JWT.
    options.AddSecurityDefinition("Bearer",
        new Microsoft.OpenApi.OpenApiSecurityScheme
        {
            // Encabezado HTTP donde se enviará el token.
            Name = "Authorization",

            // El token se enviará en el encabezado de cada solicitud.
            In = Microsoft.OpenApi.ParameterLocation.Header,

            // Indicamos que utilizaremos autenticación Bearer.
            Type = Microsoft.OpenApi.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",

            // Descripción visible en Swagger.
            Description = "Ingrese su token JWT."
        });

    // Aplicamos el esquema JWT a las operaciones documentadas.
    options.AddSecurityRequirement(document =>
        new Microsoft.OpenApi.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.OpenApiSecuritySchemeReference(
                    "Bearer",
                    document),
                new List<string>()
            }
        });
});


// ============================================================
// 2. CONFIGURACIÓN DE LA BASE DE DATOS
// ============================================================

// Obtiene la cadena de conexión denominada DefaultConnection.
// Esta configuración se obtiene de appsettings.json,
// User Secrets o las variables de entorno.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

// Valida que exista una cadena de conexión configurada.
// Si no existe, detiene el inicio de la aplicación para
// evitar que funcione con una configuración incompleta.
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'DefaultConnection'. " +
        "Verifique la configuración de User Secrets o del entorno.");
}

// Registra ApplicationDbContext en el contenedor de dependencias.
// Configura Entity Framework Core para utilizar SQL Server.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});


// ============================================================
// 3. CONSTRUCCIÓN DE LA APLICACIÓN
// ============================================================

// Construye la aplicación utilizando los servicios registrados.
var app = builder.Build();

// ======================================================
// CREACIÓN INICIAL DEL USUARIO ADMIN
// Solo se ejecuta si la tabla Usuarios está vacía.
// ======================================================

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    // Verificamos si ya existen usuarios.
    var existenUsuarios = await context.Usuarios.AnyAsync();

    if (!existenUsuarios)
    {
        // Recuperamos la contraseña desde User Secrets.
        var password = builder.Configuration["InitialAdmin:Password"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "No se encontró la contraseña inicial en User Secrets.");
        }

        var userService = scope.ServiceProvider
            .GetRequiredService<IUserService>();

        // Creamos el primer usuario de la empresa.

        var creado = await userService.CrearUsuarioAsync(
            1, // EmpresaId de la empresa inicial.
            new CrearUsuarioRequest
            {
                Nombre = "Administrador del sistema",
                NombreUsuario = "admin",
                Email = "admin@gmail.com",
                Password = password
            });


        if (!creado)
        {
            throw new InvalidOperationException(
                "No fue posible crear el usuario inicial.");
        }
    }
}
// ============================================================
// 4. CONFIGURACIÓN DEL PIPELINE HTTP
// ============================================================

// ======================================================
// CONFIGURACIÓN DE SWAGGER UI
// ======================================================

// Swagger se habilita únicamente en ambiente de desarrollo.
// Esto evita publicar la documentación de la API
// automáticamente en producción.
if (app.Environment.IsDevelopment())
{
    // Publica el documento JSON de OpenAPI.
    app.UseSwagger();

    // Habilita la interfaz gráfica para consultar
    // y probar los endpoints de la API desde el navegador.
    app.UseSwaggerUI();
}

// Redirige las solicitudes HTTP hacia HTTPS.
app.UseHttpsRedirection();

// Identifica al usuario mediante el token JWT.
app.UseAuthentication();

// Verifica si el usuario tiene autorización para acceder.
app.UseAuthorization();

// Asocia las rutas de los controladores con sus endpoints HTTP.
app.MapControllers();


// ============================================================
// 5. INICIO DE LA APLICACIÓN
// ============================================================

// Inicia el servidor y comienza a escuchar solicitudes HTTP.
app.Run();
