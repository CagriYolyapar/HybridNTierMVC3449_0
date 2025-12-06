using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Bll.ExtensionTutorials
{
    //Extension metotlar tanımlanmıs olan tiplerin icerisine dısarıdan entegre edilen metotlardır. 
    //Mesela string tipi C#'ta gömülü gelen bir tiptir ve biz istesek de icerisine müdahale edemeyiz...Ama dısarıdan istedigimiz metotları o tipe entegre edebiliriz..İşte bu şekilde oluşturulan metotlara extension metot denir...

    //Bir extension metot yaratabilmek icin kesinlikle static bir class'a ihtiyac vardır.

    //Sonra özel bir metot acmalıyız...İşte bu metot bizim hedefledigimiz string tipine entegre olacak metottur...

    //Bu özel metodun özel bir parametresi olmalıdır. Bu parametre this keyword'u ve hedeflenen tip kullanılarak verilir...Ve asla cagrılırken argüman almaz... BU parametreyi verdiginiz anda metot extension metot olur..Bundan sonraki parametreler gercekten argüman alır...
    public static class StringExtension
    {
        public static string CagrininBuyutmeMetodu(this string str,string veri)
        {
            return veri.ToUpper();
        }
    }
}
