# \# YMH219-SpeechApp

# 

# Windows Forms ile geliştirilmiş, metni sesli okuyan (Text-to-Speech) ve mikrofondan alınan konuşmayı metne çeviren (Speech-to-Text) bir masaüstü uygulamasıdır. Nesne Tabanlı Programlama (YMH219) dersi ek uygulama ödevlerinin 4. parçasıdır.

# 

# \## Özellikler

# 

# \*\*Metni Oku (Text-to-Speech)\*\*

# \- Metin kutusuna yazılan metni sesli okutur.

# \- Başlat, Durdur, Duraklat ve Temizle işlevleri bulunur.

# \- Okuma durumu etiket üzerinde gösterilir.

# 

# \*\*Metni Yazdır (Speech-to-Text)\*\*

# \- Dinle butonu ile mikrofondan ses kaydı başlatılır.

# \- Dinlemeyi Durdur butonu ile kayıt bitirilir, ses Türkçe olarak metne çevrilir.

# \- Çözümlenen metin kutuda gösterilir, Temizle ile silinebilir.

# \- Kayıt ve çözümleme durumu etiket üzerinde gösterilir.

# 

# \*\*Hata yönetimi\*\*

# \- Model dosyası bulunamazsa kullanıcıya bildirilir ve dinleme devre dışı kalır.

# \- Mikrofon ya da çözümleme hatalarında uygulama kapanmaz, kullanıcıya açıklayıcı mesaj gösterilir.

# 

# \## Ekran Görüntüleri

# 

# \### Metin Okuma (Text-to-Speech)

# Metin kutusuna yazılan metin Başlat ile sesli okunur.

# 

# !\[Metin okuma](screenshots/text-to-speech.png)

# 

# \### Konuşmadan Metne (Speech-to-Text)

# Dinle ile mikrofondan alınan ses, Dinlemeyi Durdur'dan sonra metne çevrilir.

# 

# !\[Konuşmadan metne](screenshots/speech-to-text.png)

# 

# \### Temizleme

# Her iki bölümde de Temizle butonu ilgili kutunun içeriğini siler.

# 

# !\[Konuşma kutusunu temizleme](screenshots/temizle-speech.png)

# !\[Metin kutusunu temizleme](screenshots/temizle-tts.png)

# 

# \## Kullanılan Teknolojiler

# 

# | Teknoloji | Kullanım amacı |

# |---|---|

# | C# / .NET 10 | Uygulama dili ve çalışma ortamı |

# | Windows Forms | Kullanıcı arayüzü |

# | System.Speech (NuGet) | Metni sesli okuma (Text-to-Speech) |

# | Whisper.net | Türkçe konuşmayı metne çevirme (Speech-to-Text) |

# | Whisper.net.Runtime | Whisper.net için çalışma zamanı kütüphanesi |

# | NAudio | Mikrofondan ses kaydı alma |

# 

# \## Kurulum ve Çalıştırma

# 

# \### Gereksinimler

# \- Windows 10 veya üzeri

# \- Visual Studio 2026 (veya .NET 10 SDK destekleyen bir sürüm)

# \- Çalışan bir mikrofon

# 

# \### Adımlar

# 

# 1\. Depoyu klonla:

# 

# ```bash

# git clone https://github.com/esmanuryilmaz3012/YMH219-SpeechApp.git

# ```

# 

# 2\. `YMH219-SpeechApp.sln` dosyasını Visual Studio ile aç.

# 

# 3\. NuGet paketlerinin otomatik yüklendiğinden emin ol. Yüklenmezse \*\*Çözüm Gezgini → Projeye sağ tık → NuGet paketlerini yönet\*\* ekranından şu paketleri kur:

# &#x20;  - `System.Speech`

# &#x20;  - `Whisper.net`

# &#x20;  - `Whisper.net.Runtime`

# &#x20;  - `NAudio`

# 

# 4\. Whisper Türkçe modelini indir. Dosya yaklaşık 140 MB'tır:

# 

# &#x20;  `https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-base.bin`

# 

# 5\. İndirilen `ggml-base.bin` dosyasını, derlenmiş uygulamanın bulunduğu klasöre kopyala:

# 

# ```

# YMH219-SpeechApp\\bin\\Debug\\net10.0-windows10.0.19041.0\\

# ```

# 

# Model dosyası repoya eklenmemiştir, çünkü boyutu büyüktür ve `bin/` klasörü `.gitignore` ile dışarıda tutulur.

# 

# 6\. Visual Studio'da \*\*F5\*\* ile uygulamayı başlat.

# 

# \### Kullanım

# 

# \- \*\*Metni Oku:\*\* Üst kutuya metin yaz ve \*\*Başlat\*\*'a bas. Duraklatmak için \*\*Duraklat\*\*, bitirmek için \*\*Durdur\*\* kullan.

# \- \*\*Metni Yazdır:\*\* \*\*Dinle\*\*'ye bas, Türkçe konuş, ardından \*\*Dinlemeyi Durdur\*\*'a bas. Birkaç saniye içinde metin alt kutuda görünür.

# 

# \## Bilinen Sınırlamalar

# 

# \- \*\*Gerçek zamanlı çözümleme yok.\*\* Whisper canlı akış yapmadığı için metin, dinleme bittikten sonra toplu olarak çıkar. Dinleme sırasında kutu boş kalır.

# \- \*\*Arka plan sesleri yazılabilir.\*\* Whisper, müzik veya sessiz sesleri `\[...müzik çalıyor...]` gibi etiketlerle yazabilir.

# \- \*\*Noktalama ve büyük-küçük harf tutarsız olabilir.\*\* Metin genel olarak doğru çıkar ama yazım her zaman kusursuz değildir.

# \- \*\*Kısa kayıtlar atlanır.\*\* 1 saniyeden kısa kayıtlar çözümlenmez.

# \- \*\*Model dosyası repoda yoktur.\*\* Uygulamayı çalıştırmadan önce yukarıdaki adımlarla modelin indirilip doğru klasöre kopyalanması gerekir.

# \- \*\*Yalnızca Windows.\*\* Text-to-Speech için System.Speech ve mikrofon kaydı için Windows ses altyapısı kullanılır.

# 

# \## Geliştirme Notları

# 

# \- Speech-to-Text bölümünde `Whisper.net` ile ses kaydı ve çözümleme ayrı iş parçacıklarında çalışır. Form kontrollerine yalnızca `RunOnUi` yardımcı metodu üzerinden erişilir.

# \- Dinleme sırasında mikrofondan gelen 16 bit ses örnekleri 0-1 aralığına çevrilip bellekte biriktirilir ve dinleme bitince Whisper'a verilir.

# 

# \---

# 

# \*\*Öğrenci:\*\* Esmanur Yılmaz - 250541033

