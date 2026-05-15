
import os

file_path = r"c:\Users\casper\Desktop\bitirme_projesi-main\ciftci_chatbot\PlantPlusChatbot.Api\Data\training_data.csv"

# Dosyayı oku (Hatalı karakterleri yok sayarak)
try:
    with open(file_path, "r", encoding="utf-8") as f:
        content = f.read()
except UnicodeDecodeError:
    with open(file_path, "r", encoding="latin-1") as f:
        content = f.read()

# Bilinen bozuk karakterleri düzelt (Örnek: \n yerine ı, ş vb.)
# (Eğer manuel eklemede \n şeklinde bozulmuşsa onları da temizleyelim)
content = content.replace("", "ı").replace("\n", "").replace("\\", "")

# Tekrar UTF-8 olarak kaydet
with open(file_path, "w", encoding="utf-8-sig") as f:
    f.write(content)

print("✅ Dosya başarıyla UTF-8 (BOM) formatına çevrildi ve temizlendi.")
