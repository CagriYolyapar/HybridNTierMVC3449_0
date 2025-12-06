using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Dal.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.DependencyResolvers
{
    public static class DbContextResolver
    {
        public static void AddDbContextService(this IServiceCollection services)
        {
            //Bizim amacımız buradan UI tarafındaki configuration (yani appsettings.json'a) ulasmaktır.Cünkü veri tabanımızın ayaga kaldırılacagı adres orada söyleniyor...

            //Bizim .Net Core projelerindeki configuration dosyalarına ulasmamız icin öncelikle bir service provider'a ihtiyacımız vardır.

            ServiceProvider provider = services.BuildServiceProvider(); //Bu bahsettigimiz ServiceProvider nesnesini elde edebilmek icin services üzerinden bu metoda ulasıyoruz...

            //Burada dikkat ediniz IConfiguration tipi iki namespace'de de vardır sizin istediginiz Castle degil, Microsoft.Extensions.Configurations namespace'indedir..

            //Tabii ki burada bu configuration'in calısabilmesi icin UI katmanınızın set as startup olarak ayarlanması gerekir ona dikkat ediniz...
            IConfiguration configuration = provider.GetRequiredService<IConfiguration>();

            services.AddDbContext<MyContext>(opt => opt.UseSqlServer(configuration.GetConnectionString("MyConnection")).UseLazyLoadingProxies());
        }
    }
}
