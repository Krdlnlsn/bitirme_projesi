using Microsoft.EntityFrameworkCore;
using PlantDiseaseApi.Models;

namespace PlantDiseaseApi.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                
                if (context.Diseases.Any()) return;

                
                var diseaseData = new Dictionary<string, (string Name, string Symptoms, string Solution, string Cause, string Prevention)>
                {
                    // BİBER (PEPPER)
                    { "Pepper__bell___Bacterial_spot", ("Biber - Bakteriyel Leke", "Yapraklarda ve meyvelerde küçük, düzensiz, suyla ıslanmış gibi koyu lekeler görülür. Yapraklar sararıp dökülebilir.", "Bakır içerikli fungisitler kullanın. Hastalıklı yaprakları budayıp imha edin. Aşırı sulamadan kaçının.", "Xanthomonas bakterisi neden olur. Yüksek nem ve yağmurlama sulama ile yayılır.", "Sertifikalı tohum kullanın ve yaprakları ıslatmaktan kaçının.") },
                    { "PepperDiseaseTest", ("Biber - Bakteriyel Leke (Test)", "Yapraklarda ve meyvelerde küçük, düzensiz, suyla ıslanmış gibi koyu lekeler görülür.", "Bakır içerikli fungisitler kullanın. Hastalıklı yaprakları budayıp imha edin.", "Xanthomonas bakterisi neden olur.", "Aşırı sulamadan kaçının.") },
                    { "Pepper__bell___healthy", ("Biber - Sağlıklı", "Bitkiniz gayet sağlıklı görünüyor. Yapraklar canlı ve lekesiz.", "Mevcut bakım rutinine (sulama ve gübreleme) devam edin.", "Doğru sulama, besin ve güneş ışığı almasından kaynaklanır.", "Aşırı sulama ve aşırı gübrelemeden sakının.") },

                    // --- PATATES (POTATO) ---
                    { "Potato___Early_blight", ("Patates - Erken Yanıklık", "Yaşlı yapraklarda iç içe geçmiş halkalar (hedef tahtası gibi) şeklinde kahverengi lekeler oluşur.", "Mancozeb veya Chlorothalonil içerikli ilaçlar kullanılabilir. Azot gübrelemesini dengeli yapın.", "Alternaria solani mantarı neden olur. Genellikle bitki stresi altında ortaya çıkar.", "Hastalıklı bitki artıklarını temizleyin ve bitki rotasyonu yapın.") },
                    { "Potato___Late_blight", ("Patates - Geç Yanıklık", "Yaprak uçlarında soluk yeşil, zamanla kararan büyük lekeler. Nemli havalarda yaprak altında beyaz küf görülebilir.", "Hastalık çok hızlı yayılır. Metalaxyl veya Mancozeb içerikli sistemik fungisitlerle acil ilaçlama yapın.", "Phytophthora infestans organizması neden olur. Serin ve nemli havalarda salgın yapar.", "Sertifikalı tohum kullanın ve hastalıklı yumruları depolamayın.") },
                    { "Potato___healthy", ("Patates - Sağlıklı", "Bitki ve yumrular sağlıklı görünüyor.", "Düzenli sulama ve yabani ot temizliğine devam edin.", "İyi tarım uygulamaları ve sağlıklı tohumluk kullanımından kaynaklanır.", "Aşırı sulamadan ve tarlada su birikmesinden kaçının.") },
                    { "common_scab_patato_yeni", ("Patates - Adi Uyuz", "Yumru yüzeyinde mantarımsı, kabuklu, pütürlü yaralar oluşur.", "Toprak pH seviyesini düşürün (asidik toprakta azalır). Temiz tohumluk kullanın. Aşırı kireçlemeden kaçının.", "Streptomyces scabies adlı bakteri neden olur. Yüksek pH'lı ve kuru toprakları sever.", "Toprağı sürekli nemli tutun ve dengeli gübreleme yapın.") },
                    { "cut_patato_yeni", ("Patates - Fiziksel Hasar (Kesik)", "Hasat veya taşıma sırasında oluşan mekanik kesikler veya yaralar.", "Bu bir hastalık değildir. Yaralı patatesleri diğerlerinden ayırın, çürümeye neden olabilirler.", "Hasat, taşıma veya depolama sırasındaki dikkatsizlikten kaynaklanır.", "Hasat ve taşıma işlemlerini daha dikkatli yapın.") },
                    { "dry_rot_patato_yeni", ("Patates - Kuru Çürüklük", "Yumruda buruşuk, içeri çökmüş, kuru kahverengi çürük alanlar görülür.", "Hasat sırasında patatesleri yaralamamaya özen gösterin. Depolama sıcaklığını düşük tutun.", "Fusarium cinsi mantarlar neden olur. Genellikle yaralı yumrulardan bulaşır.", "Depolama alanını temiz ve dezenfekte tutun.") },
                    { "gangrene_patato_yeni", ("Patates - Gangren", "Yumruda baş parmak izi gibi çökük, koyu renkli çürümeler oluşur.", "Tohumlukları ilaçlayın. Hasattan sonra yaraların iyileşmesi için 1-2 hafta bekletip öyle depolayın.", "Phoma cinsi mantarlar neden olur. Soğuk ve nemli koşullarda depolanan yaralı yumrularda görülür.", "Hasat sırasında yumruları zedelemekten kaçının.") },

                    // DOMATES (TOMATO)
                    { "Tomato_Bacterial_spot", ("Domates - Bakteriyel Leke", "Yapraklarda ve meyvede küçük, siyah, kabuklu lekeler. Kenarları sarı hale ile çevrili olabilir.", "Bakır sülfat içeren ilaçlar uygulayın. Hastalıklı bitki artıklarını tarladan uzaklaştırın.", "Xanthomonas bakterisi neden olur.", "Damla sulama kullanın ve bitki rotasyonu yapın.") },
                    { "Tomato_Early_blight", ("Domates - Erken Yanıklık", "Alt yapraklarda başlayan, iç içe halkalı kahverengi/siyah lekeler. Yapraklar sararır ve kurur.", "Hava sirkülasyonunu artırmak için budama yapın. Organik fungisitler veya bakırlı ilaçlar kullanın.", "Alternaria solani mantarı neden olur.", "Toprağa malçlama yapın ve yaprakları ıslatmaktan kaçının.") },
                    { "Tomato_Late_blight", ("Domates - Geç Yanıklık", "Yapraklarda suda haşlanmış gibi gri-yeşil lekeler. Hızla kahverengiye döner ve bitkiyi öldürür.", "Çok tehlikelidir. Hastalıklı kısımları hemen imha edin. Koruyucu olarak düzenli ilaçlama şarttır.", "Phytophthora infestans organizması neden olur.", "Patates tarlalarına yakın ekim yapmaktan kaçının.") },
                    { "Tomato___Leaf_Mold", ("Domates - Yaprak Küfü", "Y    aprak üzerinde sarı lekeler, altında ise zeytin yeşili/kahverengi kadifemsi küf tabakası.", "Sera içi nemi düşürün. Havalandırmayı artırın. Kükürtlü ilaçlar kullanılabilir.", "Passalora fulva mantarı neden olur.", "Sera nemini %85'in altında tutmaya çalışın.") },
                    { "Tomato_Septoria_leaf_spot", ("Domates - Septorya Yaprak Lekesi", "Çok sayıda küçük, ortası gri/beyaz, kenarı siyah noktasal lekeler.", "Alt yaprakları budayın. Bitkiyi üstten değil, kökten sulayın (yaprakları ıslatmayın).", "Septoria lycopersici mantarı neden olur.", "Bitkiler arasında yeterli hava akışı sağlayın.") },
                    { "Tomato_Spider_mites_Two_spotted_spider_mite", ("Domates - İki Noktalı Kırmızı Örümcek", "Yapraklarda sarı noktalar, renk açılması ve ağ oluşumu görülür. Çok küçük akarlardır.", "Akarisit (kırmızı örümcek ilacı) kullanın. Neem yağı veya kükürt uygulanabilir.", "Tetranychus urticae adlı akar türü neden olur.", "Seradaki nemi yüksek tutun ve yabancı otları temizleyin.") },
                    { "Tomato__Target_Spot", ("Domates - Hedef Leke", "Yapraklarda hedef tahtasına benzer halkalı, koyu kahverengi büyük lekeler.", "Erken yanıklık ilaçları bunda da etkilidir. Hava akışını sağlayın.", "Corynespora cassiicola mantarı neden olur.", "Sera nemini düşürün ve iyi havalandırma sağlayın.") },
                    { "Tomato___Tomato_Yellow_Leaf_Curl_Virus", ("Domates - Sarı Yaprak Kıvırcıklığı Virüsü", "Yapraklar yukarı doğru kıvrılır, küçülür ve sararır. Bitki bodur kalır.", "Virüsün ilacı yoktur. Taşıyıcı olan beyaz sineklerle mücadele edin. Hastalıklı bitkiyi söküp atın.", "Begomovirus'ten kaynaklanır ve beyaz sineklerle taşınır.", "Seranın girişlerine böcek tülü kullanın ve sarı yapışkan tuzaklar asın.") },
                    { "Tomato__Tomato_mosaic_virus", ("Domates - Mozaik Virüsü", "Yapraklarda açık ve koyu yeşil mozaik desenleri, şekil bozuklukları.", "Tedavisi yoktur. Virüs tohum ve temasla bulaşır. Hastalıklı bitkileri imha edin, aletleri dezenfekte edin.", "Tomato mosaic virus (ToMV) neden olur.", "Tarlada veya serada çalışırken sigara içmeyin.") },
                    { "powdery_mildew_tomato_yeni", ("Domates - Külleme", "Yaprakların üzerinde beyaz, un serpilmiş gibi bir toz tabakası oluşur.", "Kükürt bazlı ilaçlar çok etkilidir. Sık dikimden kaçının.", "Erysiphales takımından mantarlar neden olur. Yüksek nem ve ılıman sıcaklıkları sever.", "Bitkiler arasında iyi bir hava sirkülasyonu sağlayın.") },
                    { "Tomato___healthy", ("Domates - Sağlıklı", "Yapraklar yeşil, canlı ve formunda görünüyor. Herhangi bir hastalık belirtisi yok.", "Harika! Düzenli sulama ve beslemeye devam edin.", "İyi tarım uygulamaları sayesinde.", "Bitkiyi strese sokacak koşullardan kaçının.") }
                };

                var labelMap = new Dictionary<string, string>
                {
                    { "Bacterial_spot_tomato_yeni", "Tomato_Bacterial_spot" },
                    { "Early_blight_tomato_yeni", "Tomato_Early_blight" },
                    { "Late_blight_tomato_yeni", "Tomato_Late_blight" },
                    { "Leaf_Mold_tomato_yeni", "Tomato___Leaf_Mold" },
                    { "Leaf_Mold_tomato_yrni", "Tomato___Leaf_Mold" },
                    { "Septoria_leaf_spot_tomato_yeni", "Tomato_Septoria_leaf_spot" },
                    { "Spider_mites Two-spotted_spider_mite_tomato", "Tomato_Spider_mites_Two_spotted_spider_mite" },
                    { "Target_Spot_tomato_yeni", "Tomato__Target_Spot" },
                    { "Tomato_Yellow_Leaf_Curl_Virus_yeni", "Tomato___Tomato_Yellow_Leaf_Curl_Virus" },
                    { "Tomato__Tomato_YellowLeaf__Curl_Virus", "Tomato___Tomato_Yellow_Leaf_Curl_Virus" },
                    { "Tomato_mosaic_virus_yeni", "Tomato__Tomato_mosaic_virus" },
                    { "Tomato___Tomato_mosaic_virus", "Tomato__Tomato_mosaic_virus" },
                    { "Tomato_healthy", "Tomato___healthy" },
                    { "tomato_healthy_yeni", "Tomato___healthy" },
                    { "Tomato___Spider_mites Two-spotted_spider_mite", "Tomato_Spider_mites_Two_spotted_spider_mite" },
                };

                foreach (var map in labelMap)
                {
                    if (diseaseData.ContainsKey(map.Value))
                    {
                        diseaseData[map.Key] = diseaseData[map.Value];
                    }
                }

                var solutionsCache = new Dictionary<string, Solution>();

                foreach (var (label, (name, symptoms, solution, cause, prevention)) in diseaseData)
                {
                    if (!solutionsCache.ContainsKey(solution))
                    {
                        var newSolution = new Solution 
                        { 
                            Title = $"{name} için Çözüm Önerileri", 
                            Description = solution 
                        };
                        solutionsCache.Add(solution, newSolution);
                        context.Solutions.Add(newSolution);
                    }
                    var currentSolution = solutionsCache[solution];

                    var newDisease = new Disease
                    {
                        PredictionLabel = label.ToLower(),
                        Name = name,
                        Description = $"{name}, bitkinin verimini ve sağlığını doğrudan etkileyen bir durumdur.",
                        Symptoms = symptoms,
                        Cause = cause,
                        Prevention = prevention,
                        DiseaseSolutions = new List<DiseaseSolution>()
                    };

                    context.Diseases.Add(newDisease);

                    context.DiseaseSolutions.Add(new DiseaseSolution 
                    { 
                        Disease = newDisease, 
                        Solution = currentSolution 
                    });
                }

                if (!context.Tips.Any())
                {
                    var tips = new[]
                    {
                        // Domates 
                        new Tip { PlantName = "Domates", Content = "Domates biraz nazlıdır ama bizle kolay! Ona bol bol güneş verin, o da size lezzet versin." },
                        new Tip { PlantName = "Domates", Content = "Sabahları sulanan domatesin keyfi yerine gelir. Yaprakları değil, toprağı sulamayı unutma!" },
                        new Tip { PlantName = "Domates", Content = "Domatesler desteklenmeyi sever. Onlara bir sırık veya kafes vererek 'omuz verin', boyları uzasın." },
                        new Tip { PlantName = "Domates", Content = "Fazla yaprakları budamaktan çekinme. Bu, kuaföre gitmek gibidir, hem hava alır hem meyveleri güzelleşir." },

                        // Biber
                        new Tip { PlantName = "Biber", Content = "Biberler sıcak kanlıdır! Soğuk havaları pek sevmezler, onları ılık tutmaya çalışın." },
                        new Tip { PlantName = "Biber", Content = "Acı biber mi yetiştiriyorsun? Unutma, biraz su stresi onları daha da 'sinirli' ve acı yapabilir!" },
                        new Tip { PlantName = "Biber", Content = "Biberlerin toprağı nemli kalsın ama göle dönmesin. Ayaklarının suda kalmasından hiç hoşlanmazlar." },

                        // Patates 
                        new Tip { PlantName = "Patates", Content = "Patatesler sürprizleri sever! Onları toprağın altına gizleyin ve hasat zamanı hazine avına çıkın." },
                        new Tip { PlantName = "Patates", Content = "Bitki boyu uzadıkça diplerine toprak yığ. Ne kadar çok toprak, o kadar çok patates demektir!" },
                        new Tip { PlantName = "Patates", Content = "Patates çiçeklerini koparmak, bitkinin enerjisini yumrulara vermesine yardımcı olur. Bırakın çiçeği, bize patatesi lazım!" }
                    };
                    context.Tips.AddRange(tips);
                }

                context.SaveChanges();
            }
        }
    }
}