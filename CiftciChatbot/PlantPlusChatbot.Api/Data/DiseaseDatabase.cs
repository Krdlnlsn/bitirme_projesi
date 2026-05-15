namespace PlantPlusChatbot.Api.Data;

/// <summary>
/// Bir hastalığın çiftçi dostu Türkçe yanıt setini tutar.
/// Python'daki DISEASE_DB değerlerinin C# karşılığı.
/// </summary>
public class DiseaseInfo
{
    public string Title  { get; init; } = string.Empty;
    public string Durum  { get; init; } = string.Empty;
    public string Cozum  { get; init; } = string.Empty;
    public string Neden  { get; init; } = string.Empty;
    public string Ilac   { get; init; } = string.Empty;
}

/// <summary>
/// Hastalık bilgi bankası ve etiket normalizasyon haritası.
/// Python'daki DISEASE_DB ve TAG_MAPPING sabitlerinin C# karşılığı.
/// </summary>
public static class DiseaseDatabase
{
    // ─── Etiket Normalizasyon Haritası (TAG_MAPPING) ────────────────────────
    public static readonly IReadOnlyDictionary<string, string> TagMapping =
        new Dictionary<string, string>
        {
            ["Bacterial_spot_tomato_yeni"]                             = "Tomato_Bacterial_spot",
            ["Early_blight_tomato_yeni"]                              = "Tomato_Early_blight",
            ["Late_blight_tomato_yeni"]                               = "Tomato_Late_blight",
            ["Leaf_Mold_tomato_yeni"]                                  = "Tomato___Leaf_Mold",
            ["Leaf_Mold_tomato_yrni"]                                  = "Tomato___Leaf_Mold",
            ["Septoria_leaf_spot_tomato_yeni"]                         = "Tomato_Septoria_leaf_spot",
            ["Spider_mites Two-spotted_spider_mite_tomato"]            = "Tomato_Spider_mites_Two_spotted_spider_mite",
            ["Target_Spot_tomato_yeni"]                                = "Tomato__Target_Spot",
            ["Tomato_Yellow_Leaf_Curl_Virus_yeni"]                     = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Tomato__Tomato_YellowLeaf__Curl_Virus"]                  = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Tomato_mosaic_virus_yeni"]                               = "Tomato__Tomato_mosaic_virus",
            ["Tomato___Tomato_mosaic_virus"]                           = "Tomato__Tomato_mosaic_virus",
            ["Tomato_healthy"]                                         = "Tomato___healthy",
            ["tomato_healthy_yeni"]                                    = "Tomato___healthy",
            ["Tomato___Spider_mites Two-spotted_spider_mite"]          = "Tomato_Spider_mites_Two_spotted_spider_mite",

            // ─── Ana API'den (Port 5089) Gelen Türkçe İsim Eşleştirmeleri ───
            ["Biber - Bakteriyel Leke"]                                = "Pepper__bell___Bacterial_spot",
            ["Biber - Bakteriyel Leke (Test)"]                         = "PepperDiseaseTest",
            ["Biber - Sağlıklı"]                                       = "Pepper__bell___healthy",
            ["Patates - Erken Yanıklık"]                               = "Potato___Early_blight",
            ["Patates - Geç Yanıklık"]                                 = "Potato___Late_blight",
            ["Patates - Sağlıklı"]                                     = "Potato___healthy",
            ["Patates - Adi Uyuz"]                                     = "common_scab_patato_yeni",
            ["Patates - Fiziksel Hasar (Kesik)"]                       = "cut_patato_yeni",
            ["Patates - Kuru Çürüklük"]                                = "dry_rot_patato_yeni",
            ["Patates - Gangren"]                                      = "gangrene_patato_yeni",
            ["Domates - Bakteriyel Leke"]                              = "Tomato_Bacterial_spot",
            ["Domates - Erken Yanıklık"]                               = "Tomato_Early_blight",
            ["Domates - Geç Yanıklık"]                                 = "Tomato_Late_blight",
            ["Domates - Yaprak Küfü"]                                  = "Tomato___Leaf_Mold",
            ["Domates - Septorya Yaprak Lekesi"]                       = "Tomato_Septoria_leaf_spot",
            ["Domates - İki Noktalı Kırmızı Örümcek"]                  = "Tomato_Spider_mites_Two_spotted_spider_mite",
            ["Domates - Hedef Leke"]                                   = "Tomato__Target_Spot",
            ["Domates - Sarı Yaprak Kıvırcıklığı Virüsü"]               = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Domates - Mozaik Virüsü"]                                = "Tomato__Tomato_mosaic_virus",
            ["Domates - Külleme"]                                      = "powdery_mildew_tomato_yeni",
            ["Domates - Sağlıklı"]                                     = "Tomato___healthy",
        };

    // ─── Hastalık Bilgi Bankası (DISEASE_DB) ────────────────────────────────
    public static readonly IReadOnlyDictionary<string, DiseaseInfo> Diseases =
        new Dictionary<string, DiseaseInfo>
        {
            // BİBERLER
            ["Pepper__bell___Bacterial_spot"] = new DiseaseInfo
            {
                Title = "Biber - Bakteriyel Leke Hastalığı",
                Durum = "Biberlerin yapraklarında ve üzerinde su yemiş gibi duran minik, koyu renkli lekeler görünüyor. Mahsulünüz şu an enfeksiyon altında, yapraklar sararmaya ve dökülmeye başlayabilir.",
                Cozum = "Zarar görmüş yaprakları bitkiden koparıp tarladan/seradan uzağa götürün, orada yakın veya imha edin. Gelecek sene için tohumlarınızı güvenilir yerlerden, sertifikalı olarak alın.",
                Neden = "Bu duruma tarlaya sızan veya tohumdan gelen inatçı bir bakteri (Xanthomonas) yol açmış. Bu bakteri rutubeti ve suyu çok sever, muhtemelen sulama yaparken yapraklar ıslak kaldığı için ortam bulmuş.",
                Ilac  = "Hastalığı durdurmak için vakit kaybetmeden zirai ilaç bayinizden 'Bakır içerikli' bir tarım ilacı (Bakterisit) alıp üzerindeki tarife göre bitkiye sıkmalısınız."
            },
            ["PepperDiseaseTest"] = new DiseaseInfo
            {
                Title = "Biber - Bakteriyel Leke (Örnek Test Kaydı)",
                Durum = "Yapraklarda ve ürününüzde siyah şüpheli noktalar görülüyor.",
                Cozum = "Aşırı sulamadan kaçının. Hasta dalları hemen budayıp uzaklaştırın.",
                Neden = "Tarlada veya serada bakteriyel bir enfeksiyon başlamış.",
                Ilac  = "Hafif dozlu bakırlı ziraat ilaçları işinizi görecektir."
            },
            ["Pepper__bell___healthy"] = new DiseaseInfo
            {
                Title = "Biber - Sağlıklı",
                Durum = "Ustacım maşallah, biberleriniz gayet dinç ve pırıl pırıl görünüyor. Şimdilik hiçbir sorun yok.",
                Cozum = "Sulamanıza ve bakımınıza alıştığınız düzende aynen devam edin. Bitkinin neşesi yerinde.",
                Neden = "Güzel ve planlı bakım, temiz toprak ve sağlam tohum.",
                Ilac  = "Hiçbir ilaca gerek yok. Keyfini çıkarın, bol bereketli olsun!"
            },

            // PATATESLER
            ["Potato___Early_blight"] = new DiseaseInfo
            {
                Title = "Patates - Erken Yanıklık (Mantari Leke)",
                Durum = "Özellikle alt taraftaki yaşlı yapraklarda hedef tahtasına benzeyen halka halka kahverengi lekeler başlamış.",
                Cozum = "Sulamanızı dengeli yapın, tarlada geçmiş yıllardan kalan hastalıklı patates artığı bırakmamaya özen gösterin. Azotlu gübreyi gereğinden fazla vermeyin.",
                Neden = "Bitkileriniz bir şekilde strese girmiş olabilir. Stresli dönemde hemen fırsat bilen bir mantar bu lekeleri yapar.",
                Ilac  = "Ziraatçinizden 'Erken Yanıklık' için olan mantar ilaçlarından (Fungisit) temin edip uygulamaya başlayabilirsiniz."
            },
            ["Potato___Late_blight"] = new DiseaseInfo
            {
                Title = "Patates - Geç Yanıklık (Mildiyö Hastalığı)",
                Durum = "Durum ciddi. Yaprakların uçları haşlanmış gibi kararıp lekelenmiş. Yaprağın arkasına bakarsanız beyazımsı bir küf tabakası görebilirsiniz.",
                Cozum = "Bu hastalık bir düştü mü tarlayı sarar. Sağlıklı görünenleri kurtarmaya çalışmalıyız. Hastalıklı patatesleri sakın ambarda sağlıklı olanlarla yan yana koymayın.",
                Neden = "Tarla fazlasıyla nemli kalmış ya da havalar serin ve puslu gitmiş. Mildiyö mantarı böyle puslu havalarda fırtına gibi yayılarak buna sebep olur.",
                Ilac  = "Hiç vakit kaybetmeyin! Hemen acilen ziraat bayinizi arayıp sistemik etkili (bitkinin içine işleyen) mildiyö ilacı ile tüm tarlayı ilaçlayın."
            },
            ["Potato___healthy"] = new DiseaseInfo
            {
                Title = "Patates - Sağlıklı",
                Durum = "Bereketli olsun, patateslerinizin maşallahı var. Tarlanız gayet sağlıklı.",
                Cozum = "Yabani ot temizliğine ve düzenli sulamaya devam edin. Göllendirme yapmamaya çalışın.",
                Neden = "Kullandığınız tohum temizmiş, toprak bakımını da iyi yapmışsınız.",
                Ilac  = "Hastalıklardan koruyucu genel ilaçlamalar dışında ekstra bir zehir vermenize şu an hiç gerek yok."
            },
            ["common_scab_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates - Adi Uyuz Hastalığı",
                Durum = "Patatesin kabuğu pütür pütür olmuş, yara kabuğu bağlamış gibi görünüyor.",
                Cozum = "Patatesleri ektiğiniz toprak fazla kireçli olabilir, kireçli gübrelerden uzak durun. Seneye ekim yaparken patates yumruları olgunlaşma döneminde toprağı susuz bırakmayın.",
                Neden = "Bu sorunu kuru ve sıcak, çok kireçli topraklarda uyanan bir toprak bakterisi oluşturur.",
                Ilac  = "Uyuzun doğrudan yeşil aksama atılacak bir ilacı yoktur. Toprağın suyunu dengede tutmak ve temiz/sertifikalı tohum seçmek asıl ilaçtır."
            },
            ["cut_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates - Fiziksel Hasar (Kesik/Yara)",
                Durum = "Patateslerde mekanik kesikler ve darbe izleri tespit ettim.",
                Cozum = "Ayıklama yaparken yaralı patatesleri ayrı bir yere koyun. Ambara sağlam patateslerin yanına girmemelerine dikkat edin ki sağlamları da çürütmesin.",
                Neden = "Hasat esnasında çapa veya makine hasarı ya da taşınırken çuvalların sert yerlere çarpması sebebiyle oluşmuş.",
                Ilac  = "İlaca gerek yok. İşçi ve makine hızına, hasattaki özene dikkat etmek yeterli."
            },
            ["dry_rot_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates - Kuru Çürüklük",
                Durum = "Patatesin üzerinden içeriye doğru göçmüş, buruşuk ve kahverengi kurumuş çürükler görülüyor.",
                Cozum = "Depoladığınız ambarın serin, havadar ve çok nemli olmadığına emin olun. Yumruları içeri taşırken zedelemeyin.",
                Neden = "Muhtemelen hasat veya nakliye sırasında patates kabuğunda ince yaralar oluştu ve mantarlar o aradan sızdı.",
                Ilac  = "Ambarı ve depoları hasattan önce iyice dezenfekte etmeniz gerekiyor. Çürüyenleri hemen sahadan uzaklaştırın."
            },
            ["gangrene_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates - Gangren Hastalığı",
                Durum = "Patatesin üzerinde sanki baş parmakla sertçe basılıp çöktürülmüş gibi koyu, çürük lekeler başlamış.",
                Cozum = "Söktüğünüz patatesleri çok soğuk ve ıslak depolara koymayın. Yaraların kabuk bağlaması için önce biraz ılık ortamda beklemeleri gerekir.",
                Neden = "Soğuk ve rutubetli depolar hastalığı tetiklemiş. Bir de toplamada vurulan darbeler buna vesile olmuş.",
                Ilac  = "Depoya almadan önce koruyucu (fungisit) bir ilaçlı sudan geçirmek -ilaçlamak- işe yarayabilir. Ziraatçinize depolama ilacı sorun."
            },

            // DOMATESLER
            ["Tomato_Bacterial_spot"] = new DiseaseInfo
            {
                Title = "Domates - Bakteriyel Leke",
                Durum = "Hem yapraklarda hem meyvede küçük, siyah, genelde etrafı sarımsı halkalı kabuklar oluşmaya başlamış.",
                Cozum = "Hastalıklı domatesleri ve lekeli dalları alıp derhal tarladan atın. Bir dahaki sefere damla sulama hortumları kurun, suyu yukardan köpürtmeyin. Bitkiler birbirine değmeyecek şekilde havadar kalmalı.",
                Neden = "Sürekli ıslaklık ve sıçrayan çamurlu damlalarla uçuşan bir bakteri hastalığı bu.",
                Ilac  = "Bakır hammaddeli bakteriyel ilaçlarla belli aralıklarla koruyucu ilaçlama yapmak şarttır."
            },
            ["Tomato_Early_blight"] = new DiseaseInfo
            {
                Title = "Domates - Erken Yanıklık",
                Durum = "Alt katlardaki yaşlı yapraklarda yuvarlak, iç içe geçmiş kurumuş halkalar var. Alt yapraklar sararmış durumda.",
                Cozum = "Güneşin ve rüzgarın aralara girebilmesi için bitkinin alt yapraklarını sertleşmiş yerlerden dikkatlice budayın. Toprağa saman veya siyah naylon (malç) çekerek otla teması kesin.",
                Neden = "Bitkiler susuzluk, aşırı meyve yükü veya besinsizlik gibi sebeplerle zayıf düştüğü için havada uçuşan Erken Yanıklık mantarına yenik düşmüş.",
                Ilac  = "Önce budamayı yapın, ardından hava sirkülasyonu oluştuktan sonra bakırlı / mancozeb tipi mantar ilaçlarıyla koruma yapabilirsiniz."
            },
            ["Tomato_Late_blight"] = new DiseaseInfo
            {
                Title = "Domates - Geç Yanıklık (Mildiyö Hastalığı)",
                Durum = "Dikkat! Domatesinizdeki sıcak suyla haşlanmış gibi grimsi, yeşil lekeler yayılıyor. Bu lekeler hızla kuruyup yanacaktır.",
                Cozum = "Bu hastalık can yakar, tüm tarlaya sıçramadan hasta ağaçları hemen söküp seradan ya da tarladan uzaklaştırıp yakın. Asla geri dönüşüme veya kompost içerisine atmayın.",
                Neden = "Özellikle geceleri serin, gündüzleri yağışlı ve çok nemli geçen havalarda mantar büyük bir fırtına gibi hızla tarlaya yayılır.",
                Ilac  = "Bir saniye bile beklemeden, domates mildiyösüne karşı özel, çok etkili sistemik bir fungisit ilacı alın ve tüm tarlayı yıkar gibi ilaçlayın."
            },
            ["Tomato___Leaf_Mold"] = new DiseaseInfo
            {
                Title = "Domates - Yaprak Küfü Hastalığı",
                Durum = "Yaprakların üst kısımlarında sarımtırak soluk lekeler var, alt kısımlarını çevirip bakarsanız kahverengi bir küf-toz tabakası görürsünüz.",
                Cozum = "Seradaysanız hemen havalandırmaları sonuna kadar açıp nemi azaltın. İçerideki havanın değişmesi şart.",
                Neden = "Havasızlık ve sera içindeki aşırı nem bu mantarın en sevdiği ortamdır.",
                Ilac  = "Kükürt ihtiva eden yaprak küfü ilaçlarını tarife uygun şekilde kullanabilirsiniz."
            },
            ["Tomato_Septoria_leaf_spot"] = new DiseaseInfo
            {
                Title = "Domates - Septorya Leke Hastalığı",
                Durum = "Yapraklarda ortası gri, kenarı siyah küçük küçük çok fazla nokta var.",
                Cozum = "Fıskiye veya hortumla yapraklara su sıçratmadan dipten sulama yapın. Aşırı yağışlar bu sıralar bunu coşturmuştur. Birbirine giren alt dalları budayın.",
                Neden = "Yağışlı ve aşırı nemli hava. Topraktaki su damlaları sıçradıkça mantarı yukarı doğru taşır.",
                Ilac  = "Tarım ilacı bayinize Septorya lekeleri için mantar ilacı sorun, bakırlılar yine burada iş yapacaktır."
            },
            ["Tomato_Spider_mites_Two_spotted_spider_mite"] = new DiseaseInfo
            {
                Title = "Domates - Kırmızı Örümcek Zararlısı",
                Durum = "Ah usta, yaprak uçlarına ve altlarına bir büyüteçle veya yakından bakarsanız çok ince ağlar görürsünüz. Bitkinin beti benzi atmış, yapraklar sararmış gibi.",
                Cozum = "Tarla etrafındaki veya sera içindeki tüm sert kafalı yabancı otları yolun, bu zararlılar oradan atlar. Toz kalkmasını önleyin, örümcek tozu ve kuraklığı sever.",
                Neden = "Kurak ve tozlu sıcaklıklar kırmızı örümcek zararlısının böceklerinin en rahat ürediği zamandır. Yaprağın suyunu emerler.",
                Ilac  = "Özel akar (örümcek) öldürücü ilaçlar kullanmanız şarttır (Akarisit sınıfı ilaçlar). Sulu kükürt atmak da bazen popülasyonu kırmaya yardımcı olur."
            },
            ["Tomato__Target_Spot"] = new DiseaseInfo
            {
                Title = "Domates - Hedef Leke Hastalığı",
                Durum = "Yapraklar üzerinde iri iri, hedef tahtasına benzeyen halkalı oldukça koyu kahverengi lekeler var.",
                Cozum = "Seranızı sürekli havalandırın. Eğer naylon altından damlama su sızıyorsa onarın, ortam kurumalı.",
                Neden = "Geceleri oluşan çiğ ve sera içerisindeki yoğun sis tabakası bu mantarı güçlendirdi.",
                Ilac  = "Pas ve erken yanıklık için alınan ruhsatlı tarım ilaçları, hedef lekede de mantarı kurutacaktır."
            },
            ["Tomato___Tomato_Yellow_Leaf_Curl_Virus"] = new DiseaseInfo
            {
                Title = "Domates - Sarı Yaprak Kıvırcıklığı Virüsü (TYLCV)",
                Durum = "Çok üzücü bir durum, bitki bodur kalmış, sürgün vermiyor. Üst yaprakları fincan gibi yukarı kıvrılmış ve sararmış gözüküyor.",
                Cozum = "Bu bir virüstür. Hemen kıyıp o ağacı köküyle çıkarın ki diğerlerine geçmesin. Sağlamlara geçmemesi adına bitkiye musallat olmuş Beyaz Sinek ile mücadele etmelisiniz.",
                Neden = "Bu virüsü kendi kendine bulaşmaz, tarlada uçuşan ufacık beyaz sinekler hastalıklı bitkiden sağlamına sokarak bulaştırır.",
                Ilac  = "Maalesef virüs bulaşan bitkinin şifası/ilacı yoktur! Beyaz sineklere (vektör) karşı sarı yapışkan tuzaklar gerin ve beyaz sinek ilaçları ile sağlam ağaçlarınızı savunun."
            },
            ["Tomato__Tomato_mosaic_virus"] = new DiseaseInfo
            {
                Title = "Domates - Mozaik Virüsü",
                Durum = "Yaprakların üzerinde açık yeşil, koyu yeşil parçalı yapboz gibi mozaik desenleri oluşmuş. Aynı zamanda yaprak şekilleri de incelip tuhaflaşmış.",
                Cozum = "İşçi makasları ve elleri iyice çamaşır suyu/sabunlu sularla dezenfekte olsun. Hasta ve şüpheli ağaçların hepsini yolup gömün.",
                Neden = "Bulaşık (hastalıklı) tohum kullanılması ya da tarlada çalışanların kirli alet/ellerle bitkileri budaması yüzünden olur. Hatta tarlada sigara içen ustanın ellerinden geçme ihtimali bile yüksektir.",
                Ilac  = "Virüslerin kimyasal bir ilacı veya ilacını sıkayım düzelsin durumu maalesef yok. Tek kesin yol temizlik (hijyen), sağlam tohum ve hastaları iptal etmektir."
            },
            ["powdery_mildew_tomato_yeni"] = new DiseaseInfo
            {
                Title = "Domates - Külleme",
                Durum = "Yaprakların üzerine fırıncı çırağı tezgaha un dökümüş gibi beyaz, pudra formunda tozlu tabakalar çökmüş.",
                Cozum = "Ekim sıklığınız çok dar ise ileriki yıllarda arasını biraz daha açın rüzgar işlesin. Yaprak aralarının dolmasına izin vermeyin.",
                Neden = "Kurak geçen gündüzlerin arkasından nemli geceler gelmesi külleme mantarını hortlatır.",
                Ilac  = "Kükürt tozları veya sıvı kükürt, külleme konusunda ustadır, hem ucuza hem de etkili şekilde sorunu çözer."
            },
            ["Tomato___healthy"] = new DiseaseInfo
            {
                Title = "Domates - Sağlıklı",
                Durum = "Harika, maşallah. Domatesinizin yaprakları koyu yeşil, uçları sivri ve diriliği yerinde. Gözle görünür hiçbir sıkıntı sezmedim.",
                Cozum = "Bugüne kadar nasıl bakıyorsanız aynen o tarz bakmaya, çok boğmadan sulamaya devam edin.",
                Neden = "Toprağınızdaki zenginlik ve sizin vaktinde verdiğiniz sular sonucunda harika bir yetişme tablosu ortada.",
                Ilac  = "Müsterih olun, zehir veya ekstra ilaç sıkmaya şu an kesinlikle ihtiyaç yok."
            }
        };
}
