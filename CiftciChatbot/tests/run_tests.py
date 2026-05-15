import requests
import json
import time

API_URL = "http://localhost:8000/analyze"

test_cases = [
    # ÇÖZÜM
    ("C-01", "Domateslerimde kahverengi lekelere ne yapayım?", "ÇÖZÜM"),
    ("C-02", "Bu hastalığa nasıl çözüm bulabilirim?", "ÇÖZÜM"),
    ("C-03", "Bitkimi kurtarmak için hangi adımları izlemeliyim?", "ÇÖZÜM"),
    ("C-04", "Yapraklardaki kurumaya karşı ne yapılması gerekir?", "ÇÖZÜM"),
    ("C-05", "Bu sorunu çözmek için bana bir yol gösterir misiniz?", "ÇÖZÜM"),
    ("C-06", "kahverengiliklere ne yapıcam?", "ÇÖZÜM"),
    ("C-07", "buna napıcaz usta?", "ÇÖZÜM"),
    ("C-08", "yapraklar kurudu napim?", "ÇÖZÜM"),
    ("C-09", "domatesler hastalandı naapmam lazım?", "ÇÖZÜM"),
    ("C-10", "çaresi ne bunun?", "ÇÖZÜM"),
    ("C-11", "buna yapıcaklarım?", "ÇÖZÜM"),
    ("C-12", "bi hal çaresi?", "ÇÖZÜM"),
    ("C-13", "kurtarmanın yolu?", "ÇÖZÜM"),
    ("C-14", "ne etsek geçer bu?", "ÇÖZÜM"),
    ("C-15", "düzelmesi için?", "ÇÖZÜM"),
    ("C-16", "makineye mi vuralım söküp atalım mı?", "ÇÖZÜM"),
    ("C-17", "kurtulur mu sence bu saatten sonra?", "ÇÖZÜM"),
    ("C-18", "bitti bu tarla, yapacak bişey kaldı mı?", "ÇÖZÜM"),
    ("C-19", "buna okunmuş su mu dökek napak?", "ÇÖZÜM"),
    ("C-20", "kökünden sökmeden halledilir mi?", "ÇÖZÜM"),
    # NEDEN
    ("N-01", "Yapraklardaki bu sararmanın sebebi nedir?", "NEDEN"),
    ("N-02", "Bitkimin hastalanmasına ne yol açmış olabilir?", "NEDEN"),
    ("N-03", "Bu lekeler neden ortaya çıkıyor?", "NEDEN"),
    ("N-04", "Hastalığın kaynağı hava durumu mu?", "NEDEN"),
    ("N-05", "Domateslerimde bu durumun oluşma nedeni ne olabilir?", "NEDEN"),
    ("N-06", "niye oldu bu?", "NEDEN"),
    ("N-07", "nerden geldi bu illet?", "NEDEN"),
    ("N-08", "sebebi ne bunun usta?", "NEDEN"),
    ("N-09", "neden kurudu bu yapraklar?", "NEDEN"),
    ("N-10", "hastalıgın sebebi ne ola ki?", "NEDEN"),
    ("N-11", "havadan mı topraktan mı?", "NEDEN"),
    ("N-12", "suçlusu ne bunun?", "NEDEN"),
    ("N-13", "neyden kaynaklı?", "NEDEN"),
    ("N-14", "nereden bulaştı?", "NEDEN"),
    ("N-15", "durduk yere niye böyle oldu?", "NEDEN"),
    ("N-16", "rüzgar mı çarptı bunu?", "NEDEN"),
    ("N-17", "nazara mı geldi bu bitki ne oldu buna?", "NEDEN"),
    ("N-18", "dün iyiydi bugün noldu buna böyle?", "NEDEN"),
    ("N-19", "komsunun tarladan mı atladı bu?", "NEDEN"),
    ("N-20", "kimin ahını aldık da böyle oldu?", "NEDEN"),
    # DURUM
    ("D-01", "Bitkimin mevcut durumu hakkında bilgi verir misiniz?", "DURUM"),
    ("D-02", "Bu belirtiler ciddi bir hastalığın işareti mi?", "DURUM"),
    ("D-03", "Tarlanın genel sağlık durumu sizce nasıl görünüyor?", "DURUM"),
    ("D-04", "Yapraklardaki bu lekeler normal bir durum mu?", "DURUM"),
    ("D-05", "Hastalık şu an hangi evrede?", "DURUM"),
    ("D-06", "bitkinin hali ne böyle?", "DURUM"),
    ("D-07", "cok mu kötü durumdayız?", "DURUM"),
    ("D-08", "ölüyo mu bu?", "DURUM"),
    ("D-09", "durum ne sence?", "DURUM"),
    ("D-10", "ciddi mi bu abi?", "DURUM"),
    ("D-11", "toparlar mı bu?", "DURUM"),
    ("D-12", "gidici mi bu?", "DURUM"),
    ("D-13", "yaşar mı sence?", "DURUM"),
    ("D-14", "umut var mı?", "DURUM"),
    ("D-15", "normal mi sence şu görüntü?", "DURUM"),
    ("D-16", "bunda iş var mı daha?", "DURUM"),
    ("D-17", "çöpe mi atalım?", "DURUM"),
    ("D-18", "fişini çekelim mi bunun?", "DURUM"),
    ("D-19", "yolun sonu mu?", "DURUM"),
    ("D-20", "buna daha emek verilir mi?", "DURUM"),
    # İLAÇ
    ("I-01", "Bu hastalık için hangi tarım ilacını kullanmalıyım?", "İLAÇ"),
    ("I-02", "Fungisit uygulaması yapmak gerekir mi?", "İLAÇ"),
    ("I-03", "Kimyasal mücadele için hangi etken maddeyi önerirsiniz?", "İLAÇ"),
    ("I-04", "İlaçlama dozajı ve zamanlaması nasıl olmalı?", "İLAÇ"),
    ("I-05", "Bu böceklere karşı hangi ilacı sıkayım?", "İLAÇ"),
    ("I-06", "ne sıkayım buna?", "İLAÇ"),
    ("I-07", "zehir atacam ne atayım?", "İLAÇ"),
    ("I-08", "ilaç ismi ver bana.", "İLAÇ"),
    ("I-09", "hangi ilacı basalım tarlaya?", "İLAÇ"),
    ("I-10", "gülleci bulamacı iyi gelir mi?", "İLAÇ"),
    ("I-11", "eczaneden ne alayım?", "İLAÇ"),
    ("I-12", "buna ne vuralım?", "İLAÇ"),
    ("I-13", "bir şey atmak lazım mı?", "İLAÇ"),
    ("I-14", "zehir vakti geldi mi?", "İLAÇ"),
    ("I-15", "sprey yapsam geçer mi?", "İLAÇ"),
    ("I-16", "kükürt bassam yakar mıyım?", "İLAÇ"),
    ("I-17", "üstüne aspirin eritip döksem olur mu?", "İLAÇ"),
    ("I-18", "zehri dayayalım mı köküne?", "İLAÇ"),
    ("I-19", "komşu falanca ilacı sıkmış ben de sıkayım mı?", "İLAÇ"),
    ("I-20", "ağır bişey mi sıkmak lazım hafif mi?", "İLAÇ"),
    # ÖNLEM
    ("O-01", "Bu hastalığın diğer bitkilere sıçramaması için ne gibi önlemler almalıyım?", "ÖNLEM"),
    ("O-02", "Gelecek yıl aynı sorunu yaşamamak için ne yapabilirim?", "ÖNLEM"),
    ("O-03", "Hastalıktan korunmak adına kültürel önlemler nelerdir?", "ÖNLEM"),
    ("O-04", "Önleyici olarak ilaçlama yapmak mantıklı mı?", "ÖNLEM"),
    ("O-05", "Seraları nasıl havalandırmalıyım ki bu küf oluşmasın?", "ÖNLEM"),
    ("O-06", "seneye nolcak nasıl koruncaz?", "ÖNLEM"),
    ("O-07", "diğerlerine bulaşmasın napak?", "ÖNLEM"),
    ("O-08", "baştan ne yapmak lazımdı?", "ÖNLEM"),
    ("O-09", "önlem olarak ne diyosun?", "ÖNLEM"),
    ("O-10", "yayılmasın diye napcaz?", "ÖNLEM"),
    ("O-11", "önüne nasıl geçeriz?", "ÖNLEM"),
    ("O-12", "tekrar etmesin diye?", "ÖNLEM"),
    ("O-13", "baştan engellemek için?", "ÖNLEM"),
    ("O-14", "korumak için?", "ÖNLEM"),
    ("O-15", "bulaşmasını durdurmak için?", "ÖNLEM"),
    ("O-16", "seneye tarlayı nadasa mı bırakalım?", "ÖNLEM"),
    ("O-17", "tohumu mu değiştirek seneye?", "ÖNLEM"),
    ("O-18", "yan tarlaya geçmeden sınırı nasıl çizelim?", "ÖNLEM"),
    ("O-19", "suyu kesersem durur mu?", "ÖNLEM"),
    ("O-20", "hastalık gelmeden napmak lazımdı ki?", "ÖNLEM"),
]

mapping = {
    "NEDEN ANALİZİ": "NEDEN",
    "ÇÖZÜM": "ÇÖZÜM",
    "DURUM DEĞERLENDİRME": "DURUM",
    "MÜDAHALE / İLAÇ": "İLAÇ"
}

def run_suite(suite_name, cases):
    results = []
    correct_count = 0
    print(f"\n======================================", flush=True)
    print(f"--- Running {suite_name} ({len(cases)} cases) ---", flush=True)
    print(f"======================================", flush=True)
    
    for cid, text, expected in cases:
        try:
            payload = {"text": text, "disease_tag": "Tomato_Early_blight"}
            response = requests.post(API_URL, json=payload, timeout=10)
            
            if response.status_code != 200:
                 print(f"[{cid}] API Error {response.status_code}: {response.text}", flush=True)
                 results.append({
                    "id": cid, "text": text, "expected": expected,
                    "predicted": f"ERROR_{response.status_code}", "confidence": 0, "correct": False
                })
                 continue

            data = response.json()
            raw_intent = data.get("intent", "UNKNOWN")
            predicted = mapping.get(raw_intent, raw_intent)
            confidence = data.get("confidence", 0)
            
            is_correct = (predicted == expected)
            if is_correct:
                correct_count += 1
                
            results.append({
                "id": cid, "text": text, "expected": expected,
                "predicted": predicted, "confidence": confidence, "correct": is_correct
            })
            
            status = "PASS" if is_correct else "FAIL"
            print(f"[{cid}] Expected: {expected:<6} | Predicted: {predicted:<6} ({confidence:.2f}) -> {status}", flush=True)
            
        except Exception as e:
            print(f"[{cid}] Exception: {e}", flush=True)
            results.append({
                "id": cid, "text": text, "expected": expected,
                "predicted": "EXCEPTION", "confidence": 0, "correct": False
            })

    accuracy = (correct_count / len(cases)) * 100 if cases else 0
    print(f"\n>>> {suite_name} Accuracy: {accuracy:.1f}% ({correct_count}/{len(cases)})\n")
    
    filename = f"{suite_name.lower().replace(' ', '_')}_results.json"
    with open(filename, "w", encoding="utf-8") as f:
        json.dump(results, f, ensure_ascii=False, indent=2)

if __name__ == "__main__":
    # Testleri ikiye böl: 01-10 (Baseline), 11-20 (Stress)
    baseline_cases = [tc for tc in test_cases if int(tc[0].split('-')[1]) <= 10]
    stress_cases = [tc for tc in test_cases if int(tc[0].split('-')[1]) > 10]
    
    run_suite("Baseline Test", baseline_cases)
    run_suite("Stress Test", stress_cases)
    
    print("Tests completed. Results saved to JSON files.", flush=True)
