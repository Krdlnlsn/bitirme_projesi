import 'package:hive/hive.dart';

part 'bitki_analizi.g.dart'; // Hive için otomatik oluşturulacak dosya

@HiveType(typeId: 0) // Hive’a bunu kaydetmesini söylüyoruz
class BitkiAnalizi extends HiveObject {
  @HiveField(0)
  late String imagePath; // Fotoğraf yolu

  @HiveField(1)
  late String hastalik; // Hastalık adı

  @HiveField(2)
  late double guvenOrani; // Güven oranı

  @HiveField(3)
  late DateTime tarih; // Analiz tarihi

  @HiveField(4)
  List<dynamic>? mesajlar; // Sohbet/Konuşma geçmişini tutacak liste
}