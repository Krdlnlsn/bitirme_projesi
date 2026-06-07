namespace ZiraatChatbot.Api.Data;

/// <summary>
/// Bir hastalığın ziraat mühendisi düzeyinde bilimsel bilgi setini tutar.
/// </summary>
public class DiseaseInfo
{
    public string Title         { get; init; } = string.Empty;
    /// <summary>Hastalığın bilimsel tanımı ve klinik belirtiler</summary>
    public string Teshis        { get; init; } = string.Empty;
    /// <summary>Etiyoloji — patojen türü, biyolojisi, epidemiyolojisi</summary>
    public string Etiyoloji     { get; init; } = string.Empty;
    /// <summary>Kimyasal mücadele — etken madde, doz, uygulama zamanı</summary>
    public string KimyasalMucadele { get; init; } = string.Empty;
    /// <summary>Biyolojik + kültürel mücadele alternatifleri</summary>
    public string BiyolojikMucadele { get; init; } = string.Empty;
    /// <summary>Koruyucu ve profilaktik önlemler</summary>
    public string ProfilaksiVeOnlem { get; init; } = string.Empty;
    /// <summary>Çiftçi chatbotuna yönlendirme mesajı (kültürel sorular için)</summary>
    public string CiftciYonlendirme { get; init; } =
        "Bu konu kültürel uygulamalar kapsamına giriyor. Kültürel önlemler, ekim nöbeti ve sulama yönetimi gibi konular için lütfen Çiftçi Chatbotu'na danışınız.";
}

/// <summary>
/// Ziraat mühendisi düzeyi hastalık bilgi bankası ve etiket normalizasyon haritası.
/// </summary>
public static class DiseaseDatabase
{
    // ─── Etiket Normalizasyon Haritası ────────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, string> TagMapping =
        new Dictionary<string, string>
        {
            ["Bacterial_spot_tomato_yeni"]                             = "Tomato_Bacterial_spot",
            ["Early_blight_tomato_yeni"]                              = "Tomato_Early_blight",
            ["Late_blight_tomato_yeni"]                               = "Tomato_Late_blight",
            ["Leaf_Mold_tomato_yeni"]                                 = "Tomato___Leaf_Mold",
            ["Leaf_Mold_tomato_yrni"]                                 = "Tomato___Leaf_Mold",
            ["Septoria_leaf_spot_tomato_yeni"]                        = "Tomato_Septoria_leaf_spot",
            ["Spider_mites Two-spotted_spider_mite_tomato"]           = "Tomato_Spider_mites_Two_spotted_spider_mite",
            ["Target_Spot_tomato_yeni"]                               = "Tomato__Target_Spot",
            ["Tomato_Yellow_Leaf_Curl_Virus_yeni"]                    = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Tomato__Tomato_YellowLeaf__Curl_Virus"]                 = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Tomato_mosaic_virus_yeni"]                              = "Tomato__Tomato_mosaic_virus",
            ["Tomato___Tomato_mosaic_virus"]                          = "Tomato__Tomato_mosaic_virus",
            ["Tomato_healthy"]                                        = "Tomato___healthy",
            ["tomato_healthy_yeni"]                                   = "Tomato___healthy",
            ["Tomato___Spider_mites Two-spotted_spider_mite"]         = "Tomato_Spider_mites_Two_spotted_spider_mite",

            // ─── Ana API'den Gelen Türkçe İsim Eşleştirmeleri ────────────────
            ["Biber - Bakteriyel Leke"]                               = "Pepper__bell___Bacterial_spot",
            ["Biber - Bakteriyel Leke (Test)"]                        = "PepperDiseaseTest",
            ["Biber - Sağlıklı"]                                      = "Pepper__bell___healthy",
            ["Patates - Erken Yanıklık"]                              = "Potato___Early_blight",
            ["Patates - Geç Yanıklık"]                                = "Potato___Late_blight",
            ["Patates - Sağlıklı"]                                    = "Potato___healthy",
            ["Patates - Adi Uyuz"]                                    = "common_scab_patato_yeni",
            ["Patates - Fiziksel Hasar (Kesik)"]                      = "cut_patato_yeni",
            ["Patates - Kuru Çürüklük"]                               = "dry_rot_patato_yeni",
            ["Patates - Gangren"]                                      = "gangrene_patato_yeni",
            ["Domates - Bakteriyel Leke"]                             = "Tomato_Bacterial_spot",
            ["Domates - Erken Yanıklık"]                              = "Tomato_Early_blight",
            ["Domates - Geç Yanıklık"]                                = "Tomato_Late_blight",
            ["Domates - Yaprak Küfü"]                                 = "Tomato___Leaf_Mold",
            ["Domates - Septorya Yaprak Lekesi"]                      = "Tomato_Septoria_leaf_spot",
            ["Domates - İki Noktalı Kırmızı Örümcek"]                 = "Tomato_Spider_mites_Two_spotted_spider_mite",
            ["Domates - Hedef Leke"]                                  = "Tomato__Target_Spot",
            ["Domates - Sarı Yaprak Kıvırcıklığı Virüsü"]             = "Tomato___Tomato_Yellow_Leaf_Curl_Virus",
            ["Domates - Mozaik Virüsü"]                               = "Tomato__Tomato_mosaic_virus",
            ["Domates - Külleme"]                                     = "powdery_mildew_tomato_yeni",
            ["Domates - Sağlıklı"]                                    = "Tomato___healthy",
        };

    // ─── Bilimsel Hastalık Bilgi Bankası ──────────────────────────────────────
    public static readonly IReadOnlyDictionary<string, DiseaseInfo> Diseases =
        new Dictionary<string, DiseaseInfo>
        {
            // ═══ BİBERLER ════════════════════════════════════════════════════
            ["Pepper__bell___Bacterial_spot"] = new DiseaseInfo
            {
                Title = "Biber — Bakteriyel Leke (Xanthomonas euvesicatoria)",
                Teshis =
                    "Yaprak, gövde ve meyve üzerinde başlangıçta sulu görünümlü, zamanla nekrotik hale gelen 1–3 mm çaplı lekeler gözlemlenmektedir. " +
                    "Lekeler sarımsı klorotik bir halkayla çevrilidir; ileri evrelerde yaprak dökülmesi ve meyve çürüklüğü gelişir.",
                Etiyoloji =
                    "Etken ajan Xanthomonas euvesicatoria pv. euvesicatoria'dır. Bakteri, stoma ve yaralanmalar yoluyla bitki dokusuna girer. " +
                    "Yüksek bağıl nem (>85 %), 24–30 °C sıcaklık ve yaprak ıslaklığı (>6 saat) epidemik yayılımı hızlandırır. " +
                    "Primer inokulum kaynağı enfekteli tohum ve enfekteli bitki artıklarıdır.",
                KimyasalMucadele =
                    "Etken madde: Bakır oksiklorür (%50 WP) 250–300 g/100 L su dozunda, ya da bakır hidroksit formülasyonları. " +
                    "Uygulama sıklığı: Hastalık baskısına göre 7–10 günde bir. " +
                    "Streptomisin sülfat (200 ppm) + bakır kombinasyonu direnç yönetimi açısından önerilir. " +
                    "Hasat öncesi güvenli kullanım süresi (PHI) etiket bilgisine göre belirlenir.",
                BiyolojikMucadele =
                    "Bacillus subtilis (ör. Serenade) veya Pseudomonas fluorescens bazlı biyopestisitler destekleyici etki sağlar. " +
                    "Şiddetli enfeksiyonlarda kimyasal mücadeleye ek olarak kullanılır.",
                ProfilaksiVeOnlem =
                    "Sertifikalı, tohumla taşınan hastalıklara karşı test edilmiş tohum kullanın. " +
                    "Tohumları ekimden önce 52 °C'de 30 dakika sıcak su ile dezenfekte edin veya bakır içerikli tohum ilaçlaması uygulayın. " +
                    "Ekim nöbeti ve damlama sulama sistemi hastalık baskısını önemli ölçüde azaltır."
            },

            ["PepperDiseaseTest"] = new DiseaseInfo
            {
                Title = "Biber — Bakteriyel Leke (Test Kaydı)",
                Teshis        = "Yaprak ve meyve yüzeyinde siyah renkte nekrotik lezyonlar gözlemlenmektedir.",
                Etiyoloji     = "Xanthomonas spp. kaynaklı bakteriyel enfeksiyon.",
                KimyasalMucadele = "Düşük dozlu bakır bazlı bakterisit uygulaması (100–150 g/100 L).",
                BiyolojikMucadele = "Bacillus subtilis preparatları destekleyici olarak kullanılabilir.",
                ProfilaksiVeOnlem = "Enfekteli bitki artıklarını parselden uzaklaştırın ve tohum dezenfeksiyonunu aksatmayın."
            },

            ["Pepper__bell___healthy"] = new DiseaseInfo
            {
                Title = "Biber — Sağlıklı",
                Teshis =
                    "Bitkide herhangi bir patojenik lezyon, klorotik belirti ya da anormal büyüme anomalisi saptanmamıştır. " +
                    "Yaprak rengi, turgidu ve gelişim parametreleri normal sınırlar içindedir.",
                Etiyoloji     = "Patojen enfeksiyonu mevcut değil.",
                KimyasalMucadele =
                    "Koruyucu kimyasal uygulama şu an endike değildir. " +
                    "Koruyucu bakır ilaçlaması yüksek hastalık baskısı bölgelerinde sezon başında yapılabilir.",
                BiyolojikMucadele = "Rhizobium ve mikoriza inokulantları köklerde besin alımını artırabilir.",
                ProfilaksiVeOnlem =
                    "Düzenli kanotpi denetimi, dengeli azot gübrelemesi ve damlama sulama; hastalık riskini minimize eder."
            },

            // ═══ PATATESLER ══════════════════════════════════════════════════
            ["Potato___Early_blight"] = new DiseaseInfo
            {
                Title = "Patates — Erken Yanıklık (Alternaria solani)",
                Teshis =
                    "Alt yapraklarda konsantrik halka ('hedef tahtası') desenli 5–15 mm çaplı koyu kahverengi nekrotik lekeler. " +
                    "Lezyonların çevresinde klorotik halo gelişir; ileri evrelerde yaprak yangısı (blight) gözlemlenir.",
                Etiyoloji =
                    "Etken ajan Alternaria solani'dir. Konik makrokonidiler havada aerosol yoluyla yayılır. " +
                    "Sıcak ve nemli koşullar (24–29 °C, >90 % bağıl nem) sporulasyonu tetikler. " +
                    "Bitkisel stres (besin eksikliği, kuraklık) konukçu duyarlılığını artırır.",
                KimyasalMucadele =
                    "Mancozeb (%80 WP) 200 g/100 L dozunda veya azoksistrobin, boscalid + pyraclostrobin kombinasyonu (SDHI grubu). " +
                    "Direnç yönetimi için MoA (etki mekanizması) rotasyonu önerilir. " +
                    "İlk uygulama belirti gözükmeden, vejetasyon döneminde profilaktik olarak başlanmalıdır.",
                BiyolojikMucadele =
                    "Trichoderma harzianum ve Bacillus amyloliquefaciens preparatları fungisit programına entegre edilebilir.",
                ProfilaksiVeOnlem =
                    "Dengeli K (potasyum) ve Ca (kalsiyum) beslemesi ile bitkisel stres azaltılır. " +
                    "Gece yaprak ıslaklığını en aza indirecek sabah saatlerinde sulama uygulanmalıdır. " +
                    "Sertifikalı, sağlıklı tohum yumruları kullanılmalı; enfekteli bitki artıkları parselden uzaklaştırılmalıdır."
            },

            ["Potato___Late_blight"] = new DiseaseInfo
            {
                Title = "Patates — Geç Yanıklık / Mildiyö (Phytophthora infestans)",
                Teshis =
                    "Yaprak kenarlarında başlayan, sulu ve hızla ilerleyen grimsi-yeşil yanık lezyonları; yaprak altında beyazımsı sporlanma tabakası (sporangiophore). " +
                    "Yumru enfeksiyonunda derinin altında kırmızımsı-kahverengi renk değişimi ve çürüme gözlemlenir.",
                Etiyoloji =
                    "Etken oomycet Phytophthora infestans'tır (gerçek mantar değil). " +
                    "Sporangiumlar 12–15 °C'de en hızlı yayılır; nemli ve serin hava epidemiyi katlanarak hızlandırır. " +
                    "Karanlık renkli A1 ve A2 mating tipleri metal fungisitlere karşı direnç geliştirebilir.",
                KimyasalMucadele =
                    "Sistemik fungisitler: Metalaxyl-M + mancozeb (Ridomil Gold MZ), cymoxanil + mancozeb, mandipropamid. " +
                    "Temas fungisitleri: Bakır hidroksit, chlorothalonil (bölgeye göre kayıtlı formülasyonlar). " +
                    "Yüksek hastalık baskısında 5–7 günlük uygulama aralığı; yağış sonrası mutlaka tekrarlanmalıdır. " +
                    "FRAC grupları arasında rotasyon direnç yönetimi için zorunludur.",
                BiyolojikMucadele =
                    "Phosphonate (fosfik asit) tuzları bitki savunma tepkisini tetikler (SAR aktivasyonu). " +
                    "Bacillus subtilis preparatları erken dönemde destekleyici olarak kullanılabilir.",
                ProfilaksiVeOnlem =
                    "Toleranslı/dayanıklı çeşit seçimi (ör. Sarpo Mira, Carolus). " +
                    "Hava durumu tabanlı uyarı modelleri (Blitecast, NegFry) ile ilaçlama zamanlaması optimize edilmelidir. " +
                    "Enfekteli patateslerin ambara alınmaması; hasat öncesi haulm (yaprak/sap) imhası zorunludur."
            },

            ["Potato___healthy"] = new DiseaseInfo
            {
                Title = "Patates — Sağlıklı",
                Teshis        = "Bitkide patojen enfeksiyonuna dair herhangi bir klinik belirti saptanmamıştır.",
                Etiyoloji     = "Patojen enfeksiyonu mevcut değil.",
                KimyasalMucadele =
                    "Profilaktik bakır bazlı fungisit uygulaması, özellikle mildiyö riski yüksek sezonlarda tavsiye edilir.",
                BiyolojikMucadele = "Mikoriza inokulasyonu kök gelişimi ve besin alımını destekler.",
                ProfilaksiVeOnlem =
                    "Yumruları hasat öncesi tohum ilaçlaması (thiabendazole veya iprodione) ile koruyun. " +
                    "Ambarda havalandırma ve uygun nem-sıcaklık rejimi (4–10 °C, %85–95 bağıl nem) muhafaza kaybını minimize eder."
            },

            ["common_scab_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates — Adi Uyuz (Streptomyces scabiei)",
                Teshis =
                    "Yumru yüzeyinde yüzeysel, yarı batık veya derin kraterlere dönüşebilen corky (mantarsı) lezyonlar. " +
                    "Kozmetik kalite kaybı birincil sorundur; iç doku genellikle etkilenmez.",
                Etiyoloji =
                    "Etken Streptomyces scabiei'dir (aktinobakteri). Toprak pH > 5.5'te hastalık baskısı artar. " +
                    "Kuru toprak koşulları ve yüksek kireçleme hastalığı şiddetlendirir.",
                KimyasalMucadele =
                    "Yumru ilaçlaması: Thiabendazole veya imazalil solüsyonu. " +
                    "Toprak fumigasyonu (metam sodyum) ciddi baskı durumunda değerlendirilebilir ancak maliyeti yüksektir. " +
                    "Toprak asitleştirici (kükürt uygulaması, pH 5.0–5.2'ye indirgeme) kimyasal mücadelede en etkili yaklaşımdır.",
                BiyolojikMucadele =
                    "Trichoderma spp. ve Bacillus subtilis toprak mikrobiota dengesini destekler. " +
                    "Yeşil gübre (yulaf, çavdar) toprak pH'sını dolaylı düşürür.",
                ProfilaksiVeOnlem =
                    "Toprak pH'sını 5.0–5.2'ye indirgeyin; kireçli gübre kullanımından kaçının. " +
                    "Yumru oluşumu döneminde (4–6 hafta) toprak nemini %60–80 tarla kapasitesinde tutun."
            },

            ["cut_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates — Fiziksel Hasar (Mekanik Kesik/Yara)",
                Teshis =
                    "Yumru yüzeyinde hasat ya da nakliye kaynaklı mekanik yaralar. " +
                    "Bu lezyonlar sekonder fungal/bakteriyel enfeksiyonlara (Fusarium kuru çürüklüğü, yumuşak çürüklük) kapı açar.",
                Etiyoloji     = "Abiyotik — hasat makinesi, çapa ve istif baskısı kökenli mekanik hasar.",
                KimyasalMucadele =
                    "Yaralanmış yumrulara hasat sonrası thiabendazole veya fludioxonil + thiabendazole kombinasyonu uygulanabilir. " +
                    "Depolama öncesi 10–15 °C'de 10–14 günlük 'suberizasyon (yara kurumu)' dönemi zorunludur.",
                BiyolojikMucadele = "Trichoderma spp. bazlı preparatlar yaralı yüzeyde koruyucu biyofilm oluşturur.",
                ProfilaksiVeOnlem =
                    "Hasat makinesi hızı ve yükseklik ayarları optimize edilmelidir. " +
                    "Yumrular 10 °C'nin üzerinde hasat edilmeli; soğuk toprakta hasat deri harabiyetini artırır."
            },

            ["dry_rot_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates — Kuru Çürüklük (Fusarium spp.)",
                Teshis =
                    "Yumru içinde kahverengi-siyah kaviteler, yüzeyde çöküntüler ve buruşma. " +
                    "Kesit alındığında pembe-kırmızı renk değişimi ve myselyal gelişim gözlemlenir.",
                Etiyoloji =
                    "Fusarium solani, F. sambucinum ve F. sulphureum başlıca etkenlerdir. " +
                    "Fungus toprakta ve enfekteli bitki artıklarında 4–5 yıl yaşayabilir. " +
                    "Yüksek depo nemi ve yara lezyonları enfeksiyonu kolaylaştırır.",
                KimyasalMucadele =
                    "Ekimlik yumrulara thiabendazole (%0.15–0.20) veya fludioxonil + thiabendazole tozu uygulaması. " +
                    "Depo dezenfeksiyonu: Formaldehit (%2–4) veya imazalil bazlı aerosollerle. ",
                BiyolojikMucadele =
                    "Trichoderma viride ve T. harzianum preparatları depo ve toprak uygulamasında etki gösterir.",
                ProfilaksiVeOnlem =
                    "Depoyu hasattan önce 40 °C'de termal dezenfeksiyondan geçirin. " +
                    "Sıcaklık (3–5 °C) ve nem (%85–90) depo rejimine sıkı uyum sağlayın. " +
                    "Yumruları mekanik hasardan koruyun; sertifikalı yumru kullanın."
            },

            ["gangrene_patato_yeni"] = new DiseaseInfo
            {
                Title = "Patates — Gangren (Phoma foveata)",
                Teshis =
                    "Yumru yüzeyinde çökmüş, parmak izi benzeri, koyu kahverengi-siyah lezyonlar; kesit alındığında doku granülasyonu ve kaviteler görülür.",
                Etiyoloji =
                    "Etken Phoma foveata'dır. Soğuk ve nemli depolama koşulları (0–4 °C altı) hastalığı şiddetlendirir. " +
                    "Primer inokulum mekanik yaralarda gelişir.",
                KimyasalMucadele =
                    "Depo öncesi yumru ilaçlaması: Thiabendazole veya imazalil. " +
                    "Depo fumigasyonu: Teknolojik olarak mümkünse ozon gazı uygulaması.",
                BiyolojikMucadele = "Bacillus amyloliquefaciens depo öncesi yumru muamelesinde koruyucu etki sağlar.",
                ProfilaksiVeOnlem =
                    "Yumrulara hasat sonrası suberizasyon (yara kurumu) dönemi uygulanmalıdır. " +
                    "Depo sıcaklığı 4–6 °C'nin altına düşmemelidir. " +
                    "Tüm depolama ekipmanları ve kasalar kullanım öncesi dezenfekte edilmelidir."
            },

            // ═══ DOMATESLER ══════════════════════════════════════════════════
            ["Tomato_Bacterial_spot"] = new DiseaseInfo
            {
                Title = "Domates — Bakteriyel Leke (Xanthomonas perforans)",
                Teshis =
                    "Yaprak, gövde ve meyve üzerinde 1–5 mm çaplı, sulu görünümlü, nekrotik kenar halkalı lekeler. " +
                    "Meyve üzerinde kabarık, pürüzlü, mantarlı görünüm gelişir; erken dönem yaprak dökülmesi ürün kaybına yol açar.",
                Etiyoloji =
                    "Xanthomonas perforans (ırk T3/T4) başlıca etkendir. " +
                    "28–30 °C'de optimum çoğalma; yağmur serpintisi ve böcek vektörleriyle yayılır. " +
                    "Bakır dirençli suşlar yaygınlaşmaktadır — direnç testi önerilir.",
                KimyasalMucadele =
                    "Bakır oksiklorür + mancozeb kombinasyonu (150 + 200 g/100 L). " +
                    "Bakır dirençli ırklar için: streptomisin sülfat (200 ppm) veya kasugamisin. " +
                    "Uygulama sıklığı: Yağışlı dönemlerde 5–7 günde bir.",
                BiyolojikMucadele =
                    "Bacillus subtilis QST713 (Serenade) ve Pseudomonas chlororaphis bazlı preparatlar destekleyici etki sağlar.",
                ProfilaksiVeOnlem =
                    "Tohumları 52 °C'de 30 dakika sıcak su muamelesine tabi tutun. " +
                    "Damlama sulama sistemi; üstten sulama yaprak ıslaklığını ve bakteri yayılımını artırır. " +
                    "Direnç raporları için bölgesel ziraat müdürlüğüyle koordineli olunmalıdır."
            },

            ["Tomato_Early_blight"] = new DiseaseInfo
            {
                Title = "Domates — Erken Yanıklık (Alternaria linariae)",
                Teshis =
                    "Alt yapraklarda konsantrik halkalı (hedef tahtası görünümü) 5–12 mm nekrotik lekeler; çevresinde klorotik halo. " +
                    "Gövde lezyonları (collar rot) fidelerde ölüme yol açabilir.",
                Etiyoloji =
                    "Alternaria linariae (eski adıyla A. solani).'nin konidileri rüzgar ve yağışla yayılır. " +
                    "20–30 °C, >90 % bağıl nem ve ≥12 saat yaprak ıslaklığı optimum enfeksiyon koşullarıdır.",
                KimyasalMucadele =
                    "SDHI+DMI kombinasyonları: Boscalid + difenoconazole; azoksistrobin + difenoconazole. " +
                    "Klorothalonil (temas fungisiti) düşük maliyet alternatifleri için kullanılabilir. " +
                    "7–10 günde bir uygulama; yağış sonrası mutlaka tekrarlanmalıdır.",
                BiyolojikMucadele =
                    "Trichoderma asperellum ve Bacillus amyloliquefaciens alternatifleri entegre programda destekleyicidir.",
                ProfilaksiVeOnlem =
                    "Dengeli azot gübrelemesi (aşırı N uyarlanabilir duyarlılığı artırır) uygulanmalıdır. " +
                    "Mulch (malç) toprağa spor sıçramasını engeller. " +
                    "Alt yapraklar budanarak kanopi hava sirkülasyonu artırılmalıdır."
            },

            ["Tomato_Late_blight"] = new DiseaseInfo
            {
                Title = "Domates — Geç Yanıklık / Mildiyö (Phytophthora infestans)",
                Teshis =
                    "Yaprak kenarlarında sulu, hızla ilerleyen grimsi-yeşil yanık lezyonları; yaprak altında beyaz sporlanma tabakası. " +
                    "Meyve enfeksiyonunda derinin altında yağlı, kahverengi çürüme gelişir.",
                Etiyoloji =
                    "Phytophthora infestans oomyceti; 10–25 °C ve yüksek nem (>90 %) koşullarında epidemi geliştirir. " +
                    "A1/A2 mating type varlığı cinsel üreme ve direnç riskini artırır. " +
                    "Sporangiumlar rüzgarla birkaç km yayılabilir.",
                KimyasalMucadele =
                    "Sistemik: Metalaxyl-M (Ridomil), mandipropamid, cymoxanil+mancozeb. " +
                    "Temas: Bakır hidroksit, chlorothalonil. " +
                    "Yüksek baskı koşullarında 5–7 günlük uygulama aralığı; FRAC rotasyonu zorunludur. " +
                    "Metalaxyl direncine karşı alternatif etken maddeler tercih edilmelidir.",
                BiyolojikMucadele =
                    "Phosphonate (fosfik asit) tuzları SAR (sistemik edinilmiş direnç) aktivasyonu sağlar. " +
                    "Bacillus subtilis preparatları koruyucu etkide kullanılabilir.",
                ProfilaksiVeOnlem =
                    "Hava durumu tabanlı uyarı sistemlerini (BlightWatch, SIMCAST) takip edin. " +
                    "Profilaktik ilaçlamaya riskli koşullar başlamadan önce başlayın. " +
                    "Enfekteli bitkileri derhal imha edin; asla kompost veya toprak yüzeyine bırakmayın."
            },

            ["Tomato___Leaf_Mold"] = new DiseaseInfo
            {
                Title = "Domates — Yaprak Küfü (Passalora fulva / Cladosporium fulvum)",
                Teshis =
                    "Üst yaprak yüzeyinde sarımsı, diffüz klorotik lekeler; alt yüzeyde kahverengi-olivengrün toz benzeri sporlanma (velvet-like). " +
                    "Sera koşullarında salgın potansiyeli yüksektir.",
                Etiyoloji =
                    "Passalora fulva (telemorfik adı: Mycovellosiella fulva). " +
                    "Yüksek bağıl nem (>85 %) ve orta sıcaklıklarda (18–23 °C) gelişim gösterir. " +
                    "Çok sayıda fizyolojik ırk (race) mevcut; dayanıklı çeşitlerde yeni ırklar kırılma yapabilir.",
                KimyasalMucadele =
                    "Kükürt bazlı fungisitler (kükürt tozu, askıya alınmış kükürt) etkin ve ekonomiktir. " +
                    "Chlorothalonil, iprodione veya penconazole alternatif olarak kullanılabilir. " +
                    "Sera koşullarında sprey uygulamasından önce havalandırma sağlanmalıdır.",
                BiyolojikMucadele =
                    "Ampelomyces quisqualis bazlı preparatlar külleme ve bazı küf etkenlerine karşı etki gösterir.",
                ProfilaksiVeOnlem =
                    "Sera bağıl nemini %80'in altında tutun; ventilasyon sistemini optimize edin. " +
                    "Cf genlerine sahip dayanıklı domates çeşitleri (ör. Cf-9) yetiştirin. " +
                    "Enfekteli yaprakları budayarak imha edin."
            },

            ["Tomato_Septoria_leaf_spot"] = new DiseaseInfo
            {
                Title = "Domates — Septorya Yaprak Lekesi (Septoria lycopersici)",
                Teshis =
                    "Alt yapraklarda sayısız küçük (1–4 mm), ortası gri-beyaz, kenarı koyu kahverengi halkalar. " +
                    "Lekeler içinde siyah nokta şeklinde piknotlar (sporların geliştiği yapılar) görülür.",
                Etiyoloji =
                    "Septoria lycopersici'nin piknosporları yağmur sıçrantısıyla alt yapraklardan üste doğru ilerler. " +
                    "20–25 °C ve uzun yaprak ıslaklık dönemleri enfeksiyonu hızlandırır.",
                KimyasalMucadele =
                    "Bakır bazlı fungisitler, mancozeb, chlorothalonil; 7–10 günde bir. " +
                    "Azoksistrobin veya pyraclostrobin içeren preparatlar koruyucu ve küratif etki sağlar.",
                BiyolojikMucadele =
                    "Bacillus subtilis QST713 organik sertifikalı sistemlerde destekleyici olarak kullanılır.",
                ProfilaksiVeOnlem =
                    "Malç kullanımı toprak sıçramasını önler. " +
                    "Sabah saatlerinde sulama yaparak yaprak ıslaklık süresini minimize edin. " +
                    "İnfekteli alt yaprakları toplayıp imha edin."
            },

            ["Tomato_Spider_mites_Two_spotted_spider_mite"] = new DiseaseInfo
            {
                Title = "Domates — İki Noktalı Kırmızı Örümcek (Tetranychus urticae)",
                Teshis =
                    "Yaprak alt yüzeyinde ince ağ (web) oluşumu, stippling (nokta nokta renk solması), bronzlaşma ve çiçek/meyve dökümü. " +
                    "Yoğun infestasyonda yaprak nekrozisi ve erken dökülme gözlemlenir.",
                Etiyoloji =
                    "Tetranychus urticae polyphagous bir akar türüdür; >30 °C ve düşük nem koşullarında patlama gelişimi gösterir. " +
                    "Çok sayıda akarisit grubu için direnç gelişimi belgelenmiştir.",
                KimyasalMucadele =
                    "Etki mekanizmalarına göre rotasyon: Abamektin (IRAC 6), bifenazate (IRAC 20D), spiromesifen (IRAC 23), cyflumetofen (IRAC 25). " +
                    "Yumurtalara etki için clofentezine veya hexythiazox kullanın. " +
                    "Direnç yönetimi: Aynı grubu art arda uygulamayın.",
                BiyolojikMucadele =
                    "Predatör akar Phytoseiulus persimilis ve Neoseiulus californicus biyolojik mücadelede etkin vektörlerdir. " +
                    "Doğal düşman koruma stratejileri geniş spektrumlu akarisit kullanımını sınırlamalıdır.",
                ProfilaksiVeOnlem =
                    "Toz baskılaması için yol sulama uygulanmalıdır. " +
                    "Örtüaltı kültürlerde nem artışı ile popülasyon baskılanabilir. " +
                    "Enfekteli yabancı otlar (konukçu rezervuarlar) parselden uzaklaştırılmalıdır."
            },

            ["Tomato__Target_Spot"] = new DiseaseInfo
            {
                Title = "Domates — Hedef Leke (Corynespora cassiicola)",
                Teshis =
                    "Yaprak, gövde ve meyve üzerinde konsantrik halkalı, 1–3 cm çaplı büyük nekrotik lekeler. " +
                    "Lekeler birleşerek geniş yanık alanlarına dönüşebilir.",
                Etiyoloji =
                    "Corynespora cassiicola polyphagous bir fungustur; 25–30 °C ve yüksek nemde sporlanır. " +
                    "Konidiler rüzgar ve yağışla yayılır.",
                KimyasalMucadele =
                    "Azoksistrobin, flutriafol, prochloraz veya tebuconazole etkin fungisitlerdir. " +
                    "Mancozeb ve chlorothalonil temas etkili koruyucu ajan olarak kullanılır. " +
                    "7–14 günde bir uygulama; yağış sonrası tekrar edilmelidir.",
                BiyolojikMucadele =
                    "Trichoderma spp. ve Bacillus spp. preparatları entegre programda kullanılabilir.",
                ProfilaksiVeOnlem =
                    "Sera ventilasyonu ve kanopi hava akımı, gece çiğ oluşumunu azaltır. " +
                    "Sera naylonu düzenli kontrol edilmeli; su birikmesi önlenmelidir."
            },

            ["Tomato___Tomato_Yellow_Leaf_Curl_Virus"] = new DiseaseInfo
            {
                Title = "Domates — Sarı Yaprak Kıvırcıklığı Virüsü (TYLCV — Begomovirus)",
                Teshis =
                    "Bitkide bodurlaşma, sürgün gelişiminin durması; genç yapraklarda sarımsı kıvrılma, fincan şekli alma ve mozaik. " +
                    "Çiçek dökülmesi, düşük meyve bağlama ve ciddi verim kaybı.",
                Etiyoloji =
                    "Tomato yellow leaf curl virus (TYLCV) — ssDNA Begomovirus. " +
                    "Vektör: Bemisia tabaci (tütün beyazsineği) biotipler B ve Q. " +
                    "Ilıman iklimlerde yıl boyu vektör baskısı; ısınan iklimle coğrafi yayılım genişlemektedir.",
                KimyasalMucadele =
                    "Virüse karşı doğrudan kimyasal tedavi mevcut değildir. " +
                    "Vektör (B. tabaci) mücadelesi: Spirotetramat, flonicamid, pyriproxyfen (büyüme düzenleyici). " +
                    "Sarı yapışkan tuzaklar (≥40/ha) erken uyarı ve yoğunluk takibi sağlar. " +
                    "Neonikotinoid (imidakloprid, tiamethoksam) tohumla ya da topraktan uygulama direnç riski nedeniyle sınırlı tutulmalıdır.",
                BiyolojikMucadele =
                    "Encarsia formosa ve Eretmocerus eremicus B. tabaci'ye karşı biyolojik ajan olarak kullanılır. " +
                    "Beauveria bassiana (böcek patojeni) destekleyici etki sağlar.",
                ProfilaksiVeOnlem =
                    "TYLCV dayanıklı/toleranslı çeşitler (Ty-1, Ty-3 genleri) kullanın. " +
                    "Üretim tesislerini 50-mesh böcek ağlarıyla kapatın. " +
                    "İnfekteli bitkiler derhal parselden sökülerek imha edilmeli; sağlam bitkiler kaynaktan uzak tutulmalıdır."
            },

            ["Tomato__Tomato_mosaic_virus"] = new DiseaseInfo
            {
                Title = "Domates — Mozaik Virüsü (ToMV — Tobamovirus)",
                Teshis =
                    "Yapraklarda açık-koyu yeşil mozaik deseni, yaprak şekilsizliği (fern leaf, filiform), meyve iç kahverengileşmesi (brown wall). " +
                    "Şiddetli enfeksiyonlarda verim %25–50 oranında azalabilir.",
                Etiyoloji =
                    "Tomato mosaic virus (ToMV) mekanik temas yoluyla son derece kolay yayılır. " +
                    "Kirli el, budama aleti ve sigara tütünü (TMV rezervuarı) başlıca bulaşma vektörleridir. " +
                    "Virüs, bitki artıklarında ve kurutucu tohumda yıllarca canlı kalabilir.",
                KimyasalMucadele =
                    "Virüse karşı doğrudan etkili kimyasal yoktur. " +
                    "Budama aletlerini %10 sodyum hipoklorit (çamaşır suyu) veya %70 etanol ile düzenli dezenfekte edin. " +
                    "Tohumları 70 °C'de 2 gün kuru ısı uygulamasıyla sanitize edin.",
                BiyolojikMucadele =
                    "Zayıf ırk inokulasyonu (cross-protection) bazı ülkelerde uygulanmakta; ticari preparatlar sınırlıdır.",
                ProfilaksiVeOnlem =
                    "Tm-2² geni taşıyan ToMV dayanıklı çeşitler kullanın. " +
                    "Serada çalışan kişiler eldiven kullanmalı; tütün ürünleri kullanımı parselde yasaklanmalıdır. " +
                    "Enfekteli fideler karantinaya alınarak imha edilmelidir."
            },

            ["powdery_mildew_tomato_yeni"] = new DiseaseInfo
            {
                Title = "Domates — Külleme (Oidium neolycopersici / Leveillula taurica)",
                Teshis =
                    "Yaprak yüzeyinde başlangıçta beyaz, unlu pudra görünümünde konjidi tabakası; ileri evrelerde klorozis ve yaprak nekrozisi. " +
                    "Oidium neolycopersici üst yüzeyi, Leveillula taurica alt yüzeyi daha çok etkiler.",
                Etiyoloji =
                    "Obligat biyotrof funguslar; canlı bitki dokusunda gelişir. " +
                    "Düşük nem (%40–60), ılıman sıcaklıklar (18–25 °C) ve yetersiz hava sirkülasyonu hastalığı tetikler.",
                KimyasalMucadele =
                    "Kükürt (mikronize süspansiyon veya ıslak kükürt) ekonomik ve etkili; ≥27 °C'de fitotoksisite riski. " +
                    "DMI (sterol biyosentezi inhibitörleri): Tebuconazole, difenoconazole. " +
                    "Strobulurinler: Azoksistrobin, trifloxystrobin — direnç yönetimi için DMI ile rotasyon önerilir. " +
                    "Potasyum bikarbonat (%1–2) organik sertifikalı alternatiflerde kullanılır.",
                BiyolojikMucadele =
                    "Ampelomyces quisqualis parazitik külleme antagonisti; Bacillus subtilis ve B. amyloliquefaciens preparatları etkin.",
                ProfilaksiVeOnlem =
                    "Kanopi hava sirkülasyonu artırılmalı; aşırı azot gübrelemesinden kaçınılmalı. " +
                    "Toleranslı çeşitler tercih edilmelidir. " +
                    "Sera içi nem %80'nin altında tutulmalıdır."
            },

            ["Tomato___healthy"] = new DiseaseInfo
            {
                Title = "Domates — Sağlıklı",
                Teshis =
                    "Bitkide herhangi bir patojenik lezyon, fizyolojik bozukluk ya da besin eksikliği belirtisi saptanmamıştır. " +
                    "Yaprak rengi, turgidus ve morfolojik parametreler fizyolojik normlar dahilindedir.",
                Etiyoloji     = "Patojen enfeksiyonu mevcut değil.",
                KimyasalMucadele =
                    "Koruyucu bakır bazlı ve/veya strobilurin fungisit programı, özellikle salgın riski yüksek sezonlarda önerilir. " +
                    "Fide döneminde thiamethoksam (neonikotinoid) tohum ilaçlaması beyazsinek ve yaprak biti vektörlerine karşı koruma sağlar.",
                BiyolojikMucadele =
                    "Mikoriza inokulasyonu ve Trichoderma spp. toprak uygulaması kök sağlığını ve besin alımını destekler.",
                ProfilaksiVeOnlem =
                    "Fenolojik döneme göre düzenli ilaçlama takvimi oluşturun. " +
                    "Toprak analizi bazlı dengelenmiş gübre programı uygulanmalıdır."
            }
        };
}
