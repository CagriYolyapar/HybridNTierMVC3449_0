using Microsoft.EntityFrameworkCore;
using Project.Bll.DependencyResolvers;
using Project.Bll.ManagerConcretes;
using Project.Bll.ManagerInterfaces;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContextService();
builder.Services.AddRepositoryService();
builder.Services.AddManagerService();


#region OnemliNotlar

//IOC container /DI container...Sizin calıstıgınız interface'ler tetiklendiginde middleware'in bunlar icin hangi yapıları instance'layacagınız belirleyen kurallar toplulugudur...

//builder.Services tarafındaki Scoped yöntemiyle DI container'e ekleme yapmak alınacak instance'in scope icerisinde ilgili tip kac kez gecerse gecsin bir kez alınacagını ve o scoped icin hep o  instance'in kullanılacagını beyan eder...

//Transient yöntemiyle DI container'a  ekleme yapmak ise o scope icerisinde ilgili tip kac kez bahsediliyorsa o kadar instance alınması demektir..Ister bu tipten request'te isterse response'da bahsedilsin fark etmez...Aynı action icerisinde 20 kez bile bahsediliyorsa 20 ayrı instance gönderilir

//Singleton ise bir kez instance alınır ve ram'de program kapanana kadar saklanır, garbage collector ona dokunmaz. Tabii ki bu kafanızı karıstırmasın COntroller hala dispose ediliyor. Ancak bu yöntemle alınan instance program kapanana kadar Ram'de kalır ve o tipten program icerisinde nerede bahsediliyorsa o instance kullanılır...

//Manager ve Repository durumlarında en saglıklısı AddScope'tur...


#endregion




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Category}/{action=GetCategories}/{id?}");

app.Run();


