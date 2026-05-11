import 'package:flutter/material.dart';
import 'dart:async';
import 'package:image_picker/image_picker.dart';
import 'dart:io';

import 'package:hive_flutter/hive_flutter.dart';
import 'bitki_analizi.dart'; // bizim Hive modelimiz

import 'package:dio/dio.dart';
import 'package:image/image.dart' as img;
import 'dart:ui';

import 'package:url_launcher/url_launcher.dart';
import 'package:intl/intl.dart';

import 'dart:convert'; // JSON işlemleri için eklendi 19.04.2026


void main() async {
  WidgetsFlutterBinding.ensureInitialized(); // async işlemler için gerekli    ~16.12.25

  // Hive’ı başlatıyoruz
  await Hive.initFlutter();

  // Modeli kaydediyoruz
  Hive.registerAdapter(BitkiAnaliziAdapter());

  // Kutuyu açıyoruz, buraya verileri saklayacağız
  await Hive.openBox<BitkiAnalizi>('gecmisBox');

  // Uygulamayı başlat
  runApp(const BitkiHastalikApp());
}


class BitkiHastalikApp extends StatelessWidget {
  const BitkiHastalikApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'Bitki Hastalık Tespiti',
      theme: ThemeData(
        scaffoldBackgroundColor: const Color(0xFFEAF2E1), // açık yeşil arka plan
        appBarTheme: AppBarTheme(
          backgroundColor: Colors.green.shade900,
          foregroundColor: Colors.white,
        ),
      ),
      home: const SplashScreen(),
    );
  }
}

class SplashScreen extends StatefulWidget {
  const SplashScreen({super.key});

  @override
  State<SplashScreen> createState() => _SplashScreenState();
}

class _SplashScreenState extends State<SplashScreen> {
  @override
  void initState() {
    super.initState();
    Timer(const Duration(seconds: 2), () {
      Navigator.of(context).pushReplacement(
        MaterialPageRoute(builder: (_) => const MainPage()),
      );
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Stack(
        children: [
          // arka plan fotoyu (errorBuilder ile güvenli)
          SizedBox.expand(
            child: Image.asset(
              'assets/images/splash_ekran_foto.jpeg', // uzantıyı kontrol et (.png veya .jpg)
              fit: BoxFit.cover,
              errorBuilder: (context, error, stackTrace) {
                debugPrint('Splash image load error: $error');
                return Container(color: const Color(0xFFEAF2E1)); // fallback renk
              },
            ),
          ),

          // İçerik
          Padding(
            padding: const EdgeInsets.all(24.0),
            child: Column(
              children: [
                const Spacer(),
                Container(
                  width: 120,
                  height: 120,
                  decoration: const BoxDecoration(shape: BoxShape.circle),
                  child: Center(
                    child: Image.asset(
                      'assets/images/uyg_logo.png',
                      width: 120,
                      height: 120,
                      fit: BoxFit.contain,
                      errorBuilder: (context, error, stackTrace) {
                        debugPrint('uyg_logo load error: $error');
                        return const SizedBox();
                      },
                    ),
                  ),
                ),
                const SizedBox(height: 30),
                const Text(
                  'Uygulama Yükleniyor...',
                  style: TextStyle(
                    fontSize: 16,
                    color: Colors.white,
                    fontWeight: FontWeight.w500,
                  ),
                ),
                const SizedBox(height: 15),
                LinearProgressIndicator(
                  color: Colors.white,
                  backgroundColor: Colors.white30,
                  minHeight: 6,
                ),
                const Spacer(),
                const Text(
                  'Bitki Hastalık Tespit ve\nÇözüm Uygulaması',
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    fontSize: 18,
                    color: Colors.white,
                    fontWeight: FontWeight.bold,
                  ),
                ),
                const SizedBox(height: 10),
                const Text(
                  'Doğayı koru, sağlıklı bitkiler yetiştir.',
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    fontSize: 14,
                    color: Colors.white,
                  ),
                ),
                const SizedBox(height: 20),
              ],
            ),
          ),
        ],
      ),
    );
  }
}


// Alt navigasyon bar yapısı
class MainPage extends StatefulWidget {
  const MainPage({super.key});

  @override
  State<MainPage> createState() => _MainPageState();
}

class _MainPageState extends State<MainPage> {
  int _selectedIndex = 0;

  final List<Widget> _pages = [
    const HomePage(),
    const HistoryPage(),
    const InfoPage(),
    const SettingsPage(),
  ];

  void _onItemTapped(int index) {
    setState(() {
      _selectedIndex = index;
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      extendBody: true, //  arka plan resmini navigation bar altına uzatır
      body: _pages[_selectedIndex],
      // MainPage içindeki BottomNavigationBar kısmı
      bottomNavigationBar: ClipRRect(
        borderRadius: const BorderRadius.only(
          topLeft: Radius.circular(0),   //  DÜZ
          topRight: Radius.circular(0),  //  DÜZ
        ),
        child: BackdropFilter(
          filter: ImageFilter.blur(sigmaX: 12, sigmaY: 12),
          child: Container(
            decoration: BoxDecoration(
              color: const Color(0xFF1B5E20).withOpacity(0.85), //  KOYU YEŞİL
              borderRadius: const BorderRadius.only(
                topLeft: Radius.circular(0),   //  DÜZ
                topRight: Radius.circular(0),  //  DÜZ
              ),
              border: Border(
                top: BorderSide(
                  color: Colors.white.withOpacity(0.25), // cam çizgisi
                ),
              ),
            ),
            child: BottomNavigationBar(
              backgroundColor: Colors.transparent,
              elevation: 0,
              type: BottomNavigationBarType.fixed,
              currentIndex: _selectedIndex,
              selectedItemColor: Colors.white,
              unselectedItemColor: Colors.white,
              onTap: _onItemTapped,
              items: const [
                BottomNavigationBarItem(
                  icon: Icon(Icons.home),
                  label: 'Ana Sayfa',
                ),
                BottomNavigationBarItem(
                  icon: Icon(Icons.history),
                  label: 'Geçmiş',
                ),
                BottomNavigationBarItem(
                  icon: Icon(Icons.menu_book),
                  label: 'Bitki Asistanı',
                ),
                BottomNavigationBarItem(
                  icon: Icon(Icons.settings),
                  label: 'Ayarlar',
                ),
              ],
            ),
          ),
        ),
      ),



    );
  }
}


//  ANA SAYFA
class HomePage extends StatefulWidget {
  const HomePage({super.key});

  @override
  State<HomePage> createState() => _HomePageState();
}

class _HomePageState extends State<HomePage> {
  File? _image;
  final ImagePicker _picker = ImagePicker();

  bool _isLoading = false; //  LOADING STATE


  Future<void> _takePhoto() async {
    // maxWidth ve maxHeight ekleyerek fotoğrafın boyutunu baştan küçültüyoruz
    final XFile? photo = await _picker.pickImage(
      source: ImageSource.camera,
      maxWidth: 1024,
      maxHeight: 1024,
      imageQuality: 85, // Kaliteyi %85'e çekmek boyutu ciddi oranda düşürdük
    );

    if (photo != null) {
      setState(() {
        _image = File(photo.path);
      });
    }
  }

  Future<void> _pickFromGallery() async {
    final XFile? image = await _picker.pickImage(source: ImageSource.gallery);
    if (image != null) {
      setState(() {
        _image = File(image.path);
      });
    }
  }

  void _analyzeImage() async {
    if (_image == null) return;

    setState(() {
      _isLoading = true; //  LOADING BAŞLA
    });


    try {
      // 1-Fotoğrafı JPEG formatına çevirdik
      final bytes = await _image!.readAsBytes();
      final imageDecoded = img.decodeImage(bytes);
      if (imageDecoded == null) throw Exception("Resim okunamadı");

      final jpegBytes = img.encodeJpg(imageDecoded, quality: 90);

      // 2-Dio ile Multipart gönderdik
      final dio = Dio();
      final formData = FormData.fromMap({
        'File': MultipartFile.fromBytes(
          jpegBytes,
          filename: 'temp_image.jpeg',
        ),
      });

      final response = await dio.post(
        'http://10.0.2.2:5089/api/Prediction',
        data: formData,
        options: Options(
          followRedirects: true,
          validateStatus: (status) => true,
          contentType: 'multipart/form-data',
          responseType: ResponseType.json,
        ),
      );

      if (response.statusCode == 200) {
        await Navigator.push(
          context,
          MaterialPageRoute(
            builder: (_) => AnalysisResultPage(
              image: _image!,
              disease: response.data['predictedDiseaseName'],
              confidence: (response.data['confidence'] as num).toDouble(),
             /* description: response.data['symptoms'],
              advice: response.data['suggestedSolutions'][0]['description'],
              reason: response.data['cause'],          direkt silebilirsin bunuu
              donts: response.data['prevention'],*/
            ),
          ),
        );

        // GERİ DÖNÜNCE FOTOĞRAFI TEMİZLE
        setState(() {
          _image = null;
        });
      } else {
        throw Exception("API Hatası: ${response.statusCode}");
      }
    } catch (e) {
      String message = 'Bilinmeyen Hata';
      if (e is DioException) {
        message = 'API Hatası: ${e.response?.statusCode} ${e.message}';
      } else {
        message = e.toString();
      }
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(message)),
      );
    } finally {
      setState(() {
        _isLoading = false; // LOADING BİTİR
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      extendBodyBehindAppBar: true,
      appBar: PreferredSize(
        preferredSize: const Size.fromHeight(75),
        child: AppBar(
          elevation: 0,
          backgroundColor: Colors.transparent,
          automaticallyImplyLeading: false,
          flexibleSpace: Container(
            padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
            decoration: const BoxDecoration(
              gradient: LinearGradient(
                colors: [
                  Color(0xFF1B5E20),
                  Color(0xFF43A047),
                ],
                begin: Alignment.topLeft,
                end: Alignment.bottomRight,
              ),
              borderRadius: BorderRadius.only(
                bottomLeft: Radius.circular(24),
                bottomRight: Radius.circular(24),
              ),
            ),
            child: Row(
              children: [
                Container(
                  padding: const EdgeInsets.all(10),
                  decoration: BoxDecoration(
                    color: Colors.white.withOpacity(0.2),
                    shape: BoxShape.circle,
                  ),
                  child: const Icon(Icons.home, color: Colors.white),
                ),
                const SizedBox(width: 12),
                const Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      Text(
                        'Ana Sayfa',
                        style: TextStyle(
                          color: Colors.white,
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      SizedBox(height: 2),
                      Text(
                        'Bitki hastalığı analizi',
                        style: TextStyle(
                          color: Colors.white70,
                          fontSize: 12,
                        ),
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ),
        ),
      ),

      body: Stack(
        children: [
          //  ARKA PLAN
          SizedBox.expand(
            child: Padding(
              padding: const EdgeInsets.only(top: 75),
              child: Image.asset(
                'assets/images/bg6.jpeg',
                fit: BoxFit.cover,
              ),
            ),
          ),


          //  ANA İÇERİK
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 24.0, vertical: 32.0),
            child: Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                const Text(
                  'Bitkinizin hastalığını teşhis etmek için bir fotoğraf yükleyin.',
                  textAlign: TextAlign.center,
                  style: TextStyle(
                    fontSize: 18,
                    color: Colors.white,
                    fontWeight: FontWeight.w500,
                    shadows: [
                      Shadow(
                        offset: Offset(0, 1),
                        blurRadius: 3,
                        color: Colors.black54,
                      )
                    ],
                  ),
                ),
                const SizedBox(height: 20),

                if (_image != null)
                  Container(
                    margin: const EdgeInsets.only(bottom: 20),
                    height: 200,
                    decoration: BoxDecoration(
                      borderRadius: BorderRadius.circular(15),
                      image: DecorationImage(
                        image: FileImage(_image!),
                        fit: BoxFit.cover,
                      ),
                    ),
                  ),

                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton.icon(
                    onPressed: _takePhoto,
                    icon: const Icon(Icons.camera_alt, color: Colors.white),
                    label: const Text('Fotoğraf Çek', style: TextStyle(color: Colors.white)),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.green.shade900,
                      padding: const EdgeInsets.symmetric(vertical: 16),
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(25),
                      ),
                    ),
                  ),
                ),

                const SizedBox(height: 20),

                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton.icon(
                    onPressed: _pickFromGallery,
                    icon: const Icon(Icons.photo_library, color: Colors.white),
                    label: const Text('Galeriden Seç', style: TextStyle(color: Colors.white)),
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.green.shade900,
                      padding: const EdgeInsets.symmetric(vertical: 16),
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(25),
                      ),
                    ),
                  ),
                ),

                const SizedBox(height: 20),

                if (_image != null)
                  SizedBox(
                    width: double.infinity,
                    child: ElevatedButton.icon(
                      onPressed: _analyzeImage,
                      icon: const Icon(Icons.analytics, color: Colors.white),
                      label: const Text('Analiz Et', style: TextStyle(color: Colors.white)),
                      style: ElevatedButton.styleFrom(
                        backgroundColor: Colors.green.shade900,
                        padding: const EdgeInsets.symmetric(vertical: 16),
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(25),
                        ),
                      ),
                    ),
                  ),
              ],
            ),
          ),

          // LOADING OVERLAY
          if (_isLoading)
            Container(
              color: Colors.black.withOpacity(0.6),
              child: const Center(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    CircularProgressIndicator(color: Colors.white),
                    SizedBox(height: 16),
                    Text(
                      'Analiz ediliyor...\nLütfen bekleyiniz',
                      textAlign: TextAlign.center,
                      style: TextStyle(color: Colors.white, fontSize: 16),
                    ),
                  ],
                ),
              ),
            ),
        ],
      ),
    );
  }
}

class AnalysisResultPage extends StatefulWidget {
  final File image;
  final String disease;
  final double confidence;
  final bool yeniAnaliz;
  final List<dynamic>? kayitliMesajlar;

  const AnalysisResultPage({
    super.key,
    required this.image,
    required this.disease,
    required this.confidence,
    this.yeniAnaliz = true,
    this.kayitliMesajlar,
  });

  @override
  State<AnalysisResultPage> createState() => _AnalysisResultPageState();
}

class _AnalysisResultPageState extends State<AnalysisResultPage> {
  static const Color primaryGreen = Color(0xFF388E3C);
  static const Color darkGreen = Color(0xFF1B5E20);

  final Dio dio = Dio();
  final TextEditingController controller = TextEditingController();
  final ScrollController scrollController = ScrollController();

  bool kaydedildi = false;
  String selectedMode = "";
  List<Map<String, dynamic>> messages = [];
  bool isWelcomeMessageSent = false;

  BitkiAnalizi? currentAnaliz;
  int savedMessageCount = 0;

  @override
  void initState() {
    super.initState();

    if (!widget.yeniAnaliz && widget.kayitliMesajlar != null) {
      messages = List<Map<String, dynamic>>.from(
          widget.kayitliMesajlar!.map((e) => Map<String, dynamic>.from(e))
      );
      isWelcomeMessageSent = true;
    }
  }

  void kaydetAnaliz() {
    final box = Hive.box<BitkiAnalizi>('gecmisBox');

    currentAnaliz = BitkiAnalizi()
      ..imagePath = widget.image.path
      ..hastalik = widget.disease
      ..guvenOrani = widget.confidence
      ..tarih = DateTime.now()
      ..mesajlar = List<Map<String, dynamic>>.from(messages);

    box.add(currentAnaliz!);
  }

  void guvenliKaydet() {
    if (!widget.yeniAnaliz) return;

    if (kaydedildi && currentAnaliz != null) {
      if (messages.length != savedMessageCount) {
        currentAnaliz!.mesajlar = List<Map<String, dynamic>>.from(messages);
        currentAnaliz!.save();
      }
      return;
    }

    kaydetAnaliz();
    kaydedildi = true;
    savedMessageCount = messages.length;
  }

  void _showInfoDialog(String message, {bool isError = false}) {
    showDialog(
      context: context,
      barrierDismissible: false,
      builder: (BuildContext context) {
        return Dialog(
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(20),
          ),
          child: Padding(
            padding: const EdgeInsets.all(20),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Container(
                  padding: const EdgeInsets.all(14),
                  decoration: BoxDecoration(
                    color: isError ? Colors.orange.withOpacity(0.1) : primaryGreen.withOpacity(0.1),
                    shape: BoxShape.circle,
                  ),
                  child: Icon(
                    isError ? Icons.warning_amber_rounded : Icons.check_circle_outline,
                    color: isError ? Colors.orange : primaryGreen,
                    size: 32,
                  ),
                ),
                const SizedBox(height: 16),
                Text(
                  isError ? 'Uyarı' : 'Bilgi',
                  style: const TextStyle(
                    fontSize: 18,
                    fontWeight: FontWeight.bold,
                  ),
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 8),
                Text(
                  message,
                  style: const TextStyle(
                    fontSize: 14,
                    color: Colors.black87,
                  ),
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 24),
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: isError ? Colors.orange : primaryGreen,
                      foregroundColor: Colors.white,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(12),
                      ),
                      padding: const EdgeInsets.symmetric(vertical: 12),
                    ),
                    onPressed: () => Navigator.pop(context),
                    child: const Text(
                      'Kapat',
                      style: TextStyle(fontWeight: FontWeight.w600, fontSize: 16),
                    ),
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  void manuelKaydet() {
    if (!widget.yeniAnaliz) {
      _showInfoDialog("Bu analiz zaten geçmişte kayıtlı.", isError: true);
      return;
    }

    if (kaydedildi && currentAnaliz != null) {
      if (messages.length == savedMessageCount) {
        _showInfoDialog("Konuşmanın güncel hali zaten kayıtlı!", isError: true);
        return;
      }

      currentAnaliz!.mesajlar = List<Map<String, dynamic>>.from(messages);
      currentAnaliz!.save();
      savedMessageCount = messages.length;

      _showInfoDialog("Konuşma başarıyla güncellendi!");
      return;
    }

    kaydetAnaliz();
    kaydedildi = true;
    savedMessageCount = messages.length;

    _showInfoDialog("Konuşma başarıyla geçmişe kaydedildi!");
  }

  Future<void> sendMessage() async {
    if (selectedMode.isEmpty) {
      _showInfoDialog("Lütfen mesaj göndermeden önce Çiftçi veya Ziraat modunu seçiniz.", isError: true);
      return;
    }

    String text = controller.text.trim();

    if (text.isEmpty) return;

    setState(() {
      messages.add({
        "role": "user",
        "text": text,
        "time": DateTime.now(),
      });
    });

    controller.clear();
    scrollToBottom();

    try {
      // BACKEND YÖNLENDİRMESİ VE JSON YAPISI EKLENDİ
      String baseUrl = (selectedMode == "Çiftçi Modu")
          ? "http://10.0.2.2:8000/analyze"  // Çiftçi Chatbot Portu
          : "http://10.0.2.2:9000/analyze"; // Ziraat Mühendisi Chatbot Portu

      final response = await dio.post(
        baseUrl,
        data: {
          "text": text,
          "disease_tag": widget.disease,
        },
      );

      String answer = response.data["answer"];

      setState(() {
        messages.add({
          "role": "bot",
          "text": answer,
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    } catch (e) {
      setState(() {
        messages.add({
          "role": "bot",
          "text": "Sunucu bağlantısı kurulamadı.",
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    }
  }

  void scrollToBottom() {
    Future.delayed(const Duration(milliseconds: 100), () {
      if (scrollController.hasClients) {
        scrollController.animateTo(
          scrollController.position.maxScrollExtent,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeOut,
        );
      }
    });
  }

  String formatTime(DateTime time) {
    String h = time.hour.toString().padLeft(2, '0');
    String m = time.minute.toString().padLeft(2, '0');
    return "$h:$m";
  }

  Widget buildMessage(Map<String, dynamic> msg) {
    bool isUser = msg["role"] == "user";

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 5),
      child: Row(
        mainAxisAlignment:
        isUser ? MainAxisAlignment.end : MainAxisAlignment.start,
        crossAxisAlignment: CrossAxisAlignment.end,
        children: [
          if (!isUser)
            const CircleAvatar(
              radius: 14,
              backgroundColor: primaryGreen,
              child: Icon(
                Icons.smart_toy,
                color: Colors.white,
                size: 16,
              ),
            ),
          const SizedBox(width: 6),
          Flexible(
            child: Container(
              padding: const EdgeInsets.symmetric(
                horizontal: 14,
                vertical: 10,
              ),
              decoration: BoxDecoration(
                color: isUser ? primaryGreen : Colors.white,
                borderRadius: BorderRadius.circular(16),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    msg["text"],
                    style: TextStyle(
                      color: isUser ? Colors.white : Colors.black87,
                      fontSize: 14,
                      height: 1.4,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(
                    formatTime(msg["time"]),
                    style: TextStyle(
                      fontSize: 10,
                      color: isUser ? Colors.white70 : Colors.grey,
                    ),
                  ),
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget modeButton(String title) {
    bool active = selectedMode == title;

    return GestureDetector(
      onTap: () {
        if (selectedMode == title) return;

        setState(() {
          selectedMode = title;

          String welcomeText = "";

          if (!isWelcomeMessageSent) {
            if (title == "Çiftçi Modu") {
              welcomeText = "Analiz tamamlandı. Çiftçi Modu aktif. Size pratik çözümler ve tarladaki uygulamalar konusunda nasıl yardımcı olabilirim?";
            } else if (title == "Ziraat Modu") {
              welcomeText = "Analiz tamamlandı. Ziraat Modu aktif. Size etken maddeler, hastalık döngüsü ve teknik detaylar konusunda nasıl yardımcı olabilirim?";
            }

            isWelcomeMessageSent = true;
          } else {
            if (title == "Çiftçi Modu") {
              welcomeText = "Çiftçi Moduna geçiş yapıldı. Size pratik çözümler ve tarladaki uygulamalar konusunda nasıl yardımcı olabilirim?";
            } else if (title == "Ziraat Modu") {
              welcomeText = "Ziraat Moduna geçiş yapıldı. Size etken maddeler, hastalık döngüsü ve teknik detaylar konusunda nasıl yardımcı olabilirim?";
            }
          }

          messages.add({
            "role": "bot",
            "text": welcomeText,
            "time": DateTime.now(),
          });

          scrollToBottom();
        });
      },
      child: Container(
        padding: const EdgeInsets.symmetric(
          horizontal: 18,
          vertical: 10,
        ),
        decoration: BoxDecoration(
          color: active ? primaryGreen : Colors.white.withOpacity(0.15),
          borderRadius: BorderRadius.circular(30),
          border: Border.all(
            color: Colors.white24,
          ),
        ),
        child: Text(
          title,
          style: TextStyle(
            color: active ? Colors.white : Colors.white70,
            fontWeight: FontWeight.w600,
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return WillPopScope(
      onWillPop: () async {
        guvenliKaydet();
        return true;
      },
      child: Scaffold(
        extendBodyBehindAppBar: true,
        resizeToAvoidBottomInset: true,
        appBar: AppBar(
          title: const Text(
            'Analiz Sonucu',
            style: TextStyle(
              color: Colors.white,
              fontWeight: FontWeight.bold,
            ),
          ),
          backgroundColor: Colors.transparent,
          elevation: 0,
          centerTitle: true,
          leading: IconButton(
            icon: const Icon(
              Icons.arrow_back,
              color: Colors.white,
            ),
            onPressed: () {
              guvenliKaydet();
              Navigator.pop(context);
            },
          ),
          actions: [
            if (widget.yeniAnaliz)
              IconButton(
                icon: const Icon(
                  Icons.save,
                  color: Colors.white,
                ),
                tooltip: "Konuşmayı Kaydet",
                onPressed: manuelKaydet,
              ),
          ],
        ),
        body: Stack(
          children: [
            Container(
              decoration: const BoxDecoration(
                image: DecorationImage(
                  image: AssetImage('assets/images/bg6.jpeg'),
                  fit: BoxFit.cover,
                ),
              ),
            ),
            Container(
              color: darkGreen.withOpacity(0.78),
            ),
            SafeArea(
              child: Column(
                children: [
                  Expanded(
                    child: SingleChildScrollView(
                      controller: scrollController,
                      child: Column(
                        children: [
                          Padding(
                            padding: const EdgeInsets.all(16),
                            child: Column(
                              children: [
                                ClipRRect(
                                  borderRadius: BorderRadius.circular(24),
                                  child: Image.file(
                                    widget.image,
                                    height: 220,
                                    width: double.infinity,
                                    fit: BoxFit.cover,
                                  ),
                                ),
                                const SizedBox(height: 18),
                                Text(
                                  widget.disease.toUpperCase(),
                                  textAlign: TextAlign.center,
                                  style: const TextStyle(
                                    fontSize: 28,
                                    fontWeight: FontWeight.bold,
                                    color: Colors.white,
                                  ),
                                ),
                                const SizedBox(height: 8),
                                Text(
                                  "%${widget.confidence.toStringAsFixed(1)} Güven Oranı",
                                  style: const TextStyle(
                                    fontSize: 18,
                                    color: Colors.white70,
                                    fontWeight: FontWeight.w600,
                                  ),
                                ),

                                if (widget.yeniAnaliz) ...[
                                  const SizedBox(height: 18),
                                  const Text(
                                    "Cevap stili için lütfen bir mod seçiniz:",
                                    style: TextStyle(
                                      fontSize: 14,
                                      color: Colors.white70,
                                      fontWeight: FontWeight.w500,
                                    ),
                                  ),
                                  const SizedBox(height: 10),
                                  Row(
                                    mainAxisAlignment: MainAxisAlignment.center,
                                    children: [
                                      modeButton("Çiftçi Modu"),
                                      const SizedBox(width: 10),
                                      modeButton("Ziraat Modu"),
                                    ],
                                  ),
                                ],
                              ],
                            ),
                          ),

                          Padding(
                            padding: const EdgeInsets.symmetric(horizontal: 12),
                            child: ListView.builder(
                              shrinkWrap: true,
                              physics: const NeverScrollableScrollPhysics(),
                              itemCount: messages.length,
                              itemBuilder: (context, index) {
                                return buildMessage(messages[index]);
                              },
                            ),
                          ),
                          const SizedBox(height: 10),
                        ],
                      ),
                    ),
                  ),

                  if (widget.yeniAnaliz)
                    SafeArea(
                      top: false,
                      child: Container(
                        padding: const EdgeInsets.fromLTRB(12, 10, 12, 12),
                        decoration: const BoxDecoration(
                          color: Colors.white,
                          boxShadow: [
                            BoxShadow(
                              blurRadius: 8,
                              color: Colors.black12,
                            )
                          ],
                        ),
                        child: Row(
                          children: [
                            Expanded(
                              child: TextField(
                                controller: controller,
                                onSubmitted: (_) => sendMessage(),
                                decoration: InputDecoration(
                                  hintText: "Sorunuzu yazınız",
                                  filled: true,
                                  fillColor: Colors.grey[100],
                                  contentPadding: const EdgeInsets.symmetric(
                                    horizontal: 14,
                                    vertical: 12,
                                  ),
                                  border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(14),
                                    borderSide: BorderSide.none,
                                  ),
                                ),
                              ),
                            ),
                            const SizedBox(width: 10),
                            GestureDetector(
                              onTap: sendMessage,
                              child: Container(
                                padding: const EdgeInsets.all(13),
                                decoration: const BoxDecoration(
                                  color: primaryGreen,
                                  shape: BoxShape.circle,
                                ),
                                child: const Icon(
                                  Icons.send,
                                  color: Colors.white,
                                ),
                              ),
                            )
                          ],
                        ),
                      ),
                    ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}

//eski kod 12.05.2026 00.20
/*class AnalysisResultPage extends StatefulWidget {
  final File image;
  final String disease;
  final double confidence;
  final bool yeniAnaliz;
  final List<dynamic>? kayitliMesajlar;

  const AnalysisResultPage({
    super.key,
    required this.image,
    required this.disease,
    required this.confidence,
    this.yeniAnaliz = true,
    this.kayitliMesajlar,
  });

  @override
  State<AnalysisResultPage> createState() => _AnalysisResultPageState();
}

class _AnalysisResultPageState extends State<AnalysisResultPage> {
  static const Color primaryGreen = Color(0xFF388E3C);
  static const Color darkGreen = Color(0xFF1B5E20);

  final Dio dio = Dio();
  final TextEditingController controller = TextEditingController();
  final ScrollController scrollController = ScrollController();

  bool kaydedildi = false;
  String selectedMode = "";
  List<Map<String, dynamic>> messages = [];
  bool isWelcomeMessageSent = false;

  BitkiAnalizi? currentAnaliz;
  int savedMessageCount = 0;

  @override
  void initState() {
    super.initState();

    if (!widget.yeniAnaliz && widget.kayitliMesajlar != null) {
      messages = List<Map<String, dynamic>>.from(
          widget.kayitliMesajlar!.map((e) => Map<String, dynamic>.from(e))
      );
      isWelcomeMessageSent = true;
    }
  }

  void kaydetAnaliz() {
    final box = Hive.box<BitkiAnalizi>('gecmisBox');

    currentAnaliz = BitkiAnalizi()
      ..imagePath = widget.image.path
      ..hastalik = widget.disease
      ..guvenOrani = widget.confidence
      ..tarih = DateTime.now()
      ..mesajlar = List<Map<String, dynamic>>.from(messages);

    box.add(currentAnaliz!);
  }

  void guvenliKaydet() {
    if (!widget.yeniAnaliz) return;

    if (kaydedildi && currentAnaliz != null) {
      if (messages.length != savedMessageCount) {
        currentAnaliz!.mesajlar = List<Map<String, dynamic>>.from(messages);
        currentAnaliz!.save();
      }
      return;
    }

    kaydetAnaliz();
    kaydedildi = true;
    savedMessageCount = messages.length;
  }

  // YENİ EKLENEN: Ortada çıkan özel diyalog (açılır pencere) fonksiyonu
  void _showInfoDialog(String message, {bool isError = false}) {
    showDialog(
      context: context,
      barrierDismissible: false, // Kullanıcı sadece Kapat butonuna basarak çıkabilir
      builder: (BuildContext context) {
        return Dialog(
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(20),
          ),
          child: Padding(
            padding: const EdgeInsets.all(20),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                // Üstteki ikon (Uyarı veya Başarılı)
                Container(
                  padding: const EdgeInsets.all(14),
                  decoration: BoxDecoration(
                    color: isError ? Colors.orange.withOpacity(0.1) : primaryGreen.withOpacity(0.1),
                    shape: BoxShape.circle,
                  ),
                  child: Icon(
                    isError ? Icons.warning_amber_rounded : Icons.check_circle_outline,
                    color: isError ? Colors.orange : primaryGreen,
                    size: 32,
                  ),
                ),
                const SizedBox(height: 16),

                // Başlık
                Text(
                  isError ? 'Uyarı' : 'Bilgi',
                  style: const TextStyle(
                    fontSize: 18,
                    fontWeight: FontWeight.bold,
                  ),
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 8),

                // Mesaj içeriği
                Text(
                  message,
                  style: const TextStyle(
                    fontSize: 14,
                    color: Colors.black87,
                  ),
                  textAlign: TextAlign.center,
                ),
                const SizedBox(height: 24),

                // Kapat Butonu
                SizedBox(
                  width: double.infinity,
                  child: ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: isError ? Colors.orange : primaryGreen,
                      foregroundColor: Colors.white,
                      shape: RoundedRectangleBorder(
                        borderRadius: BorderRadius.circular(12),
                      ),
                      padding: const EdgeInsets.symmetric(vertical: 12),
                    ),
                    onPressed: () => Navigator.pop(context), // Diyaloğu kapatır
                    child: const Text(
                      'Kapat',
                      style: TextStyle(fontWeight: FontWeight.w600, fontSize: 16),
                    ),
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }

  void manuelKaydet() {
    if (!widget.yeniAnaliz) {
      _showInfoDialog("Bu analiz zaten geçmişte kayıtlı.", isError: true);
      return;
    }

    if (kaydedildi && currentAnaliz != null) {
      if (messages.length == savedMessageCount) {
        _showInfoDialog("Konuşmanın güncel hali zaten kayıtlı!", isError: true);
        return;
      }

      currentAnaliz!.mesajlar = List<Map<String, dynamic>>.from(messages);
      currentAnaliz!.save();
      savedMessageCount = messages.length;

      _showInfoDialog("Konuşma başarıyla güncellendi!");
      return;
    }

    kaydetAnaliz();
    kaydedildi = true;
    savedMessageCount = messages.length;

    _showInfoDialog("Konuşma başarıyla geçmişe kaydedildi!");
  }

  Future<void> sendMessage() async {
    if (selectedMode.isEmpty) {
      _showInfoDialog("Lütfen mesaj göndermeden önce Çiftçi veya Ziraat modunu seçiniz.", isError: true);
      return;
    }

    String text = controller.text.trim();

    if (text.isEmpty) return;

    setState(() {
      messages.add({
        "role": "user",
        "text": text,
        "time": DateTime.now(),
      });
    });

    controller.clear();
    scrollToBottom();

    try {
      final response = await dio.post(
        "http://10.0.2.2:5176/api/chat",
        data: {
          "question": "${widget.disease} $selectedMode $text",
        },
      );

      String answer = response.data["answer"];

      setState(() {
        messages.add({
          "role": "bot",
          "text": answer,
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    } catch (e) {
      setState(() {
        messages.add({
          "role": "bot",
          "text": "Sunucu bağlantısı kurulamadı.",
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    }
  }

  void scrollToBottom() {
    Future.delayed(const Duration(milliseconds: 100), () {
      if (scrollController.hasClients) {
        scrollController.animateTo(
          scrollController.position.maxScrollExtent,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeOut,
        );
      }
    });
  }

  String formatTime(DateTime time) {
    String h = time.hour.toString().padLeft(2, '0');
    String m = time.minute.toString().padLeft(2, '0');
    return "$h:$m";
  }

  Widget buildMessage(Map<String, dynamic> msg) {
    bool isUser = msg["role"] == "user";

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 5),
      child: Row(
        mainAxisAlignment:
        isUser ? MainAxisAlignment.end : MainAxisAlignment.start,
        crossAxisAlignment: CrossAxisAlignment.end,
        children: [
          if (!isUser)
            const CircleAvatar(
              radius: 14,
              backgroundColor: primaryGreen,
              child: Icon(
                Icons.smart_toy,
                color: Colors.white,
                size: 16,
              ),
            ),
          const SizedBox(width: 6),
          Flexible(
            child: Container(
              padding: const EdgeInsets.symmetric(
                horizontal: 14,
                vertical: 10,
              ),
              decoration: BoxDecoration(
                color: isUser ? primaryGreen : Colors.white,
                borderRadius: BorderRadius.circular(16),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    msg["text"],
                    style: TextStyle(
                      color: isUser ? Colors.white : Colors.black87,
                      fontSize: 14,
                      height: 1.4,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(
                    formatTime(msg["time"]),
                    style: TextStyle(
                      fontSize: 10,
                      color: isUser ? Colors.white70 : Colors.grey,
                    ),
                  ),
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget modeButton(String title) {
    bool active = selectedMode == title;

    return GestureDetector(
      onTap: () {
        if (selectedMode == title) return;

        setState(() {
          selectedMode = title;

          String welcomeText = "";

          if (!isWelcomeMessageSent) {
            if (title == "Çiftçi Modu") {
              welcomeText = "Analiz tamamlandı. Çiftçi Modu aktif. Size pratik çözümler ve tarladaki uygulamalar konusunda nasıl yardımcı olabilirim?";
            } else if (title == "Ziraat Modu") {
              welcomeText = "Analiz tamamlandı. Ziraat Modu aktif. Size etken maddeler, hastalık döngüsü ve teknik detaylar konusunda nasıl yardımcı olabilirim?";
            }

            isWelcomeMessageSent = true;
          } else {
            if (title == "Çiftçi Modu") {
              welcomeText = "Çiftçi Moduna geçiş yapıldı. Size pratik çözümler ve tarladaki uygulamalar konusunda nasıl yardımcı olabilirim?";
            } else if (title == "Ziraat Modu") {
              welcomeText = "Ziraat Moduna geçiş yapıldı. Size etken maddeler, hastalık döngüsü ve teknik detaylar konusunda nasıl yardımcı olabilirim?";
            }
          }

          messages.add({
            "role": "bot",
            "text": welcomeText,
            "time": DateTime.now(),
          });

          scrollToBottom();
        });
      },
      child: Container(
        padding: const EdgeInsets.symmetric(
          horizontal: 18,
          vertical: 10,
        ),
        decoration: BoxDecoration(
          color: active ? primaryGreen : Colors.white.withOpacity(0.15),
          borderRadius: BorderRadius.circular(30),
          border: Border.all(
            color: Colors.white24,
          ),
        ),
        child: Text(
          title,
          style: TextStyle(
            color: active ? Colors.white : Colors.white70,
            fontWeight: FontWeight.w600,
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return WillPopScope(
      onWillPop: () async {
        guvenliKaydet();
        return true;
      },
      child: Scaffold(
        extendBodyBehindAppBar: true,
        resizeToAvoidBottomInset: true,
        appBar: AppBar(
          title: const Text(
            'Analiz Sonucu',
            style: TextStyle(
              color: Colors.white,
              fontWeight: FontWeight.bold,
            ),
          ),
          backgroundColor: Colors.transparent,
          elevation: 0,
          centerTitle: true,
          leading: IconButton(
            icon: const Icon(
              Icons.arrow_back,
              color: Colors.white,
            ),
            onPressed: () {
              guvenliKaydet();
              Navigator.pop(context);
            },
          ),
          actions: [
            if (widget.yeniAnaliz)
              IconButton(
                icon: const Icon(
                  Icons.save,
                  color: Colors.white,
                ),
                tooltip: "Konuşmayı Kaydet",
                onPressed: manuelKaydet,
              ),
          ],
        ),
        body: Stack(
          children: [
            Container(
              decoration: const BoxDecoration(
                image: DecorationImage(
                  image: AssetImage('assets/images/bg6.jpeg'),
                  fit: BoxFit.cover,
                ),
              ),
            ),
            Container(
              color: darkGreen.withOpacity(0.78),
            ),
            SafeArea(
              child: Column(
                children: [
                  Expanded(
                    child: SingleChildScrollView(
                      controller: scrollController,
                      child: Column(
                        children: [
                          Padding(
                            padding: const EdgeInsets.all(16),
                            child: Column(
                              children: [
                                ClipRRect(
                                  borderRadius: BorderRadius.circular(24),
                                  child: Image.file(
                                    widget.image,
                                    height: 220,
                                    width: double.infinity,
                                    fit: BoxFit.cover,
                                  ),
                                ),
                                const SizedBox(height: 18),
                                Text(
                                  widget.disease.toUpperCase(),
                                  textAlign: TextAlign.center,
                                  style: const TextStyle(
                                    fontSize: 28,
                                    fontWeight: FontWeight.bold,
                                    color: Colors.white,
                                  ),
                                ),
                                const SizedBox(height: 8),
                                Text(
                                  "%${widget.confidence.toStringAsFixed(1)} Güven Oranı",
                                  style: const TextStyle(
                                    fontSize: 18,
                                    color: Colors.white70,
                                    fontWeight: FontWeight.w600,
                                  ),
                                ),

                                if (widget.yeniAnaliz) ...[
                                  const SizedBox(height: 18),
                                  const Text(
                                    "Cevap stili için lütfen bir mod seçiniz:",
                                    style: TextStyle(
                                      fontSize: 14,
                                      color: Colors.white70,
                                      fontWeight: FontWeight.w500,
                                    ),
                                  ),
                                  const SizedBox(height: 10),
                                  Row(
                                    mainAxisAlignment: MainAxisAlignment.center,
                                    children: [
                                      modeButton("Çiftçi Modu"),
                                      const SizedBox(width: 10),
                                      modeButton("Ziraat Modu"),
                                    ],
                                  ),
                                ],
                              ],
                            ),
                          ),

                          Padding(
                            padding: const EdgeInsets.symmetric(horizontal: 12),
                            child: ListView.builder(
                              shrinkWrap: true,
                              physics: const NeverScrollableScrollPhysics(),
                              itemCount: messages.length,
                              itemBuilder: (context, index) {
                                return buildMessage(messages[index]);
                              },
                            ),
                          ),
                          const SizedBox(height: 10),
                        ],
                      ),
                    ),
                  ),

                  if (widget.yeniAnaliz)
                    SafeArea(
                      top: false,
                      child: Container(
                        padding: const EdgeInsets.fromLTRB(12, 10, 12, 12),
                        decoration: const BoxDecoration(
                          color: Colors.white,
                          boxShadow: [
                            BoxShadow(
                              blurRadius: 8,
                              color: Colors.black12,
                            )
                          ],
                        ),
                        child: Row(
                          children: [
                            Expanded(
                              child: TextField(
                                controller: controller,
                                onSubmitted: (_) => sendMessage(),
                                decoration: InputDecoration(
                                  hintText: "Sorunuzu yazınız",
                                  filled: true,
                                  fillColor: Colors.grey[100],
                                  contentPadding: const EdgeInsets.symmetric(
                                    horizontal: 14,
                                    vertical: 12,
                                  ),
                                  border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(14),
                                    borderSide: BorderSide.none,
                                  ),
                                ),
                              ),
                            ),
                            const SizedBox(width: 10),
                            GestureDetector(
                              onTap: sendMessage,
                              child: Container(
                                padding: const EdgeInsets.all(13),
                                decoration: const BoxDecoration(
                                  color: primaryGreen,
                                  shape: BoxShape.circle,
                                ),
                                child: const Icon(
                                  Icons.send,
                                  color: Colors.white,
                                ),
                              ),
                            )
                          ],
                        ),
                      ),
                    ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}*/


class HistoryPage extends StatefulWidget {
  const HistoryPage({super.key});

  @override
  State<HistoryPage> createState() => _HistoryPageState();
}

class _HistoryPageState extends State<HistoryPage> {
  bool selectionMode = false;
  Set<int> selectedIndexes = {};

  @override
  Widget build(BuildContext context) {
    final box = Hive.box<BitkiAnalizi>('gecmisBox');

    return WillPopScope(
      onWillPop: () async {
        if (selectionMode) {
          setState(() {
            selectionMode = false;
            selectedIndexes.clear();
          });
          return false; // sayfadan çıkma
        }
        return true; // normal geri davranışı
      },
      child: Scaffold(
        // APPBAR kısmı
        appBar: PreferredSize(
          preferredSize: const Size.fromHeight(75),
          child: AppBar(
            elevation: 0,
            backgroundColor: Colors.transparent,
            automaticallyImplyLeading: false,
            flexibleSpace: Container(
              padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
              decoration: const BoxDecoration(
                gradient: LinearGradient(
                  colors: [
                    Color(0xFF1B5E20),
                    Color(0xFF43A047),
                  ],
                  begin: Alignment.topLeft,
                  end: Alignment.bottomRight,
                ),
                borderRadius: BorderRadius.only(
                  bottomLeft: Radius.circular(24),
                  bottomRight: Radius.circular(24),
                ),
              ),
              child: Row(
                children: [
                  Container(
                    padding: const EdgeInsets.all(10),
                    decoration: BoxDecoration(
                      color: Colors.white.withOpacity(0.2),
                      shape: BoxShape.circle,
                    ),
                    child: const Icon(Icons.history, color: Colors.white),
                  ),
                  const SizedBox(width: 12),
                  Expanded(
                    child: selectionMode
                        ? Text(
                      '${selectedIndexes.length} analiz seçildi',
                      style: const TextStyle(
                        color: Colors.white,
                        fontSize: 18,
                        fontWeight: FontWeight.bold,
                      ),
                    )
                        : const Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Text(
                          'Analiz Geçmişi',
                          style: TextStyle(
                            color: Colors.white,
                            fontSize: 18,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        SizedBox(height: 2),
                        Text(
                          'Kaydedilen bitki analizleri',
                          style: TextStyle(
                            color: Colors.white70,
                            fontSize: 12,
                          ),
                        ),
                      ],
                    ),
                  ),

                  if (selectionMode)
                    IconButton(
                      icon: const Icon(Icons.delete_forever, color: Colors.white),
                      onPressed: () async {
                        final result = await showDialog<bool>(
                          context: context,
                          barrierDismissible: true,
                          builder: (dialogContext) {
                            return Dialog(
                              shape: RoundedRectangleBorder(
                                borderRadius: BorderRadius.circular(20),
                              ),
                              child: Padding(
                                padding: const EdgeInsets.all(20),
                                child: Column(
                                  mainAxisSize: MainAxisSize.min,
                                  children: [
                                    Container(
                                      padding: const EdgeInsets.all(14),
                                      decoration: BoxDecoration(
                                        color: Colors.red.withOpacity(0.1),
                                        shape: BoxShape.circle,
                                      ),
                                      child: const Icon(
                                        Icons.delete_forever,
                                        color: Colors.red,
                                        size: 32,
                                      ),
                                    ),
                                    const SizedBox(height: 16),
                                    const Text(
                                      'Seçilen Analizleri Sil',
                                      style: TextStyle(
                                        fontSize: 18,
                                        fontWeight: FontWeight.bold,
                                      ),
                                      textAlign: TextAlign.center,
                                    ),
                                    const SizedBox(height: 8),
                                    Text(
                                      '${selectedIndexes.length} adet analiz silinecektir.\nBu işlem geri alınamaz.',
                                      style: const TextStyle(
                                        fontSize: 14,
                                        color: Colors.grey,
                                      ),
                                      textAlign: TextAlign.center,
                                    ),
                                    const SizedBox(height: 24),
                                    Row(
                                      children: [
                                        Expanded(
                                          child: OutlinedButton(
                                            onPressed: () {
                                              Navigator.pop(dialogContext, false);
                                            },
                                            style: OutlinedButton.styleFrom(
                                              foregroundColor: const Color(0xFF1B5E20),
                                              side: const BorderSide(
                                                color: Color(0xFF1B5E20),
                                              ),
                                              shape: RoundedRectangleBorder(
                                                borderRadius: BorderRadius.circular(12),
                                              ),
                                            ),
                                            child: const Text(
                                              'Vazgeç',
                                              style: TextStyle(fontWeight: FontWeight.w600),
                                            ),
                                          ),
                                        ),
                                        const SizedBox(width: 12),
                                        Expanded(
                                          child: ElevatedButton(
                                            style: ElevatedButton.styleFrom(
                                              backgroundColor: Colors.red,
                                              foregroundColor: Colors.white,
                                              shape: RoundedRectangleBorder(
                                                borderRadius: BorderRadius.circular(12),
                                              ),
                                            ),
                                            onPressed: () {
                                              final analizler = box.values.toList();
                                              final sortedSelected = selectedIndexes.toList()
                                                ..sort((a, b) => b.compareTo(a));

                                              for (final i in sortedSelected) {
                                                analizler[analizler.length - 1 - i].delete();
                                              }

                                              Navigator.pop(dialogContext, true);
                                            },
                                            child: const Text(
                                              'Sil',
                                              style: TextStyle(fontWeight: FontWeight.w600),
                                            ),
                                          ),
                                        ),
                                      ],
                                    ),
                                  ],
                                ),
                              ),
                            );
                          },
                        );

                        if (result == false) {
                          setState(() {
                            selectionMode = false;
                            selectedIndexes.clear();
                          });
                        }

                        if (result == true) {
                          setState(() {
                            selectionMode = false;
                            selectedIndexes.clear();
                          });

                          ScaffoldMessenger.of(context).showSnackBar(
                            const SnackBar(
                              content: Text('Seçilen analizler silindi'),
                              behavior: SnackBarBehavior.floating,
                            ),
                          );
                        }
                      },
                    )
                  else
                    ValueListenableBuilder(
                      valueListenable: Hive.box<BitkiAnalizi>('gecmisBox').listenable(),
                      builder: (context, Box<BitkiAnalizi> box, _) {
                        final isEmpty = box.isEmpty;

                        return IconButton(
                          icon: Icon(
                            Icons.delete_outline,
                            color: isEmpty
                                ? Colors.white.withOpacity(0.4)
                                : Colors.white,
                          ),
                          onPressed: isEmpty
                              ? null
                              : () {
                            showDialog(
                              context: context,
                              barrierDismissible: true,
                              builder: (context) {
                                return Dialog(
                                  shape: RoundedRectangleBorder(
                                    borderRadius: BorderRadius.circular(20),
                                  ),
                                  child: Padding(
                                    padding: const EdgeInsets.all(20),
                                    child: Column(
                                      mainAxisSize: MainAxisSize.min,
                                      children: [
                                        Container(
                                          padding: const EdgeInsets.all(14),
                                          decoration: BoxDecoration(
                                            color: Colors.red.withOpacity(0.1),
                                            shape: BoxShape.circle,
                                          ),
                                          child: const Icon(
                                            Icons.delete_forever,
                                            color: Colors.red,
                                            size: 32,
                                          ),
                                        ),
                                        const SizedBox(height: 16),
                                        const Text(
                                          'Analiz Geçmişini Temizle',
                                          style: TextStyle(
                                            fontSize: 18,
                                            fontWeight: FontWeight.bold,
                                          ),
                                          textAlign: TextAlign.center,
                                        ),
                                        const SizedBox(height: 8),
                                        const Text(
                                          'Tüm kayıtlı analizler silinecektir.\nBu işlem geri alınamaz.',
                                          style: TextStyle(
                                            fontSize: 14,
                                            color: Colors.grey,
                                          ),
                                          textAlign: TextAlign.center,
                                        ),
                                        const SizedBox(height: 24),
                                        Row(
                                          children: [
                                            if (selectionMode)
                                              IconButton(
                                                icon: const Icon(Icons.close, color: Colors.white),
                                                onPressed: () {
                                                  setState(() {
                                                    selectionMode = false;
                                                    selectedIndexes.clear();
                                                  });
                                                },
                                              ),
                                            Expanded(
                                              child: OutlinedButton(
                                                onPressed: () => Navigator.pop(context),
                                                style: OutlinedButton.styleFrom(
                                                  foregroundColor: const Color(0xFF1B5E20),
                                                  side: const BorderSide(
                                                    color: Color(0xFF1B5E20),
                                                  ),
                                                  shape: RoundedRectangleBorder(
                                                    borderRadius: BorderRadius.circular(12),
                                                  ),
                                                ),
                                                child: const Text(
                                                  'Vazgeç',
                                                  style: TextStyle(fontWeight: FontWeight.w600),
                                                ),
                                              ),
                                            ),
                                            const SizedBox(width: 12),
                                            Expanded(
                                              child: ElevatedButton(
                                                style: ElevatedButton.styleFrom(
                                                  backgroundColor: Colors.red,
                                                  foregroundColor: Colors.white,
                                                  shape: RoundedRectangleBorder(
                                                    borderRadius: BorderRadius.circular(12),
                                                  ),
                                                ),
                                                onPressed: () async {
                                                  await box.clear();
                                                  Navigator.pop(context);

                                                  ScaffoldMessenger.of(context).showSnackBar(
                                                    const SnackBar(
                                                      content: Text('Geçmiş temizlendi'),
                                                      behavior: SnackBarBehavior.floating,
                                                    ),
                                                  );
                                                },
                                                child: const Text(
                                                  'Sil',
                                                  style: TextStyle(fontWeight: FontWeight.w600),
                                                ),
                                              ),
                                            ),
                                          ],
                                        ),
                                      ],
                                    ),
                                  ),
                                );
                              },
                            );
                          },
                        );
                      },
                    ),
                ],
              ),
            ),
          ),
        ),

        // BODY
        body: ValueListenableBuilder(
          valueListenable: box.listenable(),
          builder: (context, Box<BitkiAnalizi> box, _) {
            if (box.isEmpty) {
              return const Center(
                child: Text(
                  'Henüz analiz yok.',
                  style: TextStyle(fontSize: 16, color: Colors.grey),
                ),
              );
            }

            final analizler = box.values.toList().cast<BitkiAnalizi>();

            return ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: analizler.length,
              itemBuilder: (context, index) {
                final analiz = analizler[analizler.length - 1 - index];
                final isSelected = selectedIndexes.contains(index);

                return Card(
                  elevation: isSelected ? 8 : 4,
                  color: isSelected ? Colors.green.withOpacity(0.15) : null,
                  margin: const EdgeInsets.only(bottom: 16),
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(16),
                  ),
                  child: InkWell(
                    borderRadius: BorderRadius.circular(16),
                    onLongPress: () {
                      setState(() {
                        selectionMode = true;
                        selectedIndexes.add(index);
                      });
                    },
                    onTap: () {
                      if (selectionMode) {
                        setState(() {
                          if (selectedIndexes.contains(index)) {
                            selectedIndexes.remove(index);
                            if (selectedIndexes.isEmpty) {
                              selectionMode = false;
                            }
                          } else {
                            selectedIndexes.add(index);
                          }
                        });
                      } else {
                        // SADECE FOTO, HASTALIK, GÜVEN ORANI VE MESAJLAR GÖNDERİLİYOR
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (_) => AnalysisResultPage(
                              image: File(analiz.imagePath),
                              disease: analiz.hastalik,
                              confidence: analiz.guvenOrani,
                              yeniAnaliz: false,
                              kayitliMesajlar: analiz.mesajlar,
                            ),
                          ),
                        );
                      }
                    },
                    child: Padding(
                      padding: const EdgeInsets.all(12),
                      child: Row(
                        children: [
                          if (selectionMode)
                            Padding(
                              padding: const EdgeInsets.only(right: 8),
                              child: Icon(
                                isSelected
                                    ? Icons.check_circle
                                    : Icons.radio_button_unchecked,
                                color: const Color(0xFF1B5E20),
                              ),
                            ),
                          ClipRRect(
                            borderRadius: BorderRadius.circular(12),
                            child: Image.file(
                              File(analiz.imagePath),
                              width: 72,
                              height: 72,
                              fit: BoxFit.cover,
                            ),
                          ),
                          const SizedBox(width: 14),
                          Expanded(
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                Text(
                                  analiz.hastalik,
                                  style: const TextStyle(
                                    fontSize: 17,
                                    fontWeight: FontWeight.bold,
                                    color: Color(0xFF1B5E20),
                                  ),
                                ),
                                const SizedBox(height: 4),
                                Text(
                                  "%${analiz.guvenOrani.toStringAsFixed(1)} güven oranı",
                                  style: const TextStyle(fontSize: 14),
                                ),
                                const SizedBox(height: 2),
                                Text(
                                  DateFormat('dd/MM/yyyy').format(analiz.tarih.toLocal()),
                                  style: const TextStyle(
                                    fontSize: 13,
                                    color: Colors.grey,
                                  ),
                                ),
                              ],
                            ),
                          ),
                          IconButton(
                            icon: const Icon(Icons.delete, color: Colors.red),
                            onPressed: () {
                              showDialog(
                                context: context,
                                barrierDismissible: true,
                                builder: (context) {
                                  return Dialog(
                                    shape: RoundedRectangleBorder(
                                      borderRadius: BorderRadius.circular(20),
                                    ),
                                    child: Padding(
                                      padding: const EdgeInsets.all(20),
                                      child: Column(
                                        mainAxisSize: MainAxisSize.min,
                                        children: [
                                          Container(
                                            padding: const EdgeInsets.all(14),
                                            decoration: BoxDecoration(
                                              color: Colors.red.withOpacity(0.1),
                                              shape: BoxShape.circle,
                                            ),
                                            child: const Icon(
                                              Icons.delete_outline,
                                              color: Colors.red,
                                              size: 32,
                                            ),
                                          ),
                                          const SizedBox(height: 16),
                                          const Text(
                                            'Analizi Sil',
                                            style: TextStyle(
                                              fontSize: 18,
                                              fontWeight: FontWeight.bold,
                                            ),
                                            textAlign: TextAlign.center,
                                          ),
                                          const SizedBox(height: 8),
                                          const Text(
                                            'Bu analiz geçmişten silinecektir.\nBu işlem geri alınamaz.',
                                            style: TextStyle(
                                              fontSize: 14,
                                              color: Colors.grey,
                                            ),
                                            textAlign: TextAlign.center,
                                          ),
                                          const SizedBox(height: 24),
                                          Row(
                                            children: [
                                              Expanded(
                                                child: OutlinedButton(
                                                  onPressed: () => Navigator.pop(context),
                                                  style: OutlinedButton.styleFrom(
                                                    foregroundColor: const Color(0xFF1B5E20),
                                                    side: const BorderSide(
                                                      color: Color(0xFF1B5E20),
                                                    ),
                                                    shape: RoundedRectangleBorder(
                                                      borderRadius: BorderRadius.circular(12),
                                                    ),
                                                  ),
                                                  child: const Text(
                                                    'Vazgeç',
                                                    style: TextStyle(fontWeight: FontWeight.w600),
                                                  ),
                                                ),
                                              ),
                                              const SizedBox(width: 12),
                                              Expanded(
                                                child: ElevatedButton(
                                                  style: ElevatedButton.styleFrom(
                                                    backgroundColor: Colors.red,
                                                    foregroundColor: Colors.white,
                                                    shape: RoundedRectangleBorder(
                                                      borderRadius: BorderRadius.circular(12),
                                                    ),
                                                  ),
                                                  onPressed: () {
                                                    analiz.delete();
                                                    Navigator.pop(context);

                                                    ScaffoldMessenger.of(context).showSnackBar(
                                                      const SnackBar(
                                                        content: Text('Analiz silindi'),
                                                        behavior: SnackBarBehavior.floating,
                                                      ),
                                                    );
                                                  },
                                                  child: const Text(
                                                    'Sil',
                                                    style: TextStyle(fontWeight: FontWeight.w600),
                                                  ),
                                                ),
                                              ),
                                            ],
                                          ),
                                        ],
                                      ),
                                    ),
                                  );
                                },
                              );
                            },
                          ),
                        ],
                      ),
                    ),
                  ),
                );
              },
            );
          },
        ),
      ),
    );
  }
}

/*
//geçmiş ekranı
class HistoryPage extends StatefulWidget {
  const HistoryPage({super.key});

  @override
  State<HistoryPage> createState() => _HistoryPageState();
}

class _HistoryPageState extends State<HistoryPage> {

  bool selectionMode = false;
  Set<int> selectedIndexes = {};

  @override
  Widget build(BuildContext context) {
    final box = Hive.box<BitkiAnalizi>('gecmisBox');

    return WillPopScope(
        onWillPop: () async {
      if (selectionMode) {
        setState(() {
          selectionMode = false;
          selectedIndexes.clear();
        });
        return false; // sayfadan çıkma
      }
      return true; // normal geri davranışı
    },
    child: Scaffold(


    // APPBAR kısmı
      appBar: PreferredSize(
        preferredSize: const Size.fromHeight(75),
        child: AppBar(
          elevation: 0,
          backgroundColor: Colors.transparent,
          automaticallyImplyLeading: false,
          flexibleSpace: Container(
            padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
            decoration: const BoxDecoration(
              gradient: LinearGradient(
                colors: [
                  Color(0xFF1B5E20),
                  Color(0xFF43A047),
                ],
                begin: Alignment.topLeft,
                end: Alignment.bottomRight,
              ),
              borderRadius: BorderRadius.only(
                bottomLeft: Radius.circular(24),
                bottomRight: Radius.circular(24),
              ),
            ),
            child: Row(
              children: [
                Container(
                  padding: const EdgeInsets.all(10),
                  decoration: BoxDecoration(
                    color: Colors.white.withOpacity(0.2),
                    shape: BoxShape.circle,
                  ),
                  child: const Icon(Icons.history, color: Colors.white),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: selectionMode
                      ? Text(
                    '${selectedIndexes.length} analiz seçildi',
                    style: const TextStyle(
                      color: Colors.white,
                      fontSize: 18,
                      fontWeight: FontWeight.bold,
                    ),
                  )
                      : const Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      Text(
                        'Analiz Geçmişi',
                        style: TextStyle(
                          color: Colors.white,
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      SizedBox(height: 2),
                      Text(
                        'Kaydedilen bitki analizleri',
                        style: TextStyle(
                          color: Colors.white70,
                          fontSize: 12,
                        ),
                      ),
                    ],
                  ),
                ),

                if (selectionMode)
                  IconButton(
                    icon: const Icon(Icons.delete_forever, color: Colors.white),
                    onPressed: () async {
                      final result = await showDialog<bool>(
                        context: context,
                        barrierDismissible: true,
                        builder: (dialogContext) {
                          return Dialog(
                            shape: RoundedRectangleBorder(
                              borderRadius: BorderRadius.circular(20),
                            ),
                            child: Padding(
                              padding: const EdgeInsets.all(20),
                              child: Column(
                                mainAxisSize: MainAxisSize.min,
                                children: [
                                  //  ÜST İKON
                                  Container(
                                    padding: const EdgeInsets.all(14),
                                    decoration: BoxDecoration(
                                      color: Colors.red.withOpacity(0.1),
                                      shape: BoxShape.circle,
                                    ),
                                    child: const Icon(
                                      Icons.delete_forever,
                                      color: Colors.red,
                                      size: 32,
                                    ),
                                  ),

                                  const SizedBox(height: 16),

                                  //  BAŞLIK
                                  const Text(
                                    'Seçilen Analizleri Sil',
                                    style: TextStyle(
                                      fontSize: 18,
                                      fontWeight: FontWeight.bold,
                                    ),
                                    textAlign: TextAlign.center,
                                  ),

                                  const SizedBox(height: 8),

                                  //  AÇIKLAMA
                                  Text(
                                    '${selectedIndexes.length} adet analiz silinecektir.\nBu işlem geri alınamaz.',
                                    style: const TextStyle(
                                      fontSize: 14,
                                      color: Colors.grey,
                                    ),
                                    textAlign: TextAlign.center,
                                  ),

                                  const SizedBox(height: 24),

                                  //  BUTONLAR
                                  Row(
                                    children: [
                                      //  VAZGEÇ
                                      Expanded(
                                        child: OutlinedButton(
                                          onPressed: () {
                                            Navigator.pop(dialogContext, false);
                                          },
                                          style: OutlinedButton.styleFrom(
                                            foregroundColor: const Color(0xFF1B5E20),
                                            side: const BorderSide(
                                              color: Color(0xFF1B5E20),
                                            ),
                                            shape: RoundedRectangleBorder(
                                              borderRadius: BorderRadius.circular(12),
                                            ),
                                          ),
                                          child: const Text(
                                            'Vazgeç',
                                            style: TextStyle(fontWeight: FontWeight.w600),
                                          ),
                                        ),
                                      ),

                                      const SizedBox(width: 12),

                                      //  SİL
                                      Expanded(
                                        child: ElevatedButton(
                                          style: ElevatedButton.styleFrom(
                                            backgroundColor: Colors.red,
                                            foregroundColor: Colors.white,
                                            shape: RoundedRectangleBorder(
                                              borderRadius: BorderRadius.circular(12),
                                            ),
                                          ),
                                          onPressed: () {
                                            final analizler = box.values.toList();
                                            final sortedSelected = selectedIndexes.toList()
                                              ..sort((a, b) => b.compareTo(a));

                                            for (final i in sortedSelected) {
                                              analizler[analizler.length - 1 - i].delete();
                                            }

                                            Navigator.pop(dialogContext, true);
                                          },
                                          child: const Text(
                                            'Sil',
                                            style: TextStyle(fontWeight: FontWeight.w600),
                                          ),
                                        ),
                                      ),
                                    ],
                                  ),
                                ],
                              ),
                            ),
                          );

                        },
                      );

                      //  DIALOG KAPANDIKTAN SONRA
                      if (result == false) {
                        setState(() {
                          selectionMode = false;
                          selectedIndexes.clear();
                        });
                      }

                      if (result == true) {
                        setState(() {
                          selectionMode = false;
                          selectedIndexes.clear();
                        });

                        ScaffoldMessenger.of(context).showSnackBar(
                          const SnackBar(
                            content: Text('Seçilen analizler silindi'),
                            behavior: SnackBarBehavior.floating,
                          ),
                        );
                      }
                    },

                  )
                else
                // 🗑 TEMİZLE
                // 🗑 GEÇMİŞİ TEMİZLE — PREMIUM UI
                  ValueListenableBuilder(
                    valueListenable: Hive.box<BitkiAnalizi>('gecmisBox').listenable(),
                    builder: (context, Box<BitkiAnalizi> box, _) {
                      final isEmpty = box.isEmpty;

                      return IconButton(
                        icon: Icon(
                          Icons.delete_outline,
                          color: isEmpty
                              ? Colors.white.withOpacity(0.4)
                              : Colors.white,
                        ),
                        onPressed: isEmpty
                            ? null
                            : () {
                    showDialog(
                      context: context,
                      barrierDismissible: true,
                      builder: (context) {
                        return Dialog(
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(20),
                          ),
                          child: Padding(
                            padding: const EdgeInsets.all(20),
                            child: Column(
                              mainAxisSize: MainAxisSize.min,
                              children: [
                                //  ÜST İKON
                                Container(
                                  padding: const EdgeInsets.all(14),
                                  decoration: BoxDecoration(
                                    color: Colors.red.withOpacity(0.1),
                                    shape: BoxShape.circle,
                                  ),
                                  child: const Icon(
                                    Icons.delete_forever,
                                    color: Colors.red,
                                    size: 32,
                                  ),
                                ),

                                const SizedBox(height: 16),

                                //  BAŞLIK
                                const Text(
                                  'Analiz Geçmişini Temizle',
                                  style: TextStyle(
                                    fontSize: 18,
                                    fontWeight: FontWeight.bold,
                                  ),
                                  textAlign: TextAlign.center,
                                ),

                                const SizedBox(height: 8),

                                //  AÇIKLAMA
                                const Text(
                                  'Tüm kayıtlı analizler silinecektir.\nBu işlem geri alınamaz.',
                                  style: TextStyle(
                                    fontSize: 14,
                                    color: Colors.grey,
                                  ),
                                  textAlign: TextAlign.center,
                                ),

                                const SizedBox(height: 24),

                                //  BUTONLAR
                                Row(
                                  children: [
                                    if (selectionMode)
                                      IconButton(
                                        icon: const Icon(Icons.close, color: Colors.white),
                                        onPressed: () {
                                          setState(() {
                                            selectionMode = false;
                                            selectedIndexes.clear();
                                          });
                                        },
                                      ),
                                    //  VAZGEÇ
                                    Expanded(
                                      child: OutlinedButton(
                                        onPressed: () => Navigator.pop(context),
                                        style: OutlinedButton.styleFrom(
                                          foregroundColor: const Color(0xFF1B5E20), // 🟢 YAZI
                                          side: const BorderSide(
                                            color: Color(0xFF1B5E20), // 🟢 ÇERÇEVE
                                          ),
                                          shape: RoundedRectangleBorder(
                                            borderRadius: BorderRadius.circular(12),
                                          ),
                                        ),
                                        child: const Text(
                                          'Vazgeç',
                                          style: TextStyle(fontWeight: FontWeight.w600),
                                        ),
                                      ),
                                    ),

                                    const SizedBox(width: 12),

                                    // 🗑 SİL
                                    Expanded(
                                      child: ElevatedButton(
                                        style: ElevatedButton.styleFrom(
                                          backgroundColor: Colors.red,
                                          foregroundColor: Colors.white, // YAZI
                                          shape: RoundedRectangleBorder(
                                            borderRadius: BorderRadius.circular(12),
                                          ),
                                        ),
                                        onPressed: () async {
                                          await box.clear();
                                          Navigator.pop(context);

                                          ScaffoldMessenger.of(context).showSnackBar(
                                            const SnackBar(
                                              content: Text('Geçmiş temizlendi'),
                                              behavior: SnackBarBehavior.floating,
                                            ),
                                          );
                                        },
                                        child: const Text(
                                          'Sil',
                                          style: TextStyle(fontWeight: FontWeight.w600),
                                        ),
                                      ),
                                    ),
                                  ],
                                ),
                              ],
                            ),
                          ),
                        );
                      },
                    );
                  },
    );
  },
  ),
              ],
            ),
          ),
        ),
      ),

      //  BODY
      body: ValueListenableBuilder(
        valueListenable: box.listenable(),
        builder: (context, Box<BitkiAnalizi> box, _) {
          if (box.isEmpty) {
            return const Center(
              child: Text(
                'Henüz analiz yok.',
                style: TextStyle(fontSize: 16, color: Colors.grey),
              ),
            );
          }

          final analizler = box.values.toList().cast<BitkiAnalizi>();

          return ListView.builder(
            padding: const EdgeInsets.all(16),
            itemCount: analizler.length,
            itemBuilder: (context, index) {
              final analiz = analizler[analizler.length - 1 - index];

              final isSelected = selectedIndexes.contains(index);

              return Card(
                elevation: isSelected ? 8 : 4,
                color: isSelected ? Colors.green.withOpacity(0.15) : null,

                margin: const EdgeInsets.only(bottom: 16),
                shape: RoundedRectangleBorder(
                  borderRadius: BorderRadius.circular(16),
                ),
                child: InkWell(
                  borderRadius: BorderRadius.circular(16),

                  //  UZUN BAS → SEÇİM MODU
                  onLongPress: () {
                    setState(() {
                      selectionMode = true;
                      selectedIndexes.add(index);
                    });
                  },

                  //  NORMAL DOKUNMA
                  onTap: () {
                    if (selectionMode) {
                      setState(() {
                        if (selectedIndexes.contains(index)) {
                          selectedIndexes.remove(index);
                          if (selectedIndexes.isEmpty) {
                            selectionMode = false;
                          }
                        } else {
                          selectedIndexes.add(index);
                        }
                      });
                    } else {
                      Navigator.push(
                        context,
                        MaterialPageRoute(
                          builder: (_) => AnalysisResultPage(
                            image: File(analiz.imagePath),
                            disease: analiz.hastalik,
                            confidence: analiz.guvenOrani,
                            description: analiz.semptomlar,
                            advice: analiz.tedaviOnerisi,
                            reason: analiz.sebep,
                            donts: analiz.onlem,
                            yeniAnaliz: false,
                          ),
                        ),
                      );
                    }
                  },

                  child: Padding(
                    padding: const EdgeInsets.all(12),
                    child: Row(
                      children: [

                        //  ÇOKLU SEÇİM İKONU (BURASI)
                        if (selectionMode)
                          Padding(
                            padding: const EdgeInsets.only(right: 8),
                            child: Icon(
                              isSelected
                                  ? Icons.check_circle
                                  : Icons.radio_button_unchecked,
                              color: const Color(0xFF1B5E20),
                            ),
                          ),

                        //  FOTO
                        ClipRRect(
                          borderRadius: BorderRadius.circular(12),
                          child: Image.file(
                            File(analiz.imagePath),
                            width: 72,
                            height: 72,
                            fit: BoxFit.cover,
                          ),
                        ),
                        const SizedBox(width: 14),

                        //  BİLGİLER
                        Expanded(
                          child: Column(

                          crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                analiz.hastalik,
                                style: const TextStyle(
                                  fontSize: 17,
                                  fontWeight: FontWeight.bold,
                                  color: Color(0xFF1B5E20),
                                ),
                              ),
                              const SizedBox(height: 4),
                              Text(
                                "%${analiz.guvenOrani.toStringAsFixed(1)} güven oranı",
                                style: const TextStyle(fontSize: 14),
                              ),
                              const SizedBox(height: 2),
                              Text(
                                DateFormat('dd/MM/yyyy').format(analiz.tarih.toLocal()),
                                style: const TextStyle(
                                  fontSize: 13,
                                  color: Colors.grey,
                                ),
                              ),
                            ],
                          ),
                        ),

                        //  TEKİL SİL
                        //  TEKİL ANALİZ SİL — ONAYLI
                        IconButton(
                          icon: const Icon(Icons.delete, color: Colors.red),
                          onPressed: () {
                            showDialog(
                              context: context,
                              barrierDismissible: true,
                              builder: (context) {
                                return Dialog(
                                  shape: RoundedRectangleBorder(
                                    borderRadius: BorderRadius.circular(20),
                                  ),
                                  child: Padding(
                                    padding: const EdgeInsets.all(20),
                                    child: Column(
                                      mainAxisSize: MainAxisSize.min,
                                      children: [
                                        //  İKON
                                        Container(
                                          padding: const EdgeInsets.all(14),
                                          decoration: BoxDecoration(
                                            color: Colors.red.withOpacity(0.1),
                                            shape: BoxShape.circle,
                                          ),
                                          child: const Icon(
                                            Icons.delete_outline,
                                            color: Colors.red,
                                            size: 32,
                                          ),
                                        ),

                                        const SizedBox(height: 16),

                                        //  BAŞLIK
                                        const Text(
                                          'Analizi Sil',
                                          style: TextStyle(
                                            fontSize: 18,
                                            fontWeight: FontWeight.bold,
                                          ),
                                          textAlign: TextAlign.center,
                                        ),

                                        const SizedBox(height: 8),

                                        //  AÇIKLAMA
                                        const Text(
                                          'Bu analiz geçmişten silinecektir.\nBu işlem geri alınamaz.',
                                          style: TextStyle(
                                            fontSize: 14,
                                            color: Colors.grey,
                                          ),
                                          textAlign: TextAlign.center,
                                        ),

                                        const SizedBox(height: 24),

                                        //  BUTONLAR
                                        Row(
                                          children: [
                                            //  VAZGEÇ
                                            Expanded(
                                              child: OutlinedButton(
                                                onPressed: () => Navigator.pop(context),
                                                style: OutlinedButton.styleFrom(
                                                  foregroundColor: const Color(0xFF1B5E20),
                                                  side: const BorderSide(
                                                    color: Color(0xFF1B5E20),
                                                  ),
                                                  shape: RoundedRectangleBorder(
                                                    borderRadius: BorderRadius.circular(12),
                                                  ),
                                                ),
                                                child: const Text(
                                                  'Vazgeç',
                                                  style: TextStyle(fontWeight: FontWeight.w600),
                                                ),
                                              ),
                                            ),

                                            const SizedBox(width: 12),

                                            // 🗑 SİL
                                            Expanded(
                                              child: ElevatedButton(
                                                style: ElevatedButton.styleFrom(
                                                  backgroundColor: Colors.red,
                                                  foregroundColor: Colors.white,
                                                  shape: RoundedRectangleBorder(
                                                    borderRadius: BorderRadius.circular(12),
                                                  ),
                                                ),
                                                onPressed: () {
                                                  analiz.delete(); //  GERÇEK SİLME
                                                  Navigator.pop(context);

                                                  ScaffoldMessenger.of(context).showSnackBar(
                                                    const SnackBar(
                                                      content: Text('Analiz silindi'),
                                                      behavior: SnackBarBehavior.floating,
                                                    ),
                                                  );
                                                },
                                                child: const Text(
                                                  'Sil',
                                                  style: TextStyle(fontWeight: FontWeight.w600),
                                                ),
                                              ),
                                            ),
                                          ],
                                        ),
                                      ],
                                    ),
                                  ),
                                );
                              },
                            );
                          },
                        ),

                      ],
                    ),
                  ),
                ),
              );
            },
          );
        },
      ),
    )
    );
  }
}*/


// --- BURAYA KADAR KOPYALA ---

class InfoPage extends StatefulWidget {
  const InfoPage({super.key});

  @override
  State<InfoPage> createState() => _InfoPageState();
}

class _InfoPageState extends State<InfoPage> {
  final Dio dio = Dio();
  final TextEditingController controller = TextEditingController();
  final ScrollController scrollController = ScrollController();

  List<Map<String, dynamic>> messages = [];

  Future<void> sendMessage() async {
    String text = controller.text.trim();
    if (text.isEmpty) return;

    setState(() {
      messages.add({
        "role": "user",
        "text": text,
        "time": DateTime.now(),
      });
    });

    controller.clear();
    scrollToBottom();

    try {
      final response = await dio.post(
        "http://10.0.2.2:5176/api/chat",
        data: {
          "question": text,
        },
      );

      String answer = response.data["answer"];

      setState(() {
        messages.add({
          "role": "bot",
          "text": answer,
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    } catch (e) {
      setState(() {
        messages.add({
          "role": "bot",
          "text": "Sunucuya bağlanılamadı. Lütfen tekrar deneyiniz.",
          "time": DateTime.now(),
        });
      });

      scrollToBottom();
    }
  }

  void scrollToBottom() {
    Future.delayed(const Duration(milliseconds: 100), () {
      if (scrollController.hasClients) {
        scrollController.animateTo(
          scrollController.position.maxScrollExtent,
          duration: const Duration(milliseconds: 300),
          curve: Curves.easeOut,
        );
      }
    });
  }

  String formatTime(DateTime time) {
    String h = time.hour.toString().padLeft(2, '0');
    String m = time.minute.toString().padLeft(2, '0');
    return "$h:$m";
  }

  Widget buildMessage(Map<String, dynamic> msg) {
    bool isUser = msg["role"] == "user";

    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4, horizontal: 8),
      child: Row(
        mainAxisAlignment:
        isUser ? MainAxisAlignment.end : MainAxisAlignment.start,
        crossAxisAlignment: CrossAxisAlignment.end,
        children: [
          if (!isUser)
            const CircleAvatar(
              radius: 14,
              backgroundColor: Color(0xFF1B5E20),
              child: Icon(Icons.smart_toy, size: 16, color: Colors.white),
            ),

          const SizedBox(width: 6),

          Flexible(
            child: Container(
              padding: const EdgeInsets.symmetric(
                  horizontal: 12, vertical: 10),
              decoration: BoxDecoration(
                color: isUser
                    ? const Color(0xFF1B5E20)
                    : Colors.grey.shade200,
                borderRadius: BorderRadius.only(
                  topLeft: const Radius.circular(14),
                  topRight: const Radius.circular(14),
                  bottomLeft: Radius.circular(isUser ? 14 : 4),
                  bottomRight: Radius.circular(isUser ? 4 : 14),
                ),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    msg["text"],
                    style: TextStyle(
                      color: isUser ? Colors.white : Colors.black87,
                      fontSize: 14,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(
                    formatTime(msg["time"]),
                    style: TextStyle(
                      fontSize: 10,
                      color: isUser ? Colors.white70 : Colors.grey,
                    ),
                  ),
                ],
              ),
            ),
          ),

          const SizedBox(width: 6),

          if (isUser)
            const CircleAvatar(
              radius: 14,
              backgroundColor: Colors.grey,
              child: Icon(Icons.person, size: 16, color: Colors.white),
            ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      resizeToAvoidBottomInset: true,

      appBar: PreferredSize(
        preferredSize: const Size.fromHeight(75),
        child: AppBar(
          elevation: 0,
          backgroundColor: Colors.transparent,
          automaticallyImplyLeading: false,
          flexibleSpace: Container(
            padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
            decoration: const BoxDecoration(
              gradient: LinearGradient(
                colors: [Color(0xFF1B5E20), Color(0xFF43A047)],
                begin: Alignment.topLeft,
                end: Alignment.bottomRight,
              ),
              borderRadius: BorderRadius.only(
                bottomLeft: Radius.circular(24),
                bottomRight: Radius.circular(24),
              ),
            ),
            child: const Row(
              children: [
                Icon(Icons.smart_toy, color: Colors.white),
                SizedBox(width: 12),
                Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    Text(
                      'Bitki Asistanı',
                      style: TextStyle(
                        color: Colors.white,
                        fontSize: 18,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                    SizedBox(height: 2),
                    Text(
                      'Sorularınızı yazarak bilgi alabilirsiniz',
                      style: TextStyle(
                        color: Colors.white70,
                        fontSize: 12,
                      ),
                    ),
                  ],
                ),
              ],
            ),
          ),
        ),
      ),

      body: Column(
        children: [
          Expanded(
            child: ListView.builder(
              controller: scrollController,
              padding: const EdgeInsets.only(top: 10, left: 8, right: 8),
              itemCount: messages.length,
              itemBuilder: (context, index) {
                return buildMessage(messages[index]);
              },
            ),
          ),

          SafeArea(
            top: false,
            child: Container(
              padding:
              const EdgeInsets.symmetric(horizontal: 10, vertical: 8),
              decoration: const BoxDecoration(
                color: Colors.white,
                boxShadow: [
                  BoxShadow(blurRadius: 6, color: Colors.black12)
                ],
              ),
              child: Row(
                children: [
                  Expanded(
                    child: TextField(
                      controller: controller,
                      onSubmitted: (_) => sendMessage(),
                      decoration: InputDecoration(
                        hintText: "Sorunuzu yazınız...",
                        filled: true,
                        fillColor: Colors.grey[100],
                        contentPadding:
                        const EdgeInsets.symmetric(horizontal: 12),
                        border: OutlineInputBorder(
                          borderRadius: BorderRadius.circular(12),
                          borderSide: BorderSide.none,
                        ),
                      ),
                    ),
                  ),
                  const SizedBox(width: 8),
                  GestureDetector(
                    onTap: sendMessage,
                    child: Container(
                      padding: const EdgeInsets.all(12),
                      decoration: const BoxDecoration(
                        color: Color(0xFF1B5E20),
                        shape: BoxShape.circle,
                      ),
                      child: const Icon(Icons.send, color: Colors.white),
                    ),
                  )
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }
}


// Gmail açan fonksiyon
Future<void> gmailAc() async {
  final Uri emailUri = Uri(
    scheme: 'mailto',
    path: 'krdlnulusan@gmail.com',
    query: Uri.encodeFull(
      'subject=Bitki Hastalık Uygulaması Destek'
          '&body=Merhaba,\n\nUygulama ile ilgili bir sorum var:',
    ),
  );

  await launchUrl(
    emailUri,
    mode: LaunchMode.externalApplication,
  );
}

//  Ayarlar / Hakkında Sayfası
class SettingsPage extends StatelessWidget {
  const SettingsPage({super.key});

  @override
  Widget build(BuildContext context) {
    return Scaffold(

      //InfoPage ile birebir aynı AppBar
      appBar: PreferredSize(
        preferredSize: const Size.fromHeight(75),
        child: AppBar(
          elevation: 0,
          backgroundColor: Colors.transparent,
          automaticallyImplyLeading: false,
          flexibleSpace: Container(
            padding: const EdgeInsets.fromLTRB(20, 24, 20, 12),
            decoration: const BoxDecoration(
              gradient: LinearGradient(
                colors: [
                  Color(0xFF1B5E20),
                  Color(0xFF43A047),
                ],
                begin: Alignment.topLeft,
                end: Alignment.bottomRight,
              ),
              borderRadius: BorderRadius.only(
                bottomLeft: Radius.circular(24),
                bottomRight: Radius.circular(24),
              ),
            ),
            child: Row(
              children: [
                Container(
                  padding: const EdgeInsets.all(10),
                  decoration: BoxDecoration(
                    color: Colors.white.withOpacity(0.2),
                    shape: BoxShape.circle,
                  ),
                  child: const Icon(
                    Icons.settings,
                    color: Colors.white,
                    size: 24,
                  ),
                ),
                const SizedBox(width: 12),
                const Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      Text(
                        'Ayarlar',
                        style: TextStyle(
                          color: Colors.white,
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      SizedBox(height: 2),
                      Text(
                        'Uygulama bilgileri ve yardım',
                        style: TextStyle(
                          color: Colors.white70,
                          fontSize: 12,
                        ),
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ),
        ),
      ),

      //  BODY
      body: ListView(
        padding: const EdgeInsets.all(16),
        children: [

          // ===== YARDIM / NASIL KULLANILIR =====
          const Text(
            "Yardım / Nasıl Kullanılır ?",
            style: TextStyle(
              fontSize: 20,
              fontWeight: FontWeight.bold,
              color: Color(0xFF1B5E20),
            ),
          ),
          const SizedBox(height: 10),

          Card(
            elevation: 4,
            shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(16),
            ),
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                children: const [

                  ListTile(
                    contentPadding: EdgeInsets.zero,
                    leading: Icon(Icons.camera_alt, color: Color(0xFF1B5E20)),
                    title: Text(
                      "Fotoğraf Nasıl Çekilmeli?",
                      style: TextStyle(fontWeight: FontWeight.bold),
                    ),
                    subtitle: Text(
                      "Yaprak net ve bulanık olmayacak şekilde, "
                          "kameraya yakın konumda çekilmelidir.",
                    ),
                  ),

                  SizedBox(height: 12),

                  ListTile(
                    contentPadding: EdgeInsets.zero,
                    leading: Icon(Icons.wb_sunny, color: Color(0xFF1B5E20)),
                    title: Text(
                      "Işık Önerisi",
                      style: TextStyle(fontWeight: FontWeight.bold),
                    ),
                    subtitle: Text(
                      "Doğal gün ışığında veya iyi aydınlatılmış "
                          "bir ortamda fotoğraf çekilmesi önerilir.",
                    ),
                  ),

                  SizedBox(height: 12),

                  ListTile(
                    contentPadding: EdgeInsets.zero,
                    leading: Icon(Icons.crop, color: Color(0xFF1B5E20)),
                    title: Text(
                      "Yaprak Kadrajı",
                      style: TextStyle(fontWeight: FontWeight.bold),
                    ),
                    subtitle: Text(
                      "Yaprak kadrajın büyük bir kısmını kaplamalı, "
                          "arka planda fazla nesne bulunmamalıdır.",
                    ),
                  ),
                ],
              ),
            ),
          ),

          const SizedBox(height: 30),

          // İLETİŞİM
          const Text(
            "İletişim",
            style: TextStyle(
              fontSize: 20,
              fontWeight: FontWeight.bold,
              color: Color(0xFF1B5E20),
            ),
          ),
          const SizedBox(height: 10),

          Card(
            elevation: 4,
            shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(16),
            ),
            child: ListTile(
              leading: const Icon(Icons.email, color: Color(0xFF1B5E20)),
              title: const Text("E-posta Gönder"),
              subtitle: const Text("Öneri, soru veya hata bildirimi"),
              trailing: const Icon(Icons.arrow_forward_ios, size: 16),
              onTap: () {
                gmailAc();
              },
            ),
          ),

          const SizedBox(height: 30),

          // UYG BİLGİLERİ
          const Text(
            "Uygulama Bilgileri",
            style: TextStyle(
              fontSize: 20,
              fontWeight: FontWeight.bold,
              color: Color(0xFF1B5E20),
            ),
          ),
          const SizedBox(height: 10),

          Card(
            elevation: 4,
            shape: RoundedRectangleBorder(
              borderRadius: BorderRadius.circular(16),
            ),
            child: Column(
              children: const [
                ListTile(
                  leading: Icon(Icons.info_outline, color: Color(0xFF1B5E20)),
                  title: Text("Uygulama Adı"),
                  trailing: Text("BitkiPlus"),
                ),
                Divider(height: 1),
                ListTile(
                  leading: Icon(Icons.info, color: Color(0xFF1B5E20)),
                  title: Text("Versiyon"),
                  trailing: Text("v2.1.4"),
                ),
              ],
            ),
          ),

          const SizedBox(height: 80), //  nav bar güvenli boşluk
        ],
      ),
    );
  }
}
