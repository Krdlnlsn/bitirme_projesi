using Microsoft.AspNetCore.Mvc;

namespace BitkiRehberiAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        [HttpPost]
        public IActionResult Chat([FromBody] ChatRequest request)
        {
            string soru = request.Question.ToLower();

            // 1. Bitkiyi bul
            string bitki = BitkiBul(soru);

            if (bitki == null)
            {
                return Ok(new { answer = "Lütfen sorunuzu sorarken bitki adını belirtiniz (domates, biber, patates)." });
            }

            // 2. Model input
            var input = new BitkiModeli.ModelInput()
            {
                Bitki = bitki,
                Soru = soru
            };

            // 3. ML tahmini
            var prediction = BitkiModeli.Predict(input);
            string kategori = prediction.PredictedLabel;

            // 4. Alt soru tipi (nasıl / ne zaman vs)
            string altTip = AltSoruTipiBul(soru);

            // 5. Cevap üret
            string cevap = CevapGetir(bitki, kategori, altTip);

            return Ok(new { answer = cevap });
        }

        // 🔍 Bitki tespiti
        private string BitkiBul(string soru)
        {
            if (soru.Contains("domates"))
                return "Domates";

            if (soru.Contains("biber"))
                return "Biber";

            if (soru.Contains("patates"))
                return "Patates";

            return null;
        }

        // 🧠 Alt soru tipi tespiti
        private string AltSoruTipiBul(string soru)
        {
            if (soru.Contains("ne zaman") || soru.Contains("hangi ay"))
                return "Zaman";

            if (soru.Contains("nasıl") || soru.Contains("ne şekilde"))
                return "Nasil";

            if (soru.Contains("kaç") || soru.Contains("ne kadar"))
                return "Miktar";

            return "Genel";
        }

        // 🎯 Cevap üretme
        private string CevapGetir(string bitki, string kategori, string altTip)
        {
            bitki = bitki.ToLower();

            // ================= DOMATES =================
            if (bitki == "domates")
            {
                switch (kategori)
                {
                    case "Ekim_Dikim":

                        if (altTip == "Zaman")
                            return "Domates genellikle ilkbaharda, don tehlikesi geçtikten sonra ekilir.";

                        if (altTip == "Nasil")
                            return "Domates fideleri 40-60 cm aralıklarla, kökleri zarar görmeyecek şekilde dikilmelidir.";

                        return "Domates ekimi hakkında zaman veya yöntem ile ilgili soru sorabilirsiniz.";

                    case "Sulama":

                        if (altTip == "Zaman")
                            return "Domatesler genellikle toprak kurudukça sulanmalıdır ve sabah saatleri tercih edilmelidir. Yaz aylarında bu süre daha sık olabilir.";

                        if (altTip == "Nasil")
                            return "Domates sularken suyu doğrudan köke vermeli, yapraklara su değdirmemelisiniz.";

                        if (altTip == "Miktar")
                            return "Domates sularken toprağın derinlerine ulaşacak kadar su verilmelidir.";

                        return "Domatesler düzenli olarak, toprak kurudukça sulanmalıdır.";

                    case "Isik_Ortam":
                        return "Domates günde en az 6-8 saat güneş ışığı almalıdır.";

                    case "Toprak_Gubre":
                        return "Domates organik madde açısından zengin ve iyi drenajlı toprakları sever.";

                    case "Budama_Bakim":
                        return "Domateste koltuk alma yapılmalı ve fazla dallar temizlenmelidir.";

                    case "Hasat":
                        return "Domatesler genellikle Temmuz - Eylül ayları arasında, tamamen kızardığında hasat edilmelidir. Yaz sonuna doğru olgunlaşma artar ve düzenli kontrol edilerek toplanmalıdır.";

                    default:
                        return "Domates hakkında daha spesifik bir soru sorabilirsiniz.";
                }
            }

            // ================= BİBER =================
            else if (bitki == "biber")
            {
                switch (kategori)
                {
                    case "Ekim_Dikim":

                        if (altTip == "Zaman")
                            return "Biber fideleri ilkbaharda, don riski geçtikten sonra dikilmelidir.";

                        if (altTip == "Nasil")
                            return "Biber fideleri 30-40 cm aralıklarla, güneş alan bir yere dikilmelidir.";

                        return "Biber ekimi hakkında zaman veya yöntem ile ilgili soru sorabilirsiniz.";

                    case "Sulama":

                        if (altTip == "Zaman")
                            return "Biberler toprak kurudukça sulanmalıdır. Özellikle sıcak havalarda daha sık sulama gerekir.";

                        if (altTip == "Nasil")
                            return "Biber sularken suyu köke vermeli ve yaprakları ıslatmamaya dikkat etmelisiniz.";

                        if (altTip == "Miktar")
                            return "Biber sularken toprağın tamamen nemlenmesini sağlayacak kadar su verilmelidir.";

                        return "Biberler düzenli sulanmalı ve toprak nemli tutulmalıdır.";

                    case "Isik_Ortam":
                        return "Biber sıcak iklimi sever ve bol güneş ister.";

                    case "Toprak_Gubre":
                        return "Biber verimli ve organik madde açısından zengin toprakları sever.";

                    case "Budama_Bakim":
                        return "Biber bitkisi gerektiğinde budanmalı ve desteklenmelidir.";

                    case "Hasat":
                        return "Biberler genellikle Temmuz - Ekim ayları arasında, tam olgunluğa ulaştığında hasat edilmelidir. Renk değiştirmeye başladığında düzenli olarak toplanabilir.";

                    default:
                        return "Biber hakkında daha spesifik bir soru sorabilirsiniz.";
                }
            }

            // ================= PATATES =================
            else if (bitki == "patates")
            {
                switch (kategori)
                {
                    case "Ekim_Dikim":

                        if (altTip == "Zaman")
                            return "Patates genellikle ilkbaharda ekilir.";

                        if (altTip == "Nasil")
                            return "Patates tohumları 10-15 cm derine, gözleri yukarı bakacak şekilde yerleştirilmelidir.";

                        return "Patates ekimi hakkında zaman veya yöntem ile ilgili soru sorabilirsiniz.";

                    case "Sulama":

                        if (altTip == "Zaman")
                            return "Patatesler genellikle toprak kurudukça sulanmalıdır. Özellikle sıcak havalarda haftada 2-3 kez kontrol edilmesi önerilir.";

                        if (altTip == "Nasil")
                            return "Patates sularken suyu doğrudan toprağa vermeli ve yaprakları ıslatmamaya dikkat etmelisiniz. Toprak nemli kalmalı ama çamur olmamalıdır.";

                        if (altTip == "Miktar")
                            return "Patates sularken toprağın üst kısmı değil, köklerin bulunduğu derinlik nemlenecek kadar su verilmelidir.";

                        return "Patatesler toprak kurudukça sulanmalı ve suyun köklerde birikmemesine dikkat edilmelidir.";

                    case "Isik_Ortam":
                        return "Patates serin iklimi tercih eder.";

                    case "Toprak_Gubre":
                        return "Patates gevşek ve kumlu toprakları sever.";

                    case "Budama_Bakim":
                        return "Patateste boğaz doldurma işlemi yapılmalıdır.";

                    case "Hasat":
                        return "Patatesler genellikle Haziran - Ağustos ayları arasında, bitkinin yaprakları sararıp kuruduğunda hasat edilir. Yaz ortasında söküm işlemi yapılır.";

                    default:
                        return "Patates hakkında daha spesifik bir soru sorabilirsiniz.";
                }
            }

            return "Bu bitki hakkında bilgi bulunamadı.";
        }
    }
}