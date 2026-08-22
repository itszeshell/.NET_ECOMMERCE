using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Constants;
using Business.DependencyResolvers.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Caching;
using Core.Aspects.Autofac.Validation;
using Core.CrossCuttingConcerns.Validation;
using Core.Utilities.Business;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete; 
using Entities.DTOs;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Business.Concrete
{
    // Manager görürsen business katmanının somut sınıfı 
    public class ProductManager : IProductService
    {
        //bir iş sınıfı başka sınıfları newlemez 
        //InMemoryProductDal inMemoryProductDal = new InMemoryProductDal(); kullanmaz injection yaparız

        //Eğer new kullansaydın: ProductManager içindeki tüm new InMemoryProductDal() yazan yerleri tek tek silip new SqlServerProductDal() yapmak zorunda kalacaktın.
        //Interface kullandığın için: ProductManager sadece IProductDal interface'ine bağımlı.

        //Bu interface'i uygulayan(implement eden) her sınıfı çocuk oyuncağı gibi sisteme dahil edebilirsin.
       
        IProductDal _productDal; //ProductManager bir iş(Business) sınıfıdır.Onun görevi; ürün eklenirken fiyatı 0'dan büyük mü, stokta var mı gibi kuralları kontrol etmektir. 
                                 //Verinin veri tabanına mı, dosyaya mı yoksa buluta mı yazıldığıyla ilgilenmez, ilgilenmemelidir.
                                 //IProductDal _productDal; tanımı şunu söyler:
                                 //        "Ben ProductManager olarak veriye ulaşmak için bir aracıya (IProductDal) ihtiyaç duyuyorum.
                                 //        Bana bu kurallara uyan herhangi bir nesne verin, gerisine karışmam."
        ICategoryService _categoryService;
        public ProductManager(IProductDal productDal,ICategoryService categoryService) //consructor 
        {
            _productDal = productDal;  // burası çalıştığında consoledan gelen db erişim methodu (entity fraework /ınmemory ) neyse ona dönüşür
                                       // ve o methodun erişebildiği dbden veri çekmek ya da kullanıcı hangi methodları çağırırsa onları uygulamak için dbye pluglanır 
        
            _categoryService= categoryService;
            // ProductManagerda product değil de category tablosu ile işlem yapılacak methodlarda kullanmak istediğimizde categoryDal değil categoryServicei komple ekleriz
            // BİR MANAGER KENDİ TİPİ(ProductManager tipi product) DIŞINDA HİÇBİR TİPİN DAL INI İNJEKTE EDEMEZ SERVİSİ İNJEKTE ETMEK ZORUNDA
        }

        ////Burada product değil de category tablosu ile işlem yaparken 

        ///[SecuredOperation("product.add,admin")] --ŞİMDİLİK KAPALI
        //-------------------------------

        //Validation attribute eklemesi -- Methodun başına yazılır bu methodun bir yerinde bu kullanılacak anlamına gelir bunu devreye sokan --Autofac - AutofacBusinessModule
        //Peki nasıl bir validation yapacak kısmı validation aspectte belirli
        //ve nerede bu aspect çalışacağını da intercept methodlarında hangi methodu (OnBefore)  bu aspect kodu ile ezdiğimize göre belirleniyor
        // validation kuralları ve filtreleri de aspect içinde tutulan Validation Toolunu çağırarak uygulanır
        // toolun hangi filtreleri hangi nesneye uygulayacağı da toola param olarak verilen IValidator tipindeki validator classlarının(ProductValidator for product) içinde yazar

        // Ben business kodlarımda (add methodu içine yazacağım) validation işlemlerini yapan kodu burada yazmıyım bunu benim yazdığım Validation işlemi yapan aspectim yapsın  
        [ValidationAspect(typeof(ProductValidator))]
        [CacheRemoveAspect("IProductService.Get")] //Her şey int ile ilişkili o yüzden int göre filtreledik
                                                   //ürün ekleme işleminden sonra başarılı olursa get modlarından sadece ıproductserviceteki get içerenlerdeki cachi sil diye 
        //Validation servisi eklemesi -- Alltaki method için (onbeforada yazdık interceptoru oyüzden )productvalidator classındaki kuralları kullanarak validation yap dedik
        // Bu servisin çalışması için de Autofac Ioc deki kodu kullandık --> AutofacBussinessModule interceptorlaı aktive ediyor Productmanager için yoksa servis çalışmaz!!!!
        public IResult Add(Product product)
         //BUSİNESS CODES 
        //Eğer Result sınıfının içinde newResult() içindeki  değerler sabit olsaydı, Result sınıfının içine başarı mesajını dinamik bir şekilde dışarıdan alacak şekilde tasarlamasaydık
        // Kategori eklediğinde de "Ürün eklendi" diyecekti.
        // hatta ProductManager içinde Delete metodu çalışır.Kullanıcıyı silersin ama işlem işlem başarılı gerçleştiği için true döner success kısmı ve  ekrana yine "Ürün eklendi"(success mesajı ) yazar.

        //İşlemin başarılı olup olmadığına, ya da ekrana ne mesaj yazılacağına karar verecek olan tek yer Business (İş) Katmanıdır. Çünkü kuralları koyan ve kontrol eden katman odur.
        //Örneğin ;
        //1. İş kuralları burada kontrol ediliyor
        //if (product.UnitPrice < 0)

        //{
        // Başarısızlık durumuna Business katmanı karar verdi ve mesajı yazdı:
        //    return new Result(false, "Ürün fiyatı 0'dan küçük olamaz!");
        //}

        //_productDal.Add(product);

        // Başarı durumuna ve mesajın ne olacağına yine Business karar verdi:
        //return new Result(true, "Ürün eklendi");  

        // Bu sayede aynı result nesnesi için iki farklı değer dönebilir  console a işlem sonucu olarak 

        {
            //if (product.ProductName.Length < 2)
            //{
            //    return new ErrorResult(Messages.ProductNameInvalid); //defaut false ekler 
            //}

            /////////


            //// Validation işlemlerini  bir toola çevirip  yukarıdaki kodu Validation Tooluna çevirip tüm entitylerde kullanılabiir hale getirirsek product için kullanımı -->

            // ValidationTool.Validate(new ProductValidator(), product); //ProductValidator nesnesi içindeki (Rulefor tanımmları) tüm o NotEmpty(), GreaterThan(0) kuralları kontrol için Validation tooluna verilir -->
            //Bunu da bir tooldan validation servisine çeviririz --> [ValidationAspect(typeof(ProductValidator))] (Add methodunun başına yazarız)

            ///-----BUSİNESS CODES---   

            // -- burada bir iş kodu yazsak category başına 10 üründen fazla olmasın diye method öncesi kontrol ve filtre uygulasak -->

            //////var result = _productDal.GetAll(p => p.CategoryId == product.CategoryId).Count;
            //////if (result >= 10)
            //////{
            //////    return new ErrorResult(Messages.ProductCountOfCategoryError);
            //////}

            //--> bunu buraya yazamayız
            //
            //çünkü aynısı update methodunda da kullanılmalı oraya da yazmak zourunda kalırız kendimizi tekrar etmiş oluruz NOT CLLEAN !!
            //NAPMALIYIZ? bu class içinde birden fazla methodda kullanmak istediğimiz iş parçacığını ayrı bir method olarak yazarız(private)

            //if (CheckIfProductCountOfCategoryCorrect(product.CategoryId).Success) //1. iş parçacığı
            //{

            //    if (CheckIfProdutNameExists(product.ProductName).Success) //2. iş parçacğı 
            //    {

            //        _productDal.Add(product);

            //        return new SuccessResult(Messages.ProductAdded); //default true ekler method paramına

            //        //new Result() yazdık; çünkü soyut nesneden çıkıp, o kapıdan kullanıcıya gerçekten RAM'de yer kaplayan canlı bir sonuç nesnesi (hata ,başarılı gibi )göndermemiz gerekiyordu.
            //    }
            //}
            //return new ErrorResult();

            //Ama biz hem add hem update methodunda örn kullanılırız ya da başka katmanlarda (Ama bunları da sonra toplayıp bir iş motoru haine getiririz core katmanında
            //çünkü ıresult hepsi result classı da coreda tanımlı biz onu kullanıyoruz iş parçaçıklarımızda (business katmanında da yapılabilirdi))
            //İş motorunu nasıl kullanırız (hala iş parçacıkları bu class içinde tanımlı sadece unutma )
            //-->

            IResult result = BusinessRules.Run(CheckIfProdutNameExists(product.ProductName), CheckIfProductCountOfCategoryCorrect(product.CategoryId),CheckIfCategoryLimitExceeded());

            if (result != null) // resultın içi boş değilse iş motoru filtresine takılmış, geçemediği bir kural var o kuralı  result olarak return eder (hata verir add yapmaz) 
            {
                return result;  
            }

            _productDal.Add(product);

            return new SuccessResult(Messages.ProductAdded); //default true ekler method paramına

           
        }




        [CacheAspect] //key value pair 
        public IDataResult<List<Product>> GetAll()
        {
            if (DateTime.Now.Hour == 6)
            {
                return new ErrorDataResult<List<Product>>(Messages.MaintenanceTime);
            }

            //return new DataResult<List<Product>(_productDal.GetAll(),true,"Ürünler listelendi") // (döndürdüğüm data , işlem sonucu ,messaj)
            return new SuccessDataResult<List<Product>>(_productDal.GetAll(), Messages.ProductListed);
        }

        public IDataResult<List<Product>> GetAllByCategoryId(int id)
        {
            return new SuccessDataResult<List<Product>>( _productDal.GetAll(p => p.CategoryId == id));
        }
        [CacheAspect]
        public IDataResult<Product> GetById(int ProductId)
        {
            return new SuccessDataResult<Product>(_productDal.Get(p=>p.ProductId==ProductId)); // _productdal ile ilgili kullanıcıdan gelen  ıproductdal katmanına bağlanarak ilgili dbdeki product tableına eriş
                                                               // eriştiğin product tableında kullanıcının verdiği ProductId ile eşlesen p.ProductId li ürünü getir 
        }

        public IDataResult<List<Product>> GetByUnitPrice(decimal min, decimal max)
        {
            return new SuccessDataResult<List<Product>>(_productDal.GetAll(p => p.UnitPrice >= min && p.UnitPrice<=max ));
        }

        public IDataResult<List<ProductDetailDto>> GetProductDetails()
        { 
            if (DateTime.Now.Hour == 23)
            {
                return new ErrorDataResult<List<ProductDetailDto>>(Messages.MaintenanceTime);
            }

        
            return new SuccessDataResult<List<ProductDetailDto>>( _productDal.GetProductDetails());
        }


        public IResult Update(Product product)
        {
            throw new NotImplementedException();
        }


        //
        private IResult CheckIfProductCountOfCategoryCorrect(int CategoryId ) // Burada parametre olarak product da verilebilir ama diğer methodların içinde kullanırken methoda zaten
                                                                             // product param verliyor bu iş parçacığı old için methoda gelen productın sadece categIdsini bu param olarak alabilir
                                                                             // (product da yazılabilirdi)
         //private çünkü sadece bu classta kullanılacak bir iş parçacığı
         //birden fazla classta kullanılacaksa public YAPMA çünkü o zaman bir servis olur IProductService e ekle mesela
         //Iresult olma sebebi de method ne döndürdüğüne göre biz ErrorResult döndürebilmek istyorusak Iresult olmalı , string döndürüyosak string olmalı method
        {
            var result = _productDal.GetAll(p => p.CategoryId == CategoryId).Count;
            if (result >= 100000)
            {
                return new ErrorResult(Messages.ProductCountOfCategoryError);
            }
            return new SuccessResult(); //bunu boş geçiyoruz çünkü koşul sağlanmışş hata yok devam etsin ekstra bir şey fırlatmasına gerek yok 

        }
       
        private IResult CheckIfProdutNameExists(string productName)
        {
            var result = _productDal.GetAll(p => p.ProductName == productName).Any(); //any getall sorgusu ile eşleşen öğe var mı kontrol eder(any bool çalışır)
            if (result) //result==true ile aynı bu
            {
                return new ErrorResult(Messages.ProductNameAlreadyExists);
            }
            return new SuccessResult(); //bunu boş geçiyoruz çünkü koşul sağlanmışş hata yok devam etsin ekstra bir şey fırlatmasına gerek yok 

        }

        private IResult CheckIfCategoryLimitExceeded() // ProductManagera ICategoryService injekte ettik bu yüzden _categoryService.GetAll() dediğinde, istek CategoryManager'a gider.
                                                        //CategoryManager kendi içindeki tüm güvenlik, doğrulama ve iş kurallarını işletir; eğer kategori kurallara uygunsa sana sonucu döner.
        {
            var result = _categoryService.GetAll();
            if (result.Data.Count > 15)
            // ProductManager'ın içindesin ve elinde _productDal nesnesi var. Bu nesne IEntityRepository<Product> arayüzünden türediği için filtreli GetAll(p => ...) metoduna doğrudan sahip.
            // Bu yüzden kuralı yazarken _productDal.GetAll(p => p.ProductName == productName) diyerek filtre uygulayabiliyorsun. Ama burada ICategoryService var 
            //Sen _categoryService.GetAll() dediğinde, CategoryManager içindeki o parantezi boş olan, filtre kabul etmeyen metodu çağırmış oluyorsun.
            //_categoryService sana kendi arkasındaki _categoryDal'ı doğrudan koklatmıyor,(onu kullansan lambda ile filtrelerdin ) ama
            //"Bir manager, başka bir tablonun veri erişim katmanına (Dal) değil, o tablonun iş mantığı katmanına (Service) bağımlı olmalıdır.
            //Yoksa db erişim tipine bağımlı olur.Kategorinin veri tabanına nasıl kaydedildiği, hangi ORM'i (Entity Framework, Dapper vb.) kullandığı ProductManager'ın umurunda olmamalıdır. )
            {
                return new ErrorResult(Messages.CategoryLimitExceed);
            }
            return new SuccessResult();
            //DIY 
            //Diyelim ki bir kategorinin var olup olmadığını kontrol eden 4 satırlık bir iş kuralı kodun var.
            //Eğer ProductManager içinde ICategoryDal kullanırsan, o 4 satırlık kontrol kodunu mecburen ProductManager içerisine de yazmak zorunda kalırsın.
            //İleride kategori kontrol mantığı değiştiğinde, gidip hem CategoryManager'ı hem de ProductManager'ı tek tek güncellemen gerekir.
            //Ama ICategoryService kullanırsan, kural sadece CategoryManager içinde durur, sen sadece o servisi çağırırsın.

        }
    }
}
