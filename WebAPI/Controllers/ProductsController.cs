using Business.Abstract;
using Business.Concrete;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;


namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class ProductsController : ControllerBase
    {
        //loosely coupled zayıf bağımlı artık somut productmanager classına değil ıproductservice abst ına bağlıyız 
        // ama burada sorun bir somut classı newlemiyoruz nesne üretmiyoruz (const bak ) onun yerine 
        //IoC Container --- Inversion of Control
        // IoC prensibi diyor ki: "Bir sınıf, ihtiyaç duyduğu diğer sınıfları (bağımlılıkları) kendisi newlemesin (oluşturmasın).
        // Kontrolü onun elinden alalım. İhtiyacı olan nesne, ona dışarıdan hazır olarak verilsin."
        IProductService _productService;

        public ProductsController(IProductService productService)
        {

            //Geleneksel yazılımda, bir sınıf başka bir sınıfın metotlarını kullanmak istediğinde, o sınıfın bir nesnesini (newleyerek) kendisi oluşturur.
            //Kontrol tamamen o sınıfın elindedir.// KONTROL BURADA: Controller, hangi productmanagerıı kullanacağına KENDİSİ karar veriyor ve bağımlı oluyor.
            //normalde bu yapının çalışması için newlenmesi lazım _productService =new ProoductManager() dersek çalışırdı (IoC kullanmadan)
            // ileride bir gün productmanagerı başka bir productmanager ile değiştirmek istesen buranın da elle değiştirilmesi lazım  
            _productService = productService;
            //IoC kullanınca çalışır neden??
            //Artık ProductsController sınıfı arkada ProductManager mı çalışıyor, yoksa başka bir şey mi bilmiyor ve ilgilenmiyor.
            //Kontrol tamamen controller'ın elinden çıktı.(Program.cs dosyasında)
        }

        [HttpGet ("getall")] // Bunun için postmande http://localhost:5026/api/products/getall  kullandık 



        //public IDataResult<List<Product>> Get()
        //{
        //    ////bu şekilde productmanager a bağımlı bir dependncy chain oluştu ve bunu kırmak için const injection yapabiliriz (_productService )
        //    //IProductService productService = new ProductManager(new EfProductDal()); //productmanager ıproductservice refi tutabiliyo eşitliğin soluna Productmanager da versek aynısı olurdu 

        //    var result = _productService.GetAll(); //getall bir dataresult döndürüyo o yüzden bunu bir değişkene(result adında) datayı return edebilmek için 
        //    return result;
        //}

        public IActionResult GetAll() //buradaki getall controllerda tanımlı keyfi bir isimlendirme alttaki ise productmanagerda tanımlı db işlemi yapan getall aynı değil 
        {
            var result = _productService.GetAll();
            if (result.Success)
            {
                return Ok(result); //Http 200 döner ve datayı , mesajı ve true döner 
            }
            return BadRequest(result); // http 400 döner (errordataresult taki ) datayı  null, false hata mesajını döner 
        }

        [HttpPost("add")]

        public IActionResult Add(Product product) // postmanden gelen product nesnesi olamlı neden ??
                                                   // _productService kullandığı Iproductservicede tanımlı Add methodu PRoduct tipinde bir nesne parametre istiyor
        {
            var result = _productService.Add(product);
            if (result.Success==true) // result.Succes ile aynı 
            {
                return Ok(result); // "success": true  "message": "Ürün eklendi"döndü 
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid")] //birden fazla get ya da post isteği olması durumunda multiple endpoiint oluyor o yüzden get çalışmaz 
                  // alias veya id atayarak sorun çözülür 

        public IActionResult GetById( int id ) //Get içine yazılan ıproductservicede tanımlı getbyıd methodunun aldığı parametre olmalı 
                                               // burada 1 productidli ürünü get etmek için postmande http://localhost:5026/api/products/getbyid?id=1 kuşşandık
                                               // postmande urle id vermezse null ama true  döner çünkü int parametre alması lazım  GetById methodu tek bir product dönebilir 
        {
            var result = _productService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
