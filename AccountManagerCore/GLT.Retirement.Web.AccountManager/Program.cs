using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions.AutoFAC;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.Extensions.DI;
using Test.Retirement.Extensions.SqlSugarEx;
using Test.Retirement.Logger.LocalFile;
using Test.Retirement.Web.AccountManager.Filter;
using Yitter.IdGenerator;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://*:5010"); // 指定绑定的端口

// Add services to the container.

//注入控制器 方便操作API的控制器
builder.Services.AddControllers();
builder.Services.AddResponseCompression(options =>
{
    //options.EnableForHttps = true; // 如果使用 HTTPS，请启用该选项
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/json" }); // 添加其他 MIME 类型
});

//builder.Services.AddSingleton<AuthCheck>();
//注入DLL,使用autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()).ConfigureContainer<ContainerBuilder>(
    builder =>
    {
        builder.RegisterModule(new AutofacConfig());
        builder.RegisterType<LocalFileLoggerProvider>().As<ILoggerProvider>().InstancePerDependency();
    });
builder.Services.AddDataService();

//缓存
builder.Services.AddCacheSetup();

// Add services to the container.
builder.Services.AddControllersWithViews();

//注入HttpContextAccessor必须要注入
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddHttpContextAccessor();

///使用cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();

//单独注入一个http
builder.Services.AddHttpClient();
builder.Services.AddSingleton<HttpHelper>();

//注入SQLSUGAR
SqlSugarContext.SqlSugarConnection(builder.Services, builder.Configuration);

//全局配置
GlobalContext.SystemConfig = builder.Configuration.GetSection("SystemConfig").Get<SystemConfig>();

//注册本地文件日志服务
builder.Logging.AddLocalFileLogger();

//全局错误处理
builder.Services.AddMvc(options =>
{
    options.Filters.Add<ExceptionGlobal>();
    options.Filters.Add<ValidateModelAttribute>();
});
builder.Services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);
builder.Services.AddControllersWithViews().AddNewtonsoftJson(c =>
{
    //设置时间格式
    c.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";

    //忽略循环引用
    c.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;

    //数据格式按照原样输出
    c.SerializerSettings.ContractResolver = new DefaultContractResolver();

    //忽略空值
    c.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
});

//DIRegister.AddDataService(builder.Services);
// 2. 配置CORS（允许前端跨域请求）
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins()  // 替换为你的前端地址
              .AllowAnyMethod()  // 允许所有HTTP方法（包括OPTIONS预检）
              .AllowAnyHeader()  // 允许所有请求头
              .AllowCredentials();  // 允许携带凭证
    });
});

// 3. 配置大文件上传限制
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 150 * 1024 * 1024;  // 150MB
    options.ValueLengthLimit = int.MaxValue;
});
Test.Retirement.Common.CfgHelper.YitIdHelper.SetIdGenerator(new IdGeneratorOptions()
{
    Method = 1,
    WorkerId = 1,
});
var app = builder.Build();
Test.Retirement.Common.CfgHelper.ServiceLocator.Instance = app.Services;

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

//开启访问静态文件/wwwroot目录文件，要放在UseRouting前面
app.UseStaticFiles();
string url = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads");
if (!Directory.Exists(url))
{
    Directory.CreateDirectory(url);
}

//静态文件处理
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(url),
    RequestPath = "/Uploads"
}
);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();