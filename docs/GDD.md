# AXIOM: Theorem of Rebellion — Game Design Document

Son güncelleme: 18 Aralık 2026

## Genel bakış

AXIOM, Unity 6.3 LTS ile yapılan ve **3D track**’te değerlendirilecek üçüncü şahıs bir gizlilik-strateji oyunudur. Oyuncu, işgal altındaki bir bilim akademisinde derste öğrendiği bilimi silaha çevirir ve tek bir gecede süper silah projesini sabote eder. Bir oyun 5–10 dakika sürer.

| Başlık | Karar |
| --- | --- |
| Tür | Üçüncü şahıs gizlilik + taktik, orta dozda çatışma |
| Motor | Unity 6.3 LTS, URP |
| Platform | Windows standalone build |
| Track | 3D (100 puan) |
| Oynanış süresi | 5–10 dakika, tek bölüm, 5 bölge |
| Esin kaynakları | Code Geass (maskeli strateji dehası), İkinci Dünya Savaşı atmosferi, bilim akademisi |
| Görsel dil | Stilize-gerçekçi gotik Viktoryen + 1940’lar dieselpunk, low-poly destekli |
| Oyun içi dil | İngilizce ve Almanca, Ayarlar'dan oyun içinde değişir (bütün metinler `Data/Localization/AXIOM_Texts.csv`) |

### Tasarım sütunları

1. **Akıl kaba kuvvetten güçlüdür.** Her engel gizlilikle ya da bilimle aşılabilir. Çatışma vardır ama son çaredir; Lucian kimseyi öldürmez, sersemletir ve bayıltır.
2. **Her ders bir alettir.** Oyuncunun kullandığı her mekanik bir derste öğrenilir. Hikâye ile oynanış aynı şeyi anlatır.
3. **Yapay zekâ okunabilirdir.** Oyuncu her NPC’nin ne düşündüğünü görür: şüphe göstergesi, kısa replikler, tepki animasyonları. Bu, rubriğin en ağır kalemi olan NPC AI’ın demoda net görünmesini sağlar.

### Tek cümlelik özet

*Derslerden sıkılmış bir öğrenci, maskeli AXIOM kimliğiyle akademisini işgal eden orduya karşı fiziği, elektriği ve optiği kullanarak sessiz bir isyan başlatır.*

## Hikâye ve dünya

Oyun alternatif bir 1940’larda, kurgusal Aldenmoor ülkesinde geçer. Akademi binası 1820’lerden kalma gotik bir yapıdır; sokaklarda ise savaş dönemi üniformaları, projektörler, propaganda afişleri ve dizel makineler vardır. Gerçek kişi, ülke ve sembol kullanılmaz; atmosfer kurgusal karşılıklarla verilir.

### Dünya öğeleri

| Öğe | Açıklama |
| --- | --- |
| Aldenmoor Doğa Felsefesi Akademisi | Kıtanın en eski bilim okulu. Sivri kemerler, vitraylar, dev bir kütüphane ve bir saat kulesi. Artık bir askerî araştırma üssü. |
| Demir Konkordato | Kıtayı ele geçiren askerî rejim. Renkleri antrasit, çelik grisi ve kırmızı. Amblemi: üç dişli çarkın ortasında dikey bir kılıç. |
| Proje HELIOS | Güneş ışığını dev ayna dizileriyle odaklayıp elektrikle yükselten bir şehir yakıcı silah. Profesörler zorla bunun üzerinde çalıştırılıyor. |
| AXIOM | Lucian’ın maskeli kimliği. Sembolü matematikteki “bu nedenle” işareti: **∴** |

### Hikâye akışı

1. **Prolog — Son ders (Amfi, gün batımı).** Prof. Lenz optik ve rezonans üzerine yasaklı bir ders anlatır. Albay Kessler dersi basar ve Lenz’i laboratuvara götürür. Lenz giderken Lucian’ın kitabının arasına Mesmer Lensi’ni ve şifreli bir not bırakır.
2. **Perde 1 — Maskenin doğuşu (Avlu).** Lucian gece yatakhaneden sızar, maskeyi takar. AXIOM ilk kez devriyelerin arasından geçer.
3. **Perde 2 — Lenz’in notları (Büyük Kütüphane).** Lenz’in kitap kenarlarına gizlediği notlar HELIOS’un zayıf noktasını gösterir: ayna dizisini besleyen ana kondansatör.
4. **Perde 3 — Sabotaj (Laboratuvar Kanadı).** AXIOM sigorta kutusuyla kanadı karartır ve kondansatörü aşırı yükleyerek HELIOS’u çalışmaz hale getirir.
5. **Final — Yayın (Saat Kulesi).** AXIOM HELIOS planlarını alır ve kulenin radyo vericisinden ilk manifestosunu yayınlar: *“Reason cannot be chained.”* Alarm çalar; çatıdan kaçış başlar.
6. **Epilog.** Sabah akademinin duvarlarında ∴ işaretleri belirir. Öğrenciler sessizce direnişe katılır. Devam ipucu olarak Kessler’in radyo anonsu duyulur.

### Anlatım yöntemi

Ara sahne yerine kapsamı küçük tutan araçlar kullanılır: kısa diyalog kutuları, Lucian’ın alaycı iç sesi (Lelouch tonu), toplanabilir notlar, propaganda afişleri, kara tahta yazıları ve Kessler’in hoparlör anonsları. Timeline ile yapılmış üç sahne vardır. İkisi oyunun başındadır: 64 saniyelik **açılış filmi** (işgal altındaki şehir, Kessler ve HELIOS, Hale, Marsh, Lenz, Clara, Lucian ve maske) ve hemen ardından gelen **prolog dersi**. Filmi Lucian bir ispat gibi anlatır: önce olgular, sonra "Öyleyse:" ve AXIOM. Enter filmi, ikinci basışta dersi atlar; film yalnızca yeni oyunda oynar, kayıt noktasından dönüşte oynamaz. Üçüncüsü 40 saniyelik **kapanış filmidir**: çatıdan kaçıştan sonra AXIOM’un manifestosu bir radyodan duyulur; şehir, bayraklar, askerler ve kule çatısındaki AXIOM görünür. Son cümle "Reason cannot be chained.", ardından ∴ Q.E.D. ve zafer ekranı gelir.

## Karakterler

Oyunda dört adlandırılmış karakter ve üç NPC türü var. Gerçek kişilere benzeyen karakterler yalnızca esin düzeyinde kalır; isim, yüz ve biyografi kurgusaldır.

| Karakter | Rol | Görünüm | Oyundaki karşılığı |
| --- | --- | --- | --- |
| **Lucian Vale / AXIOM** | Oyuncu. 19 yaşında, sıkılmış, alaycı ve çok zeki bir fizik öğrencisi | Gündüz: koyu lacivert akademi ceketi, gümüş düğmeler. Gece: siyah yüksek yakalı pelerin, beyaz porselen maske, alnında altın **∴** | Oynanabilir karakter. Humanoid rig, Mixamo animasyonları |
| **Prof. Albrecht Lenz** | Akıl hocası. Einstein’dan esinlenmiş, keman çalan, dağınık beyaz saçlı fizikçi | Yıpranmış tüvit ceket, hırka, yuvarlak gözlük | Prologda dersi anlatır (öğretici). Laboratuvarda esir. Keman melodisi oyunun ana müzik motifi |
| **Albay Viktor Kessler** | Antagonist. Konkordato’nun akademi komutanı | Uzun siyah deri palto, kırmızı kol bandı, monokl | Prologda görünür; sonra yalnızca hoparlör anonsları ve radyo sesiyle var olur |
| **Clara Whitmore** | Lucian’ın sınıf arkadaşı | Akademi üniforması, kitap çantası | Prologda kısa diyalog. Epilogda direnişe katılan ilk öğrenci |
| **Konkordato Muhafızı** | NPC tipi A, düşman | Gri yün üniforma, miğfer, cop + tabanca | Ana tehdit. 10 durumlu durum makinesi |
| **Öğrenci / Hademe** | NPC tipi B, sivil | Gece kıyafeti ya da hademe önlüğü | Tehlikeye tepki verir, muhafızlara ihbar eder |
| **Mekanik Av Köpeği** | NPC tipi C, düşman (vakit kalırsa) | Pirinç ve çelikten, buhar çıkaran dört ayaklı otomat | Kör ama çok iyi duyar |

## Oynanış: çekirdek döngü, kontroller ve kamera

Her bölgede aynı döngü tekrarlanır ve her seferinde yeni bir alet ya da NPC davranışı eklenir. Oyuncu kazanmak için saat kulesinden yayın yapıp çatıdaki kaçış noktasına ulaşır; canı sıfıra inerse kaybeder.

### Çekirdek döngü

1. **Gözlemle:** Devriye rotalarını, ışıklı ve karanlık alanları, sivilleri izle.
2. **Planla:** Hangi yoldan, hangi aletle geçeceğine karar ver.
3. **Bilimle müdahale et:** Ses yemi at, tuzak kur, ışıkları kes, Mesmer ile emir ver ya da arkadan bayılt.
4. **Hedefi tamamla:** Not, anahtar, şalter ya da sabotaj noktası.
5. **İlerle:** Sonraki bölgenin kapısı açılır, checkpoint kaydedilir.

### Kazanma, kaybetme ve tekrar

| Durum | Koşul | Sonuç |
| --- | --- | --- |
| Kazanma | Saat kulesinde yayını başlat, alarm altında çatıdaki kaçış noktasına ulaş | Zafer ekranı: süre, fark edilme sayısı, kullanılan aletler ve bir unvan (“Ghost”, “Strategist”, “Brute”) |
| Kaybetme | Can 0 | Game over ekranı: son checkpoint, baştan başla, ana menü |
| Checkpoint | Her bölge girişi | Oyuncu, NPC’ler ve alet şarjları o anki duruma döner |

### Zorluk seviyeleri

Ana menüde "Start" sonrası seçilir ve kaydedilir; ayarlardan değiştirilirse sonraki checkpoint'te geçerli olur. Bu belgedeki
bütün sayılar **Normal** içindir: `DifficultyProfile` onları çarpar, kopyalamaz. Muhafız sayısı, yollar ve görevler her seviyede
aynıdır, yani her seviye bitirilebilir.

| Değer | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Şüphe dolma hızı (siviller dahil) | × 0,65 | × 1 | × 1,3 |
| Muhafız hasarı (tabanca / cop) | × 0,6 (6 / 12) | 10 / 20 | × 1,4 (14 / 28) |
| Tabanca isabeti | × 0,75 | × 1 | × 1,15 |
| İlk atıştan önce nişan | 1,2 sn | 0,8 sn | 0,6 sn |
| Volta süresi | 9 sn | 7 sn | 5 sn |
| Checkpoint'ten sonra alet şarjı | tam | tam | yarısı (yukarı yuvarlanır) |
| Alet ipucu | hep açık | alet iki kez kullanılana kadar | yok |
| Görev metni | hep açık | hep açık | 10 sn sonra kaybolur, duraklatınca geri gelir |

### Orta dozda çatışma

- **Muhafızlar saldırır:** 2 m içinde cop (20 hasar; darbe sallamadan 0,46 sn sonra ve oyuncu hâlâ 2,4 m içindeyse iner, geri çekilerek kaçılır), 2–12 m arası tabanca (10 hasar; isabet mesafeyle %70’ten %30’a düşer, oyuncu koşuyorsa daha da düşer). Muhafız 8 m’ye kadar yaklaşıp saldırıya geçer (12 m’yi aşınca yeniden kovalar) ve ilk saldırıdan önce 0,8 sn nişan alır, böylece oyuncunun tepki verecek zamanı olur. Oyuncunun 100 canı vardır ve 6 saniye hasar almazsa yavaşça yenilenir.
- **Oyuncu öldürmez:** Arkadan yaklaşıp **takedown** ile bayıltır, Volta Tuzağı ile sersemletir. Baygın bir muhafızı başka bir muhafız ya da öğrenci bulursa alarm verir. Bu, NPC’lerin birbirini uyarmasını doğal olarak oyuna sokar.
- **Final gerilimi:** Yayından sonra genel alarm başlar ve tüm muhafızlar kuleye yönelir. Ek bir yapay zekâ gerekmeden bir kaçış sahnesi oluşur. Mekanik yürüteç boss’u yalnızca zaman kalırsa eklenir.

### Hareket ve gizlilik

- **Yürüme:** Sessiz, gürültü yarıçapı 3 m.
- **Koşma:** Hızlı, gürültü yarıçapı 8 m.
- **Çömelme:** Yavaş, gürültü yok, görünürlük %50.
- **Zıplama ve eğimler:** CharacterController ile eğim limiti 45°, merdiven ve rampalar desteklenir.
- **Işık:** Oyuncunun durduğu ışık bölgesi görünürlüğünü belirler. Karanlıkta muhafızın görüş mesafesi yarıya iner.

### Kontroller (Input System)

| Eylem | Klavye + fare | Gamepad |
| --- | --- | --- |
| Hareket | WASD | Sol çubuk |
| Kamera | Fare | Sağ çubuk |
| Koş | Left Shift (basılı) | Sol çubuğa bas |
| Çömel | C / Left Ctrl | B / Daire |
| Zıpla | Space | A / Çarpı |
| Etkileşim, takedown, sürükleme | E (basılı) | Y / Üçgen (basılı) |
| Nişan al | Sağ tık (basılı) | LT |
| Alet kullan / fırlat | Sol tık | RT |
| Alet seç | 1–3 / tekerlek | D-pad sol-sağ |
| Mesmer Lensi | Q | RB |
| Hedefler ve notlar | Tab | Select |
| Duraklat | Esc | Start |

Kontroller oyun içinde iki yerde anlatılır: prologdaki derste kara tahta üzerinde ve duraklatma menüsündeki Kontroller sayfasında.

### Kamera (Cinemachine 3)

- Omuz üstü üçüncü şahıs kamera, sağ omuz ofseti; nişan alırken yaklaşır ve FOV daralır.
- **Duvar içinden geçmeme:** Cinemachine’in çarpışma çözümü (Deoccluder / Decollider ya da Third Person Follow’un dahili çarpışma ayarı). Rubrik bunu açıkça istediği için demoda dar bir koridorda gösterilecek.
- Kamera sarsıntısı (Impulse) hasar alındığında ve Volta patlamasında devreye girer.
- Fare hassasiyeti ve Y ekseni ters çevirme ayarlar menüsünde.

## Bilim aletleri ve etkileşimli nesneler

Üç alet ana oynanışı taşır; dördüncüsü yalnızca zaman kalırsa eklenir. Her aletin tüm değerleri bir `GadgetData` ScriptableObject’inde durur ve Inspector’dan ayarlanır.

### Aletler

| Alet | Öğrenildiği ders | Nasıl çalışır | Başlangıç değerleri | Rubrikteki karşılığı |
| --- | --- | --- | --- | --- |
| **Akustik Rezonatör** | Fizik: ses ve rezonans | Nişan alınır, fırlatma yayı çizilir, Rigidbody olarak atılır. Çarptığında çınlar ve bir ses olayı yayar. Nişan alırken sesin duyulacağı alan yerde halka olarak görünür. | 3 şarj, 12 m ses yarıçapı, 2 sn çınlama | Duyma algısı, fırlatılabilir nesne, Rigidbody |
| **Volta Tuzağı** | Elektromanyetizma | Yere kurulur; nişan alırken yeri ve tetik alanı önceden görünür. Tetikleyiciye giren muhafızı sersemletir. Kilitli bir kapı paneline takılırsa kapıyı açar. | 2 şarj (en çok 3), 7 sn sersemletme, 1,5 m tetik yarıçapı | Trigger, Stunned durumu, switch etkileşimi |
| **Mesmer Lensi** (Geass karşılığı) | Optik + “nöral rezonans” | Hedefle göz teması gerekir: muhafız seni görüyor olmalı ama henüz alarm vermemiş olmalı. Tek bir emir verilir: *Şurada ara*, *Kapıyı aç*, *Unut ve uyu* (20 sn); korkmuş sivile *Unut*. **Her NPC’ye yalnızca bir kez işler.** | 3 kullanım, 15 m menzil, görüş hattı Raycast’i | Commanded durumu, Raycast, risk-ödül kararı |
| *Duman Şişesi* (opsiyonel) | Kimya | Kırılınca 6 sn duman bulutu oluşur, içinden geçen görüş Raycast’leri engellenir. | 2 şarj, 4 m yarıçap | Görüş hattını kesen ortam |

Mesmer’in tasarımı bilinçli olarak risklidir: kullanmak için muhafızın görüş konisine girmen ve şüphe göstergesi dolmadan emri vermen gerekir. Bu, Code Geass’taki “göz teması ve tek emir” kuralını kopyalamadan oynanışa çevirir. Görsel olarak Lucian’ın sol gözünde altın bir ∴ halkası belirir.

### Etkileşimli nesneler

Rubrik en az iki tür istiyor; oyunda beş tür var.

| Nesne | Davranış | Kullanılan fizik |
| --- | --- | --- |
| Kapılar | Kilitli, anahtarlı ya da panelli. NPC’ler kendi kapılarını otomatik açar. | Collider, trigger, NavMeshObstacle (carve) |
| Sigorta kutusu / şalter | Bölgenin ışıklarını 30 sn kapatır. Bir muhafız gelip tekrar açar (yeni bir Investigate hedefi). | Raycast ile etkileşim, olay yayını |
| Toplanabilirler | Alet şarjları, Lenz’in notları, anahtarlar | Trigger |
| Görev eşyaları | Kondansatör sabotaj noktası, HELIOS planları, yayın konsolu | Raycast + basılı tutma etkileşimi |
| Fırlatılabilirler | Rezonatör ve masalardaki cam şişeler (kırılınca küçük ses olayı) | Rigidbody, çarpışma olayı |

### Katmanlar (Layers)

`Player`, `NPC`, `Environment`, `Interactable`, `Throwable`, `VisionBlocker`, `Ragdoll/Unconscious`. Görüş Raycast’i yalnızca `Environment` ve `VisionBlocker` katmanlarına çarpar; böylece başka bir NPC’nin gövdesi görüşü kapatmaz, duvarlar ve duman kapatır.

## NPC yapay zekâsı

Rubriğin 25 puanlık “Excellent” seviyesi oyunun merkezidir: iki ayrı NPC türü NavMesh agent kullanır, her biri dört ya da daha fazla durumlu bir durum makinesiyle çalışır ve algı görüş konisi + görüş hattı Raycast’i + duyma + diğer NPC’leri uyarma sistemlerinin birleşimidir. Bu bölümdeki kod, rubrik gereği öğrencinin kendisi tarafından yazılmalı ve demoda anlatılabilmelidir.

### Algı sistemi (her iki türde ortak bileşenler)

| Bileşen | Nasıl çalışır | Ayarlanabilir değerler (ScriptableObject) |
| --- | --- | --- |
| `VisionSensor` | Önce mesafe, sonra açı, sonra gözden oyuncunun baş, göğüs ve ayak noktalarına üç ışın. Sonuç tek sayı: görünürlük = G (görünen nokta / 3) × A (açı) × I (ışık) × H (hareket) × D (1 − (mesafe / menzil)²). 1,8 m içinde önden ve yandan ışık ve açı sayılmaz; arkası her zaman kördür. | Koni 110°, menzil 16 m, yan görüş 95° / 8 m (× 0,3), karanlık × 0,35, çömelip duran × 0,3, çömelerek × 0,5, ayakta duran × 0,6, koşan × 1,4 |
| `SuspicionMeter` | Saniyede k × görünürlük kadar dolar, görmeyince söner. 0,3’te Şüphelenme, 1,0’da Kovalama. | k = 0,9 (dolma hızı), sönme hızı, eşikler |
| `HearingSensor` | Ses olaylarını (konum, yarıçap, tür) dinler. Duvar arkasındaki sesi zayıflatmak için NavMesh yol uzunluğu yarıçapın 1,5 katından kısaysa duyar. | Duyma çarpanı, ses türü öncelikleri |
| `AlertBroadcaster` | Kovalamaya geçen muhafız telsizle 25 m içindeki muhafızları son görülen konuma Araştırma’ya gönderir. Sivil ihbarı da aynı kanalı kullanır. Çağrılan muhafız 40 m’den (nöbetçi 15 m’den) uzun yürüyecekse gelmez, o yöne bakar. | Telsiz yarıçapı, en uzun yürüme mesafesi |
| `NavAgentAnimator` | Animator’ın `Speed` ve `Turn` parametrelerini agent hızından besler. Böylece animasyon hareketi takip eder. | Yumuşatma süresi |
| `GuardWeapon` | Muhafızın elinde ne olduğunu gösterir: sakinken eli boş, şüphelenince tabanca aşağıda, kovalarken nişan, 2 m içinde cop. Fenerli muhafız kavgada feneri kemerine asar. Atış `ShotEventChannel` ile duyurulur; namlu ateşi, mermi izi ve kıvılcım havuzdan gelir. Hasar kuralı yalnızca `GuardAttackState` içindedir. | Iska payı, kılıfa koyma süresi |
| `StuckDetector` | Yolu olduğu halde 2 sn boyunca hızı 0,1’in altında kalan agent’ı yeniden yönlendirir ya da sonraki noktaya geçirir. “NPC hiç takılmaz” maddesinin güvencesi. | Süre, hız eşiği |

Tüm ses kaynakları tek bir olay kanalından geçer: ayak sesleri, rezonatör, kırılan şişe, silah sesi, alarm zili. Bu, duyma sistemini test etmeyi ve demoda göstermeyi kolaylaştırır.

### NPC tipi A: Konkordato Muhafızı (10 durum)

Her muhafızın sakin görevi ya **Devriye** (birkaç duraklı tur) ya da **Nöbet** (tek durak) olur. Hangisi olduğunu rotasındaki
durak sayısı belirler; diyagramdaki "Devriye" kutusu ikisini de temsil eder. Toplantı subayının **Eşlik** görevi,
hocaların yanında tutulan bir nöbettir.

```mermaid
stateDiagram-v2
    [*] --> Devriye
    Devriye --> Suphelenme: görüş
    Devriye --> Arastirma: ses (en yakın 2 muhafız) / ihbar / telsiz
    Devriye --> Dinleme: ses, başkası gidiyor
    Dinleme --> Devriye: 4 sn
    Dinleme --> Suphelenme: görüş
    Suphelenme --> Kovalama: şüphe dolar (1.0)
    Suphelenme --> Arastirma: şüphe söner
    Arastirma --> Kovalama: oyuncu görüldü
    Arastirma --> Arama: boş çıktı
    Kovalama --> Saldiri: menzilde
    Saldiri --> Kovalama: menzil dışı
    Kovalama --> Arama: 4 sn görmedi
    Arama --> Kovalama: oyuncu görüldü
    Arama --> Devriye: 15 sn, iz yok
    note right of Kovalama: Kovalamaya geçince telsizle 25 m içindeki muhafızları Araştırma'ya çağırır
```

Her durumdan girilen kesme durumları: **Sersemleme** (Volta Tuzağı, 7 sn → Araştırma), **Emir altında** (Mesmer, emir biter → Devriye), **Baygın** (takedown, kalıcı).

Diyagram demoda kodu anlatırken de kullanılabilir: her kutu bir durum sınıfı, her ok tek bir geçiş koşuludur.

| Durum | Davranış | Çıkış koşulu |
| --- | --- | --- |
| Devriye | Sahnede yerleştirilmiş `PatrolRoute` noktaları arasında yürür, bazılarında durup noktanın "Look At" hedefine (kapı, pencere) ve iki yana bakar; yakın duvara bakmaz. | Görüş → Şüphelenme; ses, ihbar ya da telsiz → Araştırma |
| Nöbet | Tek noktada durur, görevine bakar, arada iki yana göz atar, kollarını kavuşturur. | Devriye ile aynı |
| Dinleme | Sesi duydu ama iki yakın muhafız gidiyor: yerinde kalır, 4 sn sese doğru bakar. | Süre biter → Devriye ya da Nöbet; görüş → Şüphelenme |
| Şüphelenme | Durur, sesin ya da gölgenin olduğu yöne döner, “Who’s there?” der. Şüphe göstergesi sarıdır. | Şüphe 1,0 → Kovalama; söner → Araştırma |
| Araştırma | Son duyulan ya da görülen noktaya temkinli yürür, varınca etrafa bakar. | Oyuncu görülür → Kovalama; boş çıkar → Arama |
| Kovalama | Koşarak oyuncuyu takip eder, telsizle diğerlerini çağırır. | Menzilde → Saldırı; 4 sn görmez → Arama |
| Saldırı | 2 m içinde cop, 2–12 m arası tabanca. | Menzil dışı → Kovalama |
| Arama | Son bilinen noktanın 8 m çevresinde 3 rastgele NavMesh noktasını kontrol eder, toplam 15 sn. Sonrasında görüşü kalıcı olarak %20 artar. | Oyuncu görülür → Kovalama; süre biter → Devriye |
| Sersemleme | Volta Tuzağı ile 7 sn yere düşer, algı kapalı. Yerdeyken her yönden bayıltılabilir. | Süre biter → Araştırma |
| Emir altında | Mesmer emrini yerine getirir, sonra emir anını unutur. Bir daha etkilenmez. Uyuyanı gören arkadaşı yanına gidip uyandırır. | Emir biter → Devriye |

**Odaya giriş** (`RoomEntryAlert`): Maskeli AXIOM toplantı salonuna ya da Vale'in odasına ayakta girerse içeridekiler kapıya döner,
muhafızın şüphesi 0,35'ten başlar. Çömelerek girerse kimse başını çevirmez.

Takedown ile bayıltılan muhafız **Baygın** olur ve oyun sonuna kadar kalkmaz; ancak görülürse diğerlerini alarma geçirir.

**Bedeni saklama** (`PlayerBodyDrag`, `GuardBody`, `HidingPlace`): Oyuncu baygın muhafızın omuzlarında E'yi basılı tutar ve onu geri geri,
1,3 m/sn ile çeker. Sürtme sesi 2,5 m'den duyulur; sürüklerken alet, takedown ve zıplama yoktur. Koşmak, darbe almak ya da bacakların
takılması bedeni bıraktırır. Karanlıktaki beden yalnızca yarı mesafeden (8 m) görülür. Yanında boş bir **branda** varsa E ile altına saklanır ve
bir daha bulunmaz. Haritada 12 branda vardır, her biri tek beden alır. Saklanan arşivcinin anahtarı yine alınabilir.

### NPC tipi B: Öğrenci / Hoca / Hademe (8 durum)

Siviller oyuncunun düşmanı değildir ama korktukları için onu ele verebilirler. Rubrikteki “tehlikeye tepki veren sivil” örneğinin karşılığıdır.

| Durum | Davranış | Çıkış koşulu |
| --- | --- | --- |
| Rutin | Sahnede yerleştirilmiş aktivite noktaları arasında dolaşır ve orada yaptığı işe bakar: kitap okur, sohbet eder, yer siler, masasında oturur. | AXIOM’u, baygın ya da dövüşen muhafızı, paniğe kapılan birini (5 m) görür ya da silah sesi duyar → Fark etme; genel alarm → Çekilme |
| Fark etme | 1 sn donar, başının üstünde “!” belirir; oturan ayağa kalkar. | Role göre: hoca → Sığınma ya da Siper alma; hademe → İhbar; öğrenci → Kaçış. AXIOM 4 m içindeyse herkes → Siper alma |
| Kaçış | AXIOM’un göremediği ve yolu onun yanından geçmeyen en yakın güvenli noktaya koşar. | Ulaşır → Sakinleşme; çıkış yok → Siper alma |
| İhbar | En yakın muhafıza koşar. Muhafız durup ona döner, hademe eliyle yönü gösterir; muhafız cevap verip Araştırma’ya gider. | Gösterme biter → Sakinleşme; muhafız devre dışı → Kaçış |
| Sığınma | 10 m içindeki muhafızın arkasına koşar. | Ulaşır → Siper alma |
| Siper alma | Çömelip başını kapatır. Mesmer ile “Unut” emri verilebilir. | AXIOM uzaklaşır (öğrenci 6 m, hoca 18 m) → Kaçış; 15 sn görmez → Sakinleşme |
| Sakinleşme | Kaçtıysa 20 sn saklanır, değilse 10 sn bekler. Saklanırken onu yalnızca 6 m’den yakın görünen AXIOM yeniden korkutur. | Süre biter → Rutin |
| Çekilme | Genel alarmda güvenli bir yere gider ve alarm bitene kadar orada kalır. | Alarm biter → Rutin; korkar → Fark etme |

### NPC tipi C: Mekanik Av Köpeği (vakit kalırsa)

Kör ama duyma yarıçapı muhafızın iki katı. Durumları: Koklama devriyesi, Dinleme, İz sürme, Atılma, Sersemleme. Rezonatöre muhafızdan çok daha hızlı koşar; bu da onu yönlendirilebilir bir tehdit yapar. Algısının diğerlerinden tamamen farklı olması demoda güçlü görünür.

## Bölüm tasarımı

Oyun tek bir sahnede, birbirine bağlı beş bölgeden oluşur. Her bölge yeni bir mekanik öğretir ve zorluk adım adım artar. Seviye ProBuilder ile gri kutu olarak kurulur, sonra modeller ve dokularla giydirilir. Toplam alan yaklaşık 120 × 80 m’dir.

### Bölgeler

| # | Bölge | Hikâye anı | Öğretilen mekanik | NPC’ler | Işık dili | Etkileşimler |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | **Amfi** (prolog, gün batımı) | Lenz’in son dersi, Kessler’in baskını | Hareket, kamera, etkileşim; Mesmer Lensi alınır | 6 öğrenci (Rutin), kapıda 1 muhafız (yalnızca gözlem) | Vitraylardan sıcak altın ışık | Kara tahta, Lenz’in kitabı |
| 2 | **Avlu** (gece) | AXIOM’un ilk adımı | Görüş konisi, çömelme, Akustik Rezonatör | 2 devriye muhafızı, 1 dönen projektör | Ay ışığı mavisi; projektör kırmızı-sarı | Avlu kapısı, rezonatör yedekleri |
| 3 | **Büyük Kütüphane** | Lenz’in gizli notları | Takedown, sivil tepkisi, ilk zorunlu Mesmer (anahtar muhafızdadır: *Kapıyı aç*) | 2 muhafız, 3 öğrenci, 1 hademe | Masa lambalarından ışık adacıkları, raflar arası karanlık, üst galeri | Notlar, arşiv kapısı, cam şişeler |
| 4 | **Laboratuvar Kanadı** | HELIOS sabotajı | Volta Tuzağı, sigorta kutusuyla karartma | 3 muhafız (+ av köpeği, opsiyonel) | Tesla bobinlerinin mavi-mor titreşimi; karartmadan sonra yalnızca kırmızı acil ışıklar | Sigorta kutusu, panelli kapı, kondansatör |
| 5 | **Saat Kulesi** | Planlar ve yayın, kaçış | Tüm aletleri birlikte kullanma, alarm altında hareket | 2 kule muhafızı + alarmla gelen tüm muhafızlar | Saat kadranının arkadan aydınlatılması oyuncuyu yukarı çeker; alarmda kırmızı | HELIOS planları, yayın konsolu, çatı kaçış noktası |

### Işığın dili

Rubrik “ışık oyuncuyu yönlendirsin” diyor; bu oyunda ışığın üç sabit anlamı var ve hiçbir yerde bozulmaz.

- **Sıcak altın ışık = ilerleme yolu.** Sonraki kapı, görev eşyası, checkpoint. Oyuncu bir sonraki hedefi önce ışıkta görür.
- **Soğuk mavi gölge = saklanma.** Ay ışığı alanında muhafızın görüşü yarıya iner.
- **Kırmızı = Konkordato ve tehlike.** Projektörler, bayraklar, alarm.

Yazı ya da ok kullanılmaz; yönü mimari, ışık ve NPC’lerin bakışı verir.

### Teknik notlar

- **NavMesh:** AI Navigation paketindeki `NavMeshSurface` tüm seviyede tek seferde bake edilir. Agent yarıçapı 0,35 m. Kapılar `NavMeshObstacle` (carve) kullanır. Merdivenler ve galeri geçişleri bake sonrası kontrol edilir.
- **Kütüphane kapısı arkadan kapanır:** AXIOM 3 m içeri girince ve kapı ağzı boşsa kapı yeniden yükselir (`GateShutsBehindPlayer`). Avluda kovalayan muhafızlar içeri giremez; avluya dönüş servis yolundandır.
- **Işıklandırma:** Mixed lighting, statik mimari için baked lightmap, karakterler için Light Probe, metal ve cam için Reflection Probe. Volumetrik his için URP sisi.
- **Modülerlik:** 4 × 4 m ProBuilder duvar, kemer, sütun ve merdiven parçaları prefab olarak tekrar kullanılır.
- **Süre hedefi:** İlk oynanışta 6–8 dakika; ustalıkla 3 dakikadan kısa.

## Oyun durumu, UI ve HUD

Tek bir `GameStateManager` tüm geçişleri yönetir; UI ise her karede değil, yalnızca olay geldiğinde güncellenir. Menüler klavye ve gamepad ile tam olarak kullanılabilir.

### Oyun durumları

| Durum | Giriş | Çıkış |
| --- | --- | --- |
| MainMenu | Oyun açılışı, zafer ya da game over sonrası | Başla / Devam → Playing |
| Playing | Açılış filmi ve prolog ya da checkpoint’ten yükleme | Esc → Paused; can 0 → GameOver; kaçış → Closing |
| Dialogue | Diyalog tetikleyicisi | Diyalog biter → Playing |
| Paused | Esc / Start | Devam → Playing; Ana menü → MainMenu |
| GameOver | Oyuncu canı 0 | Checkpoint / Baştan → Playing; Menü → MainMenu |
| Closing | Çatı kaçış noktası (kapanış filmi) | Film biter ya da Enter → Victory; Esc → Paused |
| Victory | Kapanış filminin sonu | Menü → MainMenu |

Oyun durumundan ayrı olarak bir `AlertLevelManager` dünyanın gerginlik seviyesini tutar: **Sakin → Tetikte → Alarm**. Üç muhafız aynı anda kovalarsa ya da yayın başlarsa Alarm 60 sn sürer. Müzik katmanları ve HUD’daki alarm göstergesi bu seviyeyi dinler.

### Menüler

- **Ana menü:** Başla (ardından zorluk seçimi), Devam (son checkpoint), Ayarlar, Kontroller, Krediler, Çıkış; altta küçük **Demo** düğmesi: oyun kendini baştan sona oynar (`DemoPlayer`), oyuncunun kaydı değişmez. Arka planda akademinin gece görüntüsü ve Lenz’in keman motifi.
- **Ayarlar:** Ana ses, müzik, efekt ve ses (voice) kaydırıcıları; fare hassasiyeti; Y ekseni ters çevirme; kalite ayarı; zorluk. PlayerPrefs ile kaydedilir.
- **Duraklatma:** Devam, Checkpoint’ten başla, Ayarlar, Kontroller, Ana menü.
- **Game over:** “AXIOM HAS FALLEN” başlığı + üç seçenek.
- **Zafer:** Gazete manşeti tarzında istatistik ekranı.

### HUD (ekran alanı)

| Öğe | Konum | Güncellendiği olay |
| --- | --- | --- |
| Can çubuğu (pirinç çerçeve) | Sol alt | `OnHealthChanged` |
| Alet çarkı ve şarjlar | Sağ alt | `OnGadgetSelected`, `OnChargesChanged` |
| Mesmer kullanım sayısı | Sağ alt, alet çarkının üstü | `OnMesmerUsed` |
| Görev metni (daktilo efekti) | Sol üst | `OnObjectiveChanged` |
| Alarm seviyesi | Üst orta | `OnAlertLevelChanged` |
| Gürültü halkası | Oyuncunun ayakları çevresinde, ince | `OnNoiseEmitted` |

### Dünya-uzayı UI (rubriğin istediği world-space öğeler)

- **Şüphe göstergesi:** Her NPC’nin başının üstünde dolan bir göz ikonu; beyazdan sarıya, sonra kırmızıya döner. “?” araştırma, “!” kovalama demektir.
- **Etkileşim istemleri:** “\[E\] Open Door”, basılı tutma için dairesel dolum.
- **Mesmer hedef halkası:** Uygun hedefin çevresinde altın ∴; daha önce emir almış NPC’de gri ve üstü çizili.
- **Baygın işareti:** Baygın muhafızın üstünde küçük “zZ”.

### Görsel stil

Krem rengi kağıt dokusu, pirinç çerçeveler, kırmızı mum mühür detayları. Başlıklarda Cinzel, metinlerde IM Fell English ya da EB Garamond (üçü de Google Fonts’ta OFL lisanslı; README’de kredi verilecek).

## Sanat yönü ve asset üretim hattı

Görsel hedef **stilize gerçekçilik**: gerçek oranlar ve malzemeler, ama sade geometri (low-mid poly), elle boyanmış hissi veren dokular ve güçlü ışık-gölge. Atmosferi detay sayısı değil; ışık, sis ve renk düzenlemesi taşır. Bu yüzden farklı kaynaklardan gelen basit modeller bile tek bir dünya gibi görünür.

**Referans hissi:** Dishonored (gotik-endüstriyel atmosfer ve stilize oranlar), Arcane (boyanmış dokular ve renk), Code Geass (siluet, pelerin, maske, tiyatral pozlar). Bu oyunlardan görsel kopyalanmaz; yalnızca ton referansıdır.

### Renk paleti

| Grup | Renkler (hex) | Kullanım |
| --- | --- | --- |
| Akademi taşı | #8C8273, #B5A88F, #5E564B | Duvarlar, kemerler, zemin |
| Ahşap ve deri | #4A2C1F, #6B3F2A | Raflar, sıralar, kitaplar |
| Pirinç ve altın (akademi, AXIOM) | #B08D57, #D9B76A | Aletler, çerçeveler, ∴, ilerleme ışığı |
| Konkordato | #2B2D31, #5A6068, #9E1B1B | Üniformalar, bayraklar, makineler |
| Gece | #1C2340, #3A4A7A | Ay ışığı, gölgeler |
| Tesla | #6FB7FF, #9B6BFF | Laboratuvar, Volta efekti |
| Alarm | #FF3B2F | Alarm ışıkları, kovalama |

### Şekil dili

- **Akademi:** Sivri kemerler, dikey çizgiler, yumuşak ve sıcak. “Aklın evi.”
- **Konkordato:** Kare, ağır, perçinli, endüstriyel. Akademinin üstüne sonradan çakılmış gibi durur: kum torbaları, kablolar, projektörler, bayraklar.
- **AXIOM:** Üçgen ve keskin. Pelerinin yırtık uçları, maskenin açılı hatları.

### Asset üretim hattı

| Asset türü | Birinci tercih (AI) | Yedek (ücretsiz) | Not |
| --- | --- | --- | --- |
| Konsept ve mood board | Görsel üretim AI’ı ile stil sayfası: karakterler, 3 bölge, prop seti | — | İlk gün yapılır; tüm 3D üretim bu görsellerden beslenir |
| Mimari | ProBuilder modüler parçalar + AI ile üretilen tekrar eden (tileable) dokular | Poly Haven dokuları (CC0) | Mimari AI 3D ile yapılmaz: NavMesh ve çarpışma temiz kalsın |
| Proplar | Meshy, Tripo, Hunyuan3D ya da Rodin ile görselden 3D | Quaternius ve Kenney (CC0), Asset Store ücretsiz paketleri | Blender’da: poligon azaltma, pivot ve ölçek düzeltme (1 birim = 1 m) |
| Karakterler | AI 3D ile T-poz model → Mixamo otomatik rig → Unity Humanoid | Mixamo karakterleri, yeniden renklendirilmiş | Yüz ve eller sorun çıkarabilir; maske ve eldiven bu riski gizler |
| Animasyonlar | Mixamo | — | Idle, walk, run, crouch walk, jump, throw, takedown, hit, stunned, cower, pistol, baton |
| VFX | Unity Particle System / VFX Graph + basit shader | — | Ses dalgası halkası, Volta arkı, Mesmer halkası, toz, kıvılcım, buhar |
| UI | Görsel AI ile kağıt ve pirinç çerçeve dokuları | — | 9-slice uyumlu kesilir |

AI araçlarının ücretsiz sürümlerinde ticari olmayan kullanım ve kredi şartları farklıdır; her araç için kullanım şartına bakılıp README’deki kredi listesine yazılacak. Rubrik üçüncü taraf art’a izin veriyor ama hazır oyun şablonlarına ve kitlerine izin vermiyor.

### Tutarlılık için sabit komut eki

Her 3D ve görsel üretim komutunun sonuna aynı ek konur:

```
stylized realistic, Victorian gothic academy, 1940s dieselpunk, hand-painted PBR textures, muted warm palette with brass accents, low-to-mid poly, game-ready, clean topology, single object, centered, neutral studio lighting, plain background
```

### Öncelikli asset listesi

| Öncelik | Asset | Bölge | Komut ipucu |
| --- | --- | --- | --- |
| 1 | AXIOM (Lucian, maskeli) | Hepsi | young man in black high-collar cape, white porcelain mask with golden ∴ symbol on forehead, dark navy academy uniform underneath, T-pose |
| 1 | Konkordato muhafızı | Hepsi | 1940s fictional soldier, grey wool uniform, steel helmet, red armband with three-gear emblem, baton on belt, T-pose |
| 1 | Öğrenci (2 renk varyasyonu) | 1, 3 | Victorian academy student, navy blazer, satchel, T-pose |
| 1 | Ders sırası, kürsü, kara tahta | 1 | wooden lecture desk with brass fittings |
| 1 | Kitap rafı, okuma masası, yeşil masa lambası | 3 | tall gothic bookshelf filled with old books |
| 1 | Kum torbası, projektör, telsiz | 2 | 1940s military searchlight on tripod |
| 2 | Tesla bobini, kondansatör, sigorta kutusu | 4 | Victorian tesla coil with brass rings and glass insulators |
| 2 | Akustik Rezonatör, Volta Tuzağı, Mesmer Lensi | Elde | brass tuning-fork grenade device / copper coil floor trap / monocle lens with golden rings |
| 2 | Prof. Lenz | 1 | elderly physicist, wild white hair, moustache, worn tweed jacket, round glasses, T-pose |
| 2 | Albay Kessler | 1 | tall officer in long black leather coat, red armband, monocle, T-pose |
| 2 | Propaganda afişleri (fiktüf) | Hepsi | 1940s propaganda poster, fictional Iron Concordat, three gears and a sword emblem |
| 3 | Saat kadranı, çan, yayın konsolu | 5 | giant gothic clock face from inside, backlit |
| 3 | Mekanik av köpeği | 4 | quadruped brass-and-steel automaton hound, steam vents |

### Post-processing (URP Volume)

ACES tonemapping, gölgelerde hafif çelik mavisi ve aydınlık alanlarda sıcak sepya renk düzenlemesi, yalnızca lambalarda bloom, hafif vignette, düşük film grain ve SSAO. Alan derinliği (DoF) yalnızca menü ve diyaloglarda kullanılır. Rubriğin “özenle kullanılmış post-processing” ifadesi için efektler abartılmaz.

### Performans bütçesi

Prop başına 300–3.000 üçgen, karakter başına 8.000–15.000 üçgen, ekranda toplam 1,5 milyon üçgenden az. Dokular en fazla 2048 px, çoğu prop için 1024 px.

## Ses tasarımı

Müzik alarm seviyesine göre katman ekleyerek gerilimi yükseltir; NPC ve ortam sesleri 3D uzamsal sestir. Tüm sesler bir AudioMixer üzerinden geçer ve menüden ayarlanır.

### Müzik

| Katman | Ne zaman | İçerik |
| --- | --- | --- |
| Ana motif | Ana menü, prolog, epilog | Lenz’in solo keman melodisi |
| Sakin | Alarm seviyesi Sakin | Alçak yaylılar ve piyano, motifin yavaş hali |
| Tetikte | Bir muhafız şüphelendiğinde ya da araştırdığında | Sakin katmanına perküsyon ve pizzicato eklenir |
| Alarm | Kovalama ve final kaçışı | Pirinç üflemeliler ve askerî trampet |

Katmanlar aynı tempoda ve tonda hazırlanır; ses seviyeleri arasında yumuşak geçiş yapılır.

### Efektler

- **Oyuncu:** Zemine göre ayak sesleri (taş, ahşap, metal), pelerin hışırtısı, takedown, hasar alma.
- **Aletler:** Rezonatör çınlaması, Volta arkı ve patlaması, Mesmer’in cam gibi rezonans sesi.
- **NPC’ler (3D):** Muhafız replikleri (“Who’s there?”, “Must have been a rat.”, “Intruder sighted!”), telsiz cızırtısı, öğrenci çığlığı, cop ve tabanca, sersemleme inlemesi.
- **Ortam (3D):** Avluda rüzgar ve uzaktan bombardıman (savaş atmosferi), kütüphanede saat tik takları ve sayfa hışırtıları, laboratuvarda Tesla bobinlerinin vızıltısı, kulede dev çan.
- **Anonslar:** Kessler’in hoparlörden gelen yankılı anonsları: avluya çıkınca, kütüphaneye girince, kondansatör patlayınca ve yayından sonra (`LoudspeakerAnnouncer`).
- **Seslendirme (İngilizce ve Almanca):** Film, ders, toplantı ve Lenz’in notları konuşur (`LineVoice`, `VoiceLibrary`). Sesler yapaydır: Lenz ve Kessler Pocket TTS, Lucian ve Clara Kokoro (Almancada Piper Thorsten ve Kerstin), muhafızlar ve profesörler Piper. Biri konuşurken müzik kısılır. Ses, seçilen dili izler.

### Teknik

- AudioMixer grupları: Master, Music, SFX, Voice. Parametreler dışarı açılır ve ayarlar menüsündeki kaydırıcılara bağlanır.
- NPC ve ortam kaynaklarında `spatialBlend = 1`, logaritmik azalma, kaynak türüne göre min/max mesafe.
- Oyun içi ses olayları (ayak sesi, rezonatör) hem ses çalar hem de NPC’lerin duyma sistemine aynı olayı gönderir. Oyuncunun duyduğu ile muhafızın duyduğu hep aynıdır.

### Kaynaklar

Freesound (her dosyanın lisansı ayrı kontrol edilir: CC0 ya da CC-BY), Pixabay ses kütüphanesi, AI müzik ve ses üretim araçları (kullanım şartları kontrol edilerek). Tüm kaynaklar README kredilerine yazılır.

## Teknik mimari ve Claude Code kuralları

Kod küçük, tek amacı olan bileşenlerden oluşur; veriler ScriptableObject’lerde durur, sistemler birbirleriyle olaylar ve arayüzler üzerinden konuşur. En önemli kural şudur: **sahnedeki her şey editörde görünür, çalışma anında koddan sahne kurulmaz.**

### Altın kurallar (Claude Code oturumunda her zaman geçerli)

1. **Tüm GameObject’ler editörde sahneye yerleştirilir.** NPC’ler, devriye noktaları, kapılar, ışıklar, UI, toplanabilirler, checkpoint’ler `.unity` dosyasında kayıtlıdır ve Play’e basmadan görünür. Seviye, NPC ya da UI kurmak için runtime’da `Instantiate` kullanılmaz.
2. **Geçici nesneler için de aynı kural:** VFX, ses kaynakları ve rezonatör kopyaları sahnede hazır duran, pasif (disabled) bir obje havuzundan alınır. Fırlatılan rezonatör, oyuncunun elinde zaten duran nesnenin kendisidir.
3. **Claude Code sahne kurmak istediğinde** ya kullanıcıya hangi objeyi nereye koyacağını adım adım yazar, ya da yalnızca edit modunda çalışan bir Editor aracı (`MenuItem`) yazar. Bu araç objeleri sahneye yerleştirir ve sonuç sahne dosyasına kaydedilir. Unity için bir MCP köprüsü kurulursa objeler editöre doğrudan da eklenebilir; kurmadan önce güncel durumu kontrol edilmeli.
4. **Referanslar Inspector’dan bağlanır** (`[SerializeField] private`). `Update` içinde ya da sık çağrılan yerlerde `GameObject.Find`, `FindObjectOfType`, `GetComponent` kullanılmaz.
5. **Bir script tek bir iş yapar.** 250 satırı geçen script bölünür. “Manager” adı her şeyi yapan sınıflara değil, tek sistemin koordinatörüne verilir.
6. **Ayarlanabilir tüm değerler ScriptableObject’lerdedir:** `GuardProfile`, `CivilianProfile`, `GadgetData`, `PlayerMovementSettings`, `NoiseSettings`.
7. **Sistemler arası iletişim:** ScriptableObject olay kanalları ya da C# event’leri; arayüzler `IInteractable`, `IDamageable`, `IStunnable`, `ICommandable`, `INoiseListener`.
8. **Giriş yalnızca yeni Input System ile:** bir Input Actions asset’i, `Player` ve `UI` action map’leri.
9. **AI kodu öğrencinin anlatacağı kadar sade:** her durum `Enter / Tick / Exit` metodları olan ayrı bir sınıftır, geçişler tek bir yerde okunabilir. Her durum sınıfının başında ne yaptığını anlatan kısa bir yorum bulunur.
10. **Console temiz:** Build’de hata ya da uyarı kalmaz.
11. **Git:** Unity `.gitignore`, büyük dosyalar (fbx, png, wav) için Git LFS, her özellik için anlamlı bir commit (`feat(ai): add guard investigate state`).

### Paketler

URP, Input System, Cinemachine 3, AI Navigation, ProBuilder, TextMeshPro / uGUI, Timeline (açılış filmi ve prolog için), Visual Effect Graph (opsiyonel).

### Sahneler

- `MainMenu.unity`: ana menü, ayarlar, krediler.
- `Academy.unity`: prolog dahil beş bölgenin tamamı, tüm NPC’ler, UI canvas’ları ve yöneticiler.

### Klasör yapısı

```
Assets/_Project/
  Art/        Models, Materials, Textures, Animations, VFX, UI
  Audio/      Music, SFX, Mixer
  Data/       Guards, Civilians, Gadgets, Player, Events
  Prefabs/    Characters, Gadgets, Environment, Interactables, UI
  Scenes/     MainMenu, Academy
  Scripts/
    Core/         GameStateManager, AlertLevelManager, ObjectiveManager, CheckpointManager, Events
    Player/       Motor, Input, Stealth, Health, Interactor, Takedown, Animation
    Gadgets/      GadgetBelt, AcousticResonator, VoltaTrap, MesmerLens, ThrowTrajectory
    AI/
      Common/     NPCBrain, IState, VisionSensor, HearingSensor, SuspicionMeter,
                  AlertBroadcaster, NavAgentAnimator, StuckDetector, PatrolRoute
      Guard/      GuardPatrol, GuardSuspicious, GuardInvestigate, GuardChase,
                  GuardAttack, GuardSearch, GuardStunned, GuardCommanded, GuardCombat,
                  GuardPost, GuardListen, LookAround, GuardSquad, GuardIdlePose
      Civilian/   CivilianRoutine, CivilianNotice, CivilianFlee, CivilianReport,
                  CivilianCower, CivilianCalm, CivilianShelter, CivilianRetreat
    World/        Door, FuseBox, LightZone, Pickup, ObjectiveItem, BroadcastConsole, Checkpoint
    UI/           HUD views, SuspicionIndicator, InteractionPrompt, menus
    Audio/        AudioSettings, MusicLayerController, BarkPlayer, FootstepAudio
  Editor/     Sahne kurulum araçları (yalnızca edit modu)
```

### Performans hedefi

Orta seviye bir dizüstü bilgisayarda 1080p’de 60 FPS. Baked ışık, occlusion culling, SRP Batcher, büyük proplarda LOD, aynı anda en fazla 12 aktif NPC. Profiler ile iki kez kontrol edilir: demo öncesinde ve teslimden önce. Ekran görüntüsü README’ye eklenir.

### Claude Code oturumuna ilk mesaj (öneri)

```
Unity 6.3 LTS, URP, 3D third-person stealth game "AXIOM". GDD is attached.
Non-negotiable rules:
1) Every GameObject (NPCs, waypoints, doors, lights, UI, pickups) must exist in the scene in edit mode.
   Never build the level, NPCs or UI with Instantiate at runtime. Use pre-placed pools for temporary objects.
   If scene setup is needed, either give me step-by-step editor instructions or write an Editor-only MenuItem tool.
2) Small single-purpose MonoBehaviours, tunable values in ScriptableObjects, communication via events/interfaces.
3) No Find/FindObjectOfType/GetComponent in Update. Serialized references only.
4) New Input System only. Cinemachine 3 for camera. AI Navigation (NavMeshSurface) for NPCs.
5) AI is a readable state machine: one class per state with Enter/Tick/Exit and a comment explaining it.
   I must be able to explain every line in my demo, so explain each script after writing it.
Start with: project setup, folder structure, player controller + camera.
```

## Rubrik eşleştirme

Her rubrik kriterinin “Excellent” seviyesi oyunda somut bir özellikle karşılanır; toplam hedef 100 puan. Son sütun, özelliğin gameplay videosunda ve demoda gösterileceği andır. Rubrik, videoda ya da demoda görünmeyen bir özelliği notlamadığı için bu sütun da önemli. Bu tablo README’deki özellik listesinin de temelidir.

| Kriter | Puan | AXIOM’da nasıl karşılanıyor | Videoda / demoda gösterilecek an |
| --- | --- | --- | --- |
| NPC and enemy AI | 25 | 2 NavMesh NPC türü (muhafız 11 durum, sivil 8 durum); görüş konisi + 3 noktalı LOS Raycast + duyma + telsizle ve ihbarla uyarma; `NavAgentAnimator`; `StuckDetector`; tüm değerler `GuardProfile` / `CivilianProfile` SO’larında | Kütüphane: rezonatör → araştırma, öğrenci → ihbar, kovalama → telsizle iki muhafız daha gelir, kaybedince arama. Gizmos ile görüş konisi açık |
| Player control and camera | 15 | CharacterController + Input System; yürüme, koşma, çömelme, zıplama, 45° eğim; Cinemachine 3 omuz kamerası ve çarpışma çözümü | Dar koridorda duvara sırtını verip kamerayı çevirmek; merdiven ve rampa |
| Core loop and game state | 10 | `GameStateManager`; ana menü, duraklatma, game over, restart, checkpoint, zafer; net kazanma/kaybetme | Yakalanıp ölmek → game over → checkpoint’ten devam; final yayını → zafer ekranı |
| Level and environment design | 10 | Modüler gotik kit ile 5 ayrı bölge ve ana blok; üç renkli ışık dili; tek parça bake edilmiş NavMesh | Kamera turu: avludan kuleye; NavMesh görselleştirmesi açık bir kare |
| 3D physics and interaction | 8 | Rigidbody rezonatör ve şişeler, trigger tuzak ve toplanabilirler, katmanlar, etkileşim Raycast’i; 5 etkileşimli nesne türü | Rezonatör fırlatma yayı, kapı, sigorta kutusu ile karartma |
| UI and HUD | 7 | Olay tabanlı HUD; world-space şüphe göstergesi, etkileşim istemleri, Mesmer halkası; okunaklı Viktoryen menüler; gamepad navigasyonu | Şüphe göstergesinin beyaz → sarı → kırmızı dolması |
| Animation and visual feedback | 8 | Humanoid karakterler (Quaternius gövde ve animasyonları, projenin kendi kıyafetleri), Animator blend tree (idle / walk / run, çömelme için ikinci blend tree); aksiyon durumları (fırlatma, takedown, sersemleme, siper alma); VFX ve kamera sarsıntısı; ölçülü post-processing | Takedown animasyonu, Volta arkı, muhafızın koşmaya geçerken animasyonu hızla eşleşmesi |
| Audio | 5 | Katmanlı müzik; 3D NPC ve ortam sesleri; Mixer ve ses ayarları | Muhafız kovalarken müziğin alarm katmanına geçmesi; ayarlardan ses kısılması |
| Code architecture | 7 | Tek amacı olan bileşenler, SO verileri, olay kanalları ve arayüzler, anlamlı commit geçmişi | Demoda bir durum sınıfını ve `GuardProfile` SO’sunu açıp anlatmak |
| Build, stability and performance | 5 | Windows standalone build, temiz Console, Profiler ile 60 FPS | Build’in açılışı; README’deki Profiler ekran görüntüsü |
| **Toplam** | **100** |  |  |

## Zaman planı

Plan iki aşamalı. 21 Aralık’taki hoca görüşmesine kadar en çok puan getiren kısım (oyuncu, kamera, muhafız AI) gri kutu bir seviyede oynanabilir hale gelir. Kalan bir hafta içerik, sanat ve cilaya ayrılır.

| İş | Tarih (Aralık 2026) |
| --- | --- |
| Kurulum + gri kutu seviye | 18–19 |
| Oyuncu + kamera | 18–19 |
| Muhafız AI + algı | 19–20 |
| **Hoca demosu** | **21** |
| AI asset üretimi | 19–25 |
| Aletler + etkileşim | 22–23 |
| Sivil AI + uyarı sistemi | 22–24 |
| Laboratuvar + Kule bölgeleri | 23–25 |
| UI, ses, VFX | 24–26 |
| Cila, build, Profiler | 26–27 |
| Video + README | 27–28 |
| **Teslim** | **28** |

Kesik çizgiden önceki her iş demo için şart. Sonraki işlerde gecikme olursa öncelik tablosundaki sıraya göre kesilir.

### 21 Aralık demosunda çalışacak dilim

- Amfi ve Avlu gri kutu olarak kurulmuş, NavMesh bake edilmiş
- Oyuncu: yürüme, koşma, çömelme, zıplama; çarpışma çözümlü Cinemachine kamera
- Muhafızın 6 ana durumu, görüş konisi + LOS Raycast + duyma, şüphe göstergesi (Sersemleme ve Emir altında demodan sonra)
- Akustik Rezonatör
- Ana menü, duraklatma, game over, restart
- Mixamo karakterleri, ilk AI asset denemeleri, ilk build

Görüşmenin amacı hocadan özellikle AI derinliği ve kapsam hakkında geri bildirim almak.

## Kapsam, riskler ve kesilecekler

Rubriğe göre küçük ama eksiksiz bir oyun, büyük ama yarım bir oyundan yüksek not alır. Bu yüzden her özelliğin bir önceliği var ve süre sıkışırsa en alttan başlayarak kesilir.

### Öncelikler

| Öncelik | Özellikler |
| --- | --- |
| **Olmazsa olmaz** (demo + teslim) | Oyuncu ve kamera, muhafız AI’ının 10 durumu ve tüm algı sistemleri, sivil AI, Akustik Rezonatör, takedown, 4 bölge (Amfi, Avlu, Kütüphane, Kule), menüler ve oyun durumu, HUD ve şüphe göstergesi, temel ses, build |
| **Olmalı** | Volta Tuzağı, Mesmer Lensi, Laboratuvar Kanadı ve sigorta kutusu, katmanlı müzik, AI ile üretilmiş karakter modelleri, prolog sahnesi |
| **Olsa iyi olur** | Mekanik av köpeği, duman şişesi, zafer ekranı unvanları, epilog, sesli replikler |
| **Bu projede yok** | Mekanik yürüteç boss’u, birden fazla seviye, kayıt dosyası sistemi (checkpoint yeterli), diyalog seçimleri |

Mesmer Lensi “olmalı” grubunda ama oyunun kimliğini taşıdığı için ilk kesilecek şey değildir. Gerekirse yalnızca *Şurada ara* emriyle sadeleştirilir.

### Riskler

| Risk | Etki | Önlem |
| --- | --- | --- |
| AI ile üretilen modeller birbirine benzemez | Dağınık görünüm | Aynı stil sayfası ve sabit komut eki; ortak renk düzenlemesi; tutmayan modeli CC0 alternatifiyle değiştirmek |
| AI karakter modelleri Mixamo’da düzgün rig’lenmez | Animasyon puanı düşer | Demoya kadar Mixamo’nun kendi karakterleriyle ilerlemek, AI modelleri sonra değiştirmek |
| NPC’ler kapılarda ya da merdivenlerde takılır | “NPCs never get stuck” maddesi kaybedilir | `StuckDetector`, NavMesh görselleştirmesiyle her bölgeyi test etmek, dar geçitlerden kaçınmak |
| AI’ın ürettiği kod demoda anlatılamaz | O özellik “Missing” sayılır | Her günün sonunda yazılan kodu okuyup kendi cümleleriyle not almak; AI durum sınıflarını sade tutmak |
| Build’de editörde olmayan hatalar çıkar | Build puanı 0’a düşer | 21 Aralık’tan itibaren iki günde bir build almak |
| Süre yetmez | Yarım özellikler | Öncelik tablosuna uymak; 25 Aralık’tan sonra yeni özellik eklememek |
| Esin kaynaklarından kopya izlenimi | “Clearly designed rather than copied” maddesi | Code Geass’tan isim, sembol ya da görsel almamak; tüm isimler ve semboller özgün |

## Teslim kontrol listesi

Rubrik beş teslim kalemi istiyor; eksik olan kalem puan kaybettirir, build yoksa “Build, stability and performance” 0 alır.

### Teslim kalemleri

- [ ] Git deposu: Unity 6.3 LTS projesi, Unity `.gitignore`, Git LFS, anlamlı commit geçmişi
- [ ] Windows standalone build (Console’da hata yok)
- [ ] 2–3 dakikalık gameplay videosu; rubrik eşleştirme tablosundaki her “gösterilecek an” videoda var
- [ ] README: kontroller, seçilen track (3D), rubriğe eşlenmiş özellik listesi, tüm üçüncü taraf asset ve AI araç kredileri, Profiler ekran görüntüsü
- [ ] Canlı demo için hazırlık (aşağıda)

### Demo hazırlığı

- [ ] Muhafız durum makinesini diyagram üzerinden 1 dakikada anlatabiliyorum
- [ ] `VisionSensor`’ın mesafe → açı → Raycast sırasını anlatabiliyorum
- [ ] Duyma sisteminde NavMesh yol uzunluğunun neden kullanıldığını anlatabiliyorum
- [ ] Bir değeri (örneğin görüş açısı) Inspector’dan canlı değiştirip etkisini gösterebiliyorum
- [ ] HUD’ın neden olay tabanlı olduğunu anlatabiliyorum
- [ ] Gizmos ile görüş konisi ve ses yarıçapları açılabiliyor

### Açık sorular

- [ ] Teslim tarihi ve geç teslim politikası (rubrikte henüz duyurulmamış); bu plan 28 Aralık varsayıyor
- [ ] Hocayla ara görüşme günü; bu plan 21 Aralık varsayıyor
- [ ] Hoca Windows build’i mi macOS build’i mi tercih ediyor?
