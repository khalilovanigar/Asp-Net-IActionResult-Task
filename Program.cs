// See https://aka.ms/new-console-template for more information
using Lesson2_Middleware.Hosts.Concrete;

var host = new WebHost(27001);

host.UseStartUp<StartUp>();

host.Run();


#region   IActionResult Melumat 

/*

IActionResult -> Conroller’de yazilan action metodunun istifadeciye hansi nov cavab  gondereceyini bildiren interfeysdir
Bu interfeys muxtelif netice tiplerini ozunde birlesdirir

1.	ViewResult -> istifadeciye tam bir view(sehife) gondermek ucun istifade olunur. En cox istifade olunan IActionResult novudur ve saytin esas sehifelerinin acilmasini temin edir.

2.	PartialViewResult -> View’in yalniz bir hissesini qaytarmaq ucun istifade olunur. Adeten tekrar olunan hisseler(menu,folder) vey a dinamik yuklemeler ucun secilir.

3.	RedirectResult -> Istifadeci birbasa basga URL’e yonlendirilir. Controller ve ya Action adi yox,tam URL esasinda isleyir.

4.	RedirectToActionResult -> istifadecini basga bir Action’a yonlendirmek ucun istifade olunur. Daha tehlukesiz ve oxunaqlidir,cunki URL avtomatik formalasdirilir.

5.	RedirectRouteResult -> Evvelceden teyin olunmus route qaydalarina esasen yonlendirme aparir. Xususi routing istifade olunan layihelerde daha cox rast gelinir.

6.	JsonResult -> Melumati json formatinda qaytarir.Esasen AJAX sorgulari ve API’ler ucun istifade olunur.

7.	ContentResult -> Istifadeciye sade metn seklinde cavab gonderir. HTML vey a View istifade olunmur.

8.	FileResult ->  Istifadeciye fayl gondermek vey a yukletmek ucun istifade olunur. PDF,Sekil,Word ve diger fayl novlerini ehate edir.

9.	OkResult -> Sorgunun ugurla yerine yetirildiyini bildiren cavabdir  HTTP 200 Ok statusu qaytarir ve esasen API’lerde istifade olunur.

10. NotFoundResult -> sorgu edilen melumatin tapilmadigini bildirir. HTTP 404 Not Found statusunu qaytarir.

11. BadRequestresult -> istifadeci terefinden melumatin yanlis ve ya natamam oldugunu gosterir. HTTP 400 Bad Request statusu qaytarir.

12. UnauthorizedResult -> Istifadecinin sisteme giris icazesi olmadigini bildirir. HTTP 401 Unauthorized statusu ile isleyir.

13. StatusCodeResult -> istenilen HTTP status kodunu manual sekilde qaytarmaq ucun istifade olunur.Standart cavablarin kifayet etmediyi hallarda tetbiq olunur.

*/

#endregion