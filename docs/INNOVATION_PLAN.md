# AXIOM — Innovation Cycle (I) ve Perfection Cycle (P) planı

Tarih: 22 Aralık 2026. Teslim: 28 Aralık 2026.
Yeri: `REDESIGN_PLAN.md` R1–R5 bitti → **bu plan (I1–I12, P1–P4)** → R6 (dondurma, build, README, video) → teslim.

Bu belge, istenen geliştirmelerin sırasını ve her birinin ayrıntısını tutar. Bulgular **kod okunarak** çıkarıldı;
I1–I6 dışındakiler oyunda henüz tek tek denenmedi. Her madde, Play'de doğrulanınca bitmiş sayılır.

---

## 1. Liste

Boy: **S** küçük, **M** orta, **L** büyük. İşaret: **[Z]** zorunlu, **[O]** zaman kalırsa.

### Innovation Cycle

| # | Konu | Boy | Ana rubrik maddesi |
| --- | --- | --- | --- |
| **I1** [Z] ✔ | Baştan sona ilk tam oynanış ve bulunan hataların düzeltilmesi | M | Core loop, Stability |
| **I2** [Z] ✔ | Muhafız algısı: yeni görüş formülü, yakın çevre, ışık | M | NPC AI (25) |
| **I3** [Z] ✔ | Muhafız davranışı: nöbet yerleri, anlamlı bakış, toplantı salonu, tepki | L | NPC AI (25) |
| **I4** [Z] ✔ | Görünen silahlar ve inandırıcı çatışma | L | Animation (8), NPC AI |
| **I5** [Z] ✔ | Bayıltma ve aletler: Rezonatör, Volta, Mesmer | L | 3D physics (8), Animation |
| **I6** [Z] ✔ | Sivil mantığı: ihbar, kaçış, panik, çevreye tepki | M | NPC AI (25) |
| **I7** [Z] ✔ | Zorluk seviyeleri: Easy / Normal / Hard + denge | M | Core loop (10) |
| **I8** [Z] ✔ | Dil altyapısı: bütün metinler tek tabloda | M | Code architecture (7), UI |
| **I9** [Z] ✔ | Arayüz: ana menü, butonlar, HUD, yazı tipleri | L | UI and HUD (7) |
| **I10** [Z] ✔ | Kara tahta ve avlu bayrakları | S | Level design (10) |
| **I11** [Z] ✔ | Açılış sinematiği → amfideki sıra | L | Animation, Level design |
| **I12** [Z] ✔ | Almanca metinler | S | UI and HUD |

### Perfection Cycle

| # | Konu | Boy |
| --- | --- | --- |
| **P1** [Z] ✔ | İngilizce seslendirme (3 model) | M |
| **P2** [O] ✔ | Almanca seslendirme | M |
| **P3** [O] ✔ | Bayılan muhafızı sürükleyip saklama | M |
| **P4** [O] | Kalan süsler: gaz maskesi, kütüphaneci, dekan, zeplin, kamyon | M |
| **P5** [Z] ✔ | Kapanış sahnesi: şehrin üstünde manifesto, ardından zafer ekranı | M |

### Neden bu sıra?

1. **Önce tam oynanış (I1).** Oyun hiç baştan sona oynanmadı. İlerlemeyi durduran bir hata varsa en önce o bilinmeli.
2. **Sonra yapay zekâ (I2–I6).** En çok puan burada (25) ve zorluk ayarı bu değerlerin üstüne kurulur.
3. **Zorluk (I7) mekanikler oturunca.** Daha önce ayarlanırsa her değişiklikte yeniden ayarlanması gerekir.
4. **Dil altyapısı (I8) arayüzden önce.** Yoksa her menü ve HUD yazısı iki kez elden geçer.
5. **Sinematik (I11) silah, arayüz ve bayraklardan sonra.** Çekimlerde bunların son hâli görünür.
6. **Seslendirme en sonda (P1, P2).** Metin değişirse kaydın yeniden üretilmesi gerekir.

---

## 2. Kısa cevaplar

| Soru | Cevap |
| --- | --- |
| Aletler gerçekten işe yarıyor mu? | Üçü de kodda çalışıyor. Ama Rezonatör sonrası arama hatalı, Volta şarjı oyunda bulunamıyor, Mesmer sivillere işlemiyor (I5). |
| Tasarımları iyi mi? | Rezonatör ve Volta hâlâ basit kutu ve silindirlerden oluşuyor. Blender modeli yapılacak (I5). |
| Muhafız önümüzden geçerken neden fark etmiyor? | Karanlıkta görüş 7 m'de **birden** sıfıra iniyor. Ayrıca yakındaki kişiyi hissetme yok; görüş konisi dışında 1 m'de bile olsan görmüyor (I2). |
| Neden duvara yürüyorlar? | İki noktalı rotalarda durak duvar dibinde ve muhafız geldiği yöne, yani duvara bakıyor. Aramada da merkez nokta hatalı olabiliyor (I1, I3). |
| Ellerinde bir şey yokken nasıl hasar veriyorlar? | Hasar yalnızca hesapla veriliyor. Saldırı animasyonu, elde silah ve namlu ateşi yok (I4). |
| UI 2D, Blender 3D; sorun olur mu? | **Olmaz.** Blender'da pirinç çerçeve, mühür, ikon ve levhalar modellenip saydam arka planlı PNG olarak render edilir. Unity bunları 2D sprite olarak kullanır. Işık ve malzeme aynı olduğu için hazır paketlerden daha uyumlu olur (I9). |
| Bölümler tam mı? | Beş bölge ve 19 hedef kurulu, yollar otomatik denetimden geçiyor. Ama elle tam oynanış **yapılmadı**; bunu I1 gösterecek. |

---

## 3. Innovation Cycle ayrıntıları

### I1 — Baştan sona ilk tam oynanış

**Koddan bulunan, önce düzeltilecek hatalar**

| Bulgu | Yer | Etki |
| --- | --- | --- |
| Arama, "oyuncunun son görüldüğü yer" etrafında yapılıyor. Muhafız oyuncuyu **hiç görmediyse** bu değer (0, 0, 0) kalıyor. | `GuardSearchState`, `GuardPerception` | Sese ya da telsize giden muhafız sonra haritanın başlangıç noktasına yönelir ya da boş yere bekler. "Boş yürüyor" şikâyetinin güçlü adayı. |
| Arama noktası, duvarın öbür tarafındaki odada seçilebiliyor. | `GuardSearchState.RandomPointNear` | Muhafız ilgisiz bir odaya dolanır. |
| Hocalar 15 m içinde siniyor ama 6 m'den uzakta sinmeyi bırakıyor. Eşikler ters. | `CivilianProfile_Professor` | 6–15 m arasında sinme bir karede bitiyor, hoca hemen kaçıyor. |
| Çömelme hızı 1,4 m/s, devriye hızı 1,6 m/s. | `PlayerMovementSettings`, `GuardProfile` | Çömelen oyuncu yürüyen muhafıza arkadan **yetişemez**; yürürse 3 m'den duyulur. Bayıltma yalnızca muhafız durunca mümkün. |

**Yapılacaklar**

- Yukarıdakiler düzeltilir. Aramanın merkezi son ilgi noktası olur (ses, telsiz ya da görülen yer). Noktalar yalnızca
  kısa yürüyüş yoluyla ulaşılabilen yerlerden seçilir. Çömelme hızı ~2,0 m/s olur.
- Oyun prologdan zafere kadar **debug menüsü kullanılmadan** oynanır; her bölge için not tutulur.
- Bulunan her sorun bu maddeye yazılır: ilerlemeyi durduranlar hemen, diğerleri ilgili I maddesinde düzeltilir.

**Bitti sayılır:** Ana menüden zafer ekranına kesintisiz bir tur; 7 checkpoint'ten dönüş çalışıyor; Console temiz.
**Sen:** En az bir turu kendin oyna. Benim göremeyeceğim his sorunlarını en iyi sen fark edersin.

**Sonuç (22 Aralık): bitti.** Oyunu insan değil, sanal gamepad kullanan bir test pilotu oynadı (`AXIOM/Debug/Autoplay`).
Pilot haritayı bilir, prologu atlar ve panik yapmaz; süreler bir oyuncunun süresi değildir.

| Test | Sonuç |
| --- | --- |
| Ana menü → Start → zafer, tek seferde | 261 sn, 0 ölüm, 80 hasar, istisna ve hata yok |
| 7 checkpoint'te ölüp dönme, kulede ana menüden Continue | 7 / 7, doğma noktasına en çok 1,5 m |
| Yedi kapıdan geçiş (`Check Paths Through Doors`) | 7 / 7 (öncesinde servis kapısı kapalıydı) |
| Arama, hoca sinmesi, sahne içinde duraklatma (`Check NPC Behaviour`) | 10 / 10 |

Oynarken bulunup düzeltilenler (yukarıdaki dört bulguya ek):

- Kondansatör salonundaki tezgâh servis kapısının önünü kapatıyordu; görevin istediği yol yürünemiyordu.
- Kule ve kütüphane checkpoint kutuları dardı; merdivene yandan giden oyuncu kaydı kaçırıyordu.
- Prolog ya da maske anında duraklatıp devam etmek kontrolü erken geri veriyordu.
- Prolog sırasında sahneden çıkmak Console'a hata yazıyordu.

Durdurmayan bulgular, düzeltileceği madde:

- **I3:** Temiz turda servis yolu muhafızı kütüphane görevi sırasında pilotun karşısına çıktı; nedeni (telsiz?) incelenmedi.
- **I7:** Arşivci oyunun en zor yeri; koşarak oynayan pilot kütüphaneyi geçemedi.
- **P4 ✔ (28 Aralık):** Merdiven rampalarının yan kenarına sürtünen oyuncu ~2 sn takılıyor (kütüphane batı, kule alt merdivenleri). Kenar artık dik yamaç sayılmıyor; `Check Stair Edges` ile denetlenir.
- **P4:** AXIOM'un lacivert bedeni uyluklarda pantolondan taşıyor.
- **I9:** Zafer sayfasında damganın altındaki açıklama yazısı damgayla üst üste biniyordu (24 Aralık'ta düzeltildi).

### I2 — Muhafız algısı

**Bugünkü durum.** Görüş üç adım: mesafe (14 m, karanlıkta 7 m) → 110° koni → baş, göğüs ve ayağa üç ışın.
Mantık doğru ama sınırlar keskin: 6,9 m'de görülen oyuncu 7,1 m'de tamamen görünmez.

**Yeni model.** Üç adım kalır, keskin sınırların yerini çarpanlar alır:

```
şüphe hızı = k · G · A · I · H · D(d)

G = görünen nokta sayısı / 3                 (duvar ve siper)
A = açı:   ortada 1,0 · koni kenarında 0,6 · yan görüş (95°'ye kadar, 8 m) 0,3
I = ışık:  aydınlıkta 1,0 · karanlıkta 0,35 · ışık kenarında yumuşak geçiş
H = hareket: duran 0,3 · çömelerek 0,5 · yürürken 1,0 · koşarken 1,4
D = mesafe: 1 − (d / menzil)²                (menzil 16 m; kenarda yumuşakça sıfır)
```

Ek olarak **yakın çevre**: 1,8 m içinde önden ve yandan (110°'ye kadar) hissedilir. Arkadaki bayıltma alanı bunun
dışındadır, yani arkadan yaklaşmak hâlâ güvenlidir.

Başlangıç değerleriyle (k = 0,9) hesaplanan süreler, saniye olarak **şüphelenme / kovalama**:

| Durum | Bugün | Yeni |
| --- | --- | --- |
| Aydınlıkta yürüyor, 3 m | 0,3 / 1,1 | 0,3 / 1,2 |
| Aydınlıkta yürüyor, 10 m | 0,7 / 2,2 | 0,5 / 1,8 |
| Karanlıkta yürüyor, 5 m | 0,7 / 2,2 | 1,1 / 3,5 |
| Karanlıkta yürüyor, 8 m | **hiç** | 1,3 / 4,2 |
| Karanlıkta koşuyor, 10 m | **hiç** | 1,1 / 3,7 |
| Karanlıkta çömelmiş ilerliyor, 8 m | **hiç** | 2,5 / 8,5 |
| Karanlıkta çömelmiş duruyor, 8 m | **hiç** | 4,2 / 14,1 |
| Aydınlıkta yandan geçiyor (70°), 4 m | **hiç** | 1,2 / 4,0 |

Sonuç: Önünden yürüyerek geçmek artık fark edilir. Gölgede çömelip beklemek hâlâ işe yarar.

**Diğer işler**

- Fener taşıyan muhafız önünü gerçekten aydınlatır: ışık alanı taşınan fenere bağlanır.
- Çarpanlar `PerceptionProfile` içinde kalır; formül tek metotta durur (demoda anlatılacak yer).
- Koni gizmosu ortadaki, kenardaki ve yan görüş alanını ayrı renkte gösterir.

**Bitti sayılır:** Tablodaki sekiz durum Play'de log ile ölçülür; sonuçlar hesaba yakın çıkar.

**Sonuç (22 Aralık): bitti.** `AXIOM/Debug/Measure Vision Table` ile ölçülen süreler (şüphelenme / kovalama, saniye):

| Durum | Hesap | Ölçüm |
| --- | --- | --- |
| Aydınlıkta yürüyor, 3 m | 0,3 / 1,2 | 0,4 / 1,2 |
| Aydınlıkta yürüyor, 10 m | 0,5 / 1,8 | 0,5 / 1,8 |
| Karanlıkta yürüyor, 5 m | 1,1 / 3,5 | 1,1 / 3,5 |
| Karanlıkta yürüyor, 8 m | 1,3 / 4,2 | 1,3 / 4,3 |
| Karanlıkta koşuyor, 10 m | 1,1 / 3,7 | 1,1 / 3,7 |
| Karanlıkta çömelmiş ilerliyor, 8 m | 2,5 / 8,5 | 2,6 / 8,5 |
| Karanlıkta çömelmiş duruyor, 8 m | 4,2 / 14,1 | 4,3 / 14,2 |
| Aydınlıkta yandan geçiyor (70°), 4 m | 1,2 / 4,0 | 1,2 / 4,0 |

- Plandan tek fark: ayakta kıpırdamadan duran oyuncu 0,3 değil **0,6** sayılır; 0,3 yalnızca çömelip durana.
- Fenerli muhafızın önü aydınlık sayılır; muhafız düşünce söner. Yanında 1,4 m'de hisseder, arkasında 1,2 m'de görmez.
- Test pilotu ana menüden zafere yine ölmeden vardı (248 sn, 110 hasar; I1'de 261 sn, 80 hasar).
- Siviller aynı formülü kullanır (dolma hızı öğrencide 1,6, hocada 0,88); onların süreleri tek tek ölçülmedi.

### I3 — Muhafız davranışı ve nöbet yerleri

**Bugünkü durum.** 15 muhafızın 15'i de sürekli rota yürüyor. Durakta gövdeyi sağa sola 70° çeviriyor ama merkez
yönü geldiği yön olduğu için çoğu zaman duvara bakıyor. Toplantı subayı salonun içinde iki nokta arasında geziyor.

**Yapılacaklar**

1. **Bakış yönü:** Rota noktasına "nereye baksın" alanı eklenir (kapı, pencere, koridor). Muhafız duvara değil ona bakar.
2. **Üç görev tipi:** *Devriye* (rota), *Nöbet* (sabit durur, arada bakınır), *Eşlik* (birinin yanında bekler).
   Nöbet zaten destekleniyor (rotası olmayan muhafız yerinde kalır); bakınma ve duruş animasyonu eklenir.
3. **Yeni dağılım (toplam yine 15):**

   | Yer | Bugün | Yeni |
   | --- | --- | --- |
   | Toplantı salonu | subay içeride geziyor | **subay hocaların yanında ayakta bekler (Eşlik)** |
   | Doğu koridoru | 1 devriye | 1 devriye; salon kapısının önünde durup dinler |
   | Büyük koridor | 1 fenerli devriye | aynı, pencerelere bakar |
   | Avlu | 3 devriye | 2 devriye + kapı vinci yanında 1 nöbet |
   | Kütüphane | 2 devriye | arşivci nöbet ve kısa rota; diğeri devriye |
   | Laboratuvar | 3 devriye | 2 devriye + kondansatör başında 1 nöbet |
   | Kule | 2 devriye | girişte 1 nöbet + galeride 1 devriye |
   | Servis yolu, tiyatro | 1'er devriye | servis yolunda kontrol noktası nöbeti; tiyatro aynı |

4. **Odaya girince tepki:** Bir kapı alanından maskeli AXIOM girerse içerideki herkes kapıya döner ve şüphe 0,3'ten
   başlar. Subay görür görmez kovalar, koridordaki muhafız telsizle içeri koşar. Yani üzerimize gelirler ama
   kapıdan geri kaçacak kısa bir an kalır.
5. **Ekip davranışı:** Aynı sese en yakın iki muhafız gider, diğerleri kendi yerinde o yöne bakar. Aramada iki muhafız
   aynı noktayı seçmez.
6. **Beklerken canlılık:** Kol kavuşturma ve ağırlık değiştirme klipleri (elimizdeki CC0 paketlerde var).

**Dosyalar:** `PatrolRoute`, `GuardPatrolState`, `LookAround`, `GuardSetupTool`, `GuardSearchState`, yeni `RoomEntryAlert`.
**Bitti sayılır:** 15 muhafız 3 dakika izlenir: hiçbiri 1,5 m'den yakın bir duvara 2 saniyeden uzun bakmaz, takılmaz.
Toplantı konuşması sırasında subay yerinde kalır.

**Sonuç (22 Aralık): bitti.** 15 muhafızın yeri, durakları ve bakış yönleri tek tabloda: `Editor/AI/GuardCast.cs`.

| Test | Sonuç |
| --- | --- |
| 15 muhafızı 3 dk izleme (`Watch Guards for 3 Minutes`, 3 kat hızda) | 15 / 15: yakın duvara bakan ya da takılan yok, subay 0,0 m oynadı |
| Ekip ve odaya giriş (`Check Guard Teamwork`) | 5 / 5 |
| I2 davranış denetimi (`Check NPC Behaviour`) | 13 / 13 |
| Tam tur, son hâliyle (oyun içinden başlatıldı) | zafer 338 sn, hata yok, **1 ölüm** (kütüphane, arşiv anahtarı) |

Plandan farklar ve eklenenler:

- Toplantı salonuna **ayakta** girince tepki var; çömelerek girince kimse dönmez. Şüphe 0,35'ten başlar. Kapıda duran oyuncuyu
  subay ~2 sn sonra kovalar. Aynı alan Vale'in odasında da var.
- Yeni **Dinleme** durumu: sese gitmeyen muhafız 4 sn o yöne bakar.
- **Telsiz artık yürüme mesafesine bakar:** devriye 40 m'den, nöbetçi 15 m'den uzun yürüyecekse gelmez, o yöne bakar. Önceden gelen
  muhafız da yeniden çağırdığı için yarım Akademi kütüphaneye toplanıyordu. I1'deki "servis yolu muhafızı" bulgusunun
  olası nedeni de bu; ayrıca izlenmedi.
- Kule nöbetçisi kapının **dışında** durur (içeride checkpoint var). Servis yolu nöbeti iki duraklıdır.

Açık kalan: pilot, vinç nöbetçisine görünüp avlu muhafızlarını kütüphaneye taşıyor ve ilk denemede ölüyor; checkpoint'ten sonra
aynı yeri hasarsız geçiyor (**I7** dengesi). Uyuyan muhafız merdiven dibinde yatarsa yolu daraltıyor (**I5**, Mesmer).

### I4 — Görünen silahlar ve çatışma

**Bugünkü durum.** Düz muhafızda kemerde kılıf ve cop var; paltolu, subay ve fenerli muhafızda **hiç silah yok**.
Muhafız animatöründe yalnızca yürüme, bayılma ve kalkma var. Atış bir şans hesabı: ses çıkar, hasar yazılır.

**Yapılacaklar**

1. **Model:** Tabanca ve cop Blender'da elden görülecek kalitede yapılır. Kılıf, paltonun **üstüne** kemere takılır; böylece
   bütün muhafızlarda silah görünür.
2. **Silah durumu** (`GuardWeapon`, durum değişimini dinler):

   | Muhafız durumu | Elde |
   | --- | --- |
   | Devriye, Nöbet | boş (silah kılıfta) |
   | Şüphelenme, Araştırma, Arama | el kılıfta ya da tabanca aşağıda |
   | Kovalama, Saldırı > 2 m | tabanca, nişan alır |
   | Saldırı ≤ 2 m | cop |

3. **Animasyon:** Üst gövde katmanında `Pistol_Aim_Neutral` ve `Pistol_Shoot`; copta `Sword_Attack` (hepsi pakette var).
   Fenerli muhafız kovalarken feneri kemerine asar, eli silaha kalır.
4. **Vuruş anı:** Cop hasarı, sallama başlar başlamaz değil ~0,35 sn sonra ve oyuncu hâlâ menzildeyse verilir. Geri
   çekilerek kaçılabilir.
5. **Atış izi:** Namlu ateşi, kısa mermi izi, ıska geçen merminin duvarda kıvılcımı. Hepsi havuzdan gelir. İsabet hesabı
   aynı kalır; iz vurulan ya da ıskalanan noktaya çizilir.

**Bitti sayılır:** Her muhafız tipi için silahlı portre; tabanca ve cop saldırısı Play'de görülür; silah elden kaymaz.

**Sonuç (22 Aralık): bitti.** Modeller: `Tools/blender/build_guard_weapons.py` (toplu tabanca, cop, kılıf, cop askısı).

| Test | Sonuç |
| --- | --- |
| Silah denetimi (`Check Guard Weapons`): düz, paltolu, fenerli muhafız ve subay | 20 / 20 |
| I2 davranış denetimi (`Check NPC Behaviour`) | 13 / 13 |
| Tam tur (oyun içinden başlatıldı) | zafer 371 sn, uyarı ve hata yok, **2 ölüm** (ikisi de kütüphane, arşiv anahtarı) |

Plandan farklar:

- Cop darbesi 0,35 değil **0,46 sn** sonra iner; `Sword_Attack` klibinde kol o anda öne gelir. Oyuncu 2,4 m içinde değilse ıskalar.
- Tabanca aşağıdayken yalnızca kollar canlandırılır. Paketin duruşu bütün gövdeyi yere eğiyordu, arayan muhafız yere bakıyordu.
- Tabanca, paketin üç nişan pozunun karışımıyla oyuncunun yüksekliğine kalkar ya da iner (`AimPitch`).
- Fenerli muhafız yalnızca kovalarken silah çeker; şüphelenince ve ararken feneri elinde kalır.
- Açılış sahnesinde Kessler ve koruması da silah taşır.

Açık kalan: pilot kütüphanede hâlâ ölüyor, bu turda checkpoint'ten sonra bir kez daha (**I7** dengesi).

### I5 — Bayıltma ve aletler

**Bayıltma — bugün:** Kod sağlam (arkadan 140°, 1,6 m, E basılı). Eksikler: yumruk ile düşüş aynı anda başlıyor, iki beden
hizalanmıyor; sersemlemiş ya da uyuyan muhafız yerdeyken bile "arkasında" durmak gerekiyor.

| Alet | Çalışma mantığı | Bulunan eksik | Yapılacak |
| --- | --- | --- | --- |
| **Rezonatör** | Atılır, ilk çarpmada 12 m ses çıkarır; yolu 18 m'den kısa olan muhafız gelir | Sonraki arama hatalı (I1). Fırlatma animasyonu yok. Model silindir ve iki küp. Yalnızca avluda 2 yedek var | Fırlatma animasyonu, pirinç diyapazon modeli, nişan alırken **sesi duyacak alan** yerde halka olarak gösterilir, kütüphane ve kuleye yedek |
| **Volta** | Yere konur, 1,5 m'ye giren muhafızı 5 sn yere düşürür; panelli kapıyı da açar | **Oyunda hiç Volta yedeği yok**, toplam 2 kullanım. Nereye konacağı önceden görünmüyor. 5 sn, bayıltmaya yetişmek için kısa. Model kutulardan | Laboratuvar öncesi ve kuleye yedek, yerleştirme önizlemesi, süre 7 sn, cam ve bobinli model |
| **Mesmer** | Seni gören ama alarm vermemiş muhafıza tek emir: uyu, şurada ara, kapıyı aç | GDD'de olan "sivile Unut emri" yok. Neden kullanılamadığı ekranda yazmıyor. Uyuyan muhafızı arkadaşı fark etmiyor | Sivile "Unut", kısa neden yazısı ("alarmda", "zaten kullanıldı"), emir sırasında zamanın kısa yavaşlaması, uyuyanı arkadaşının uyandırması |

**Ortak işler**

- Bayıltma: oyuncu muhafızın arkasına hizalanır, yumruk değdiği anda (~0,35 sn) muhafız düşer. Yerdeki muhafız her
  yönden bayıltılabilir.
- Her alet için hem **öğretilen** hem **ödüllendiren** bir yer: Mesmer büyük koridor, Rezonatör avlu, Volta laboratuvar.
- HUD'da seçili aletin kısa kullanım yazısı (ilk iki kullanımda).

**Bitti sayılır:** Her alet için bir oynanış testi: o alet kullanılarak geçilen, kullanılmadan belirgin şekilde zor olan
bir an vardır. Yürüyen muhafız arkadan yakalanabilir.

**Sonuç (23 Aralık): bitti.** Modeller: `Tools/blender/build_gadgets.py` (diyapazon, cam ve bobinli tuzak, taşıma çantası).
Ölçümler Play'de, gerçek gamepad girdisiyle yapıldı.

| Test | Alet olmadan | Aletle |
| --- | --- | --- |
| Rezonatör, avlu, vinç nöbetçisi | saat kulesine giden yolun %44'ünü görüyor | atıştan sonraki 10 sn'de %5; 32 sn sonra postasında |
| Volta, laboratuvar, doğu muhafızı | önden bayıltılamaz | tuzağa basar, 6 m uzaktan **yürüyerek** 3 sn'de ulaşılıp önden bayıltılır |
| Mesmer, büyük koridor, fenerli muhafız 8 m önde | 5,7 sn sonra kovalıyor | 20 sn uyuyor, AXIOM yanından ayakta geçiyor |

| Denetim | Sonuç |
| --- | --- |
| Bayıltma (`Check Takedown`): yürüyen muhafız arkadan, darbe 0,35 sn, yerdeki muhafız önden, duvar arkasından yok | 6 / 6 |
| Mesmer (`Check Mesmer`): yavaşlama, neden yazıları, uyuyan yolu kapatmıyor, arkadaşı uyandırıyor | 6 / 6 |
| Sivile "Unut" (`Check Mesmer on Students`), kütüphanede üç öğrenci | 3 / 3 |
| İpuçları ve 6 yedek çanta (`Check Gadget Hints and Spares`) | 7 / 7 |
| I2 davranış, I3 ekip, I4 silah denetimleri | 13 / 13, 5 / 5, 20 / 20 |
| Tam tur | zafer 328 sn, uyarı ve hata yok, **1 ölüm** (kütüphane, arşiv anahtarı); önceki turda 365 sn, 2 ölüm |

Plandan farklar:

- Volta en çok 3 taşınır (başlangıç 2). Yedekler: rezonatör avluda 2, kütüphanede 1, kulede 1; Volta laboratuvardan önce 1, kulede 1.
- Bayıltılan muhafız darbeyle 0,6 m öne itilir; yoksa düşme klibi onu oyuncunun üstüne düşürüyordu.
- Ne bayıltma ne de Volta yerleştirme artık duvarın arkasından çalışıyor (okurken bulundu).
- Yüksek bir kasanın üstüne düşen rezonatörü kimse duymuyordu (testte bulundu). Ses artık yanındaki zeminden sayılıyor.
- Yatan muhafızın görünmez, ayakta duran çarpışma kapsülü yolu kapatıyordu (I3'te merdivende görülmüştü). Yatarken kapanıyor.
- Mesmer dar yerde işlemiyordu: kamera sıkışınca hedef ekranın kenarında kalıyor. 4 m'den yakındakiler için sınır 20° yerine 50°.

Açık kalan: sıkışık kamera durumu düzeltildi ama o an yeniden üretilip ölçülmedi. İpucu yazıları yalnızca klavye ve fare tuşlarını gösteriyor (**I9**). Uyandıran muhafızın "Hey! On your feet!" sözü
henüz seslendirilmedi (**P1**).

### I6 — Sivil mantığı

**Bugünkü durum.** 6 durum var ve çalışıyor. Sorunlar: kaçan hoca 1–2 sn sakinleşip yeniden fark ediyor ve döngüye giriyor;
genel alarma, kovalamaya ve başkasının paniğine tepki yok; durduğu noktada bakış yönü yok; toplantı ve ders dışında
kimse çevresiyle ilgilenmiyor.

**Yapılacaklar**

- Hoca eşikleri düzeltilir (I1). Güvenli nokta **oyuncunun göremediği** yerden seçilir; kaçan kişi orada en az 20 sn kalır.
- Panik yayılır: 5 m içinde kaçan ya da bağıran birini gören sivil de Fark etme durumuna geçer.
- Rollere göre tepki: hoca siner ya da subaya sığınır, öğrenci kaçar, hademe en yakın muhafıza ihbar eder.
- Genel alarmda siviller odalarına çekilir.
- Oturanlar gerektiğinde kalkar (`Sitting_Exit`), iş bitince yerine döner. Durak noktalarına bakış yönü eklenir.
- Muhafıza ihbar görünür olur: sivil eliyle yönü gösterir, muhafız cevap verir.

**Bitti sayılır:** Toplantı salonuna maskeyle girilince: subay saldırır, hocalar kaçar ya da siner, koridordaki muhafız gelir;
kaçış–fark etme döngüsü olmaz.

**Sonuç (23 Aralık): bitti.** Döngünün nedeni: sakinleşen kişi AXIOM'u bir an görünce şüphesi dolmadan yeniden korkuyordu.
Ölçümler Play'de yapıldı.

| Denetim | Sonuç |
| --- | --- |
| Toplantı salonu: subay 1,7 sn sonra saldırıyor, iki hoca 4 sn'de onun arkasında siniyor, koridor muhafızı 14 sn'de geliyor; 25 sn'de döngü yok | 4 / 4 |
| Prof. Vale kalkıyor, siniyor, sonra aynı sandalyeye (0 cm sapma) oturuyor | 1 / 1 |
| Kütüphane: öğrenci AXIOM'un göremediği yerde 20 sn saklanıyor; 4 m'deki arkadaşı da korkuyor, onu gören üçüncü kişi korkmuyor | 5 / 5 |
| Hademe muhafıza koşup eliyle gösteriyor; muhafız ona dönüyor, "I'd better check that." deyip o noktaya gidiyor | 1 / 1 |
| Genel alarm: 15 sivilin hepsi güvenli yerde, alarm bitince hepsi rutinde | 2 / 2 |
| Eski denetimler: davranış, ekip, öğrencide "Unut" | 13 / 13, 5 / 5, 3 / 3 |
| Tam tur | zafer 307 sn, uyarı ve hata yok, **1 ölüm** (kütüphane girişi, bir avlu muhafızı görünce) |

Plandan farklar:

- İki yeni durum var: **Sığınma** (hoca muhafızın arkasına koşar) ve **Çekilme** (genel alarm). Toplam 8 durum.
- Öğrenci artık ihbar etmiyor, yalnızca hademe ediyor. Panik bir kişiden ötekine geçer ama ikinci kişi onu yaymaz; yoksa bütün salon zincirleme kaçardı.
- Dövüşen bir muhafızı gören sivil de korkar.

Açık kalan: sivillerin sesi yok (**P1**).

### I7 — Zorluk seviyeleri

"Start" sonrası seçilir, kaydedilir, sonraki checkpoint'te geçerli olacak şekilde ayarlardan değişir. Üç `DifficultyProfile`
ScriptableObject; muhafız ve alet değerlerini **çarpar**, kopyalamaz. Böylece denge tek yerden yapılır.

| Değer | Easy | Normal | Hard |
| --- | --- | --- | --- |
| Şüphe dolma hızı | × 0,65 | × 1 | × 1,3 |
| Muhafız hasarı | × 0,6 | × 1 | × 1,4 |
| Tabanca isabeti | × 0,75 | × 1 | × 1,15 |
| İlk atıştan önce nişan | 1,2 sn | 0,8 sn | 0,6 sn |
| Volta süresi | 9 sn | 7 sn | 5 sn |
| Checkpoint'te alet şarjı | dolu | dolu | başlangıç şarjının yarısı |
| Hedef ve alet ipuçları | hep açık | ilk kullanımda | kapalı |

**Kazanılabilirlik:** Muhafız sayısı ve yollar her seviyede aynıdır, hedefi kilitleyen hiçbir şey zorluğa bağlı değildir.
Panelli kapı gibi görev adımları alet şarjı bitse de tamamlanabilir (karartma yolu var).

**Bitti sayılır:** Normal'de sen, Easy'de oyunu bilmeyen biri bitirebilir. Hard en azından bölge bölge denenir.

**Sonuç (23 Aralık): sistem bitti, bir insanın denemesi bekleniyor.** Ölçümler Play'de yapıldı.

| Denetim | Easy | Normal | Hard |
| --- | --- | --- | --- |
| 6 m'den tanınma (kütüphane, aynı nokta) | 9,5 sn | 6,2 sn | 4,8 sn |
| İlk atıştan önce nişan | 1,2 sn | 0,8 sn | 0,6 sn |
| Mermi / cop hasarı | 6 / 12 | 10 / 20 | 14 / 28 |
| 6 m'de isabet şansı | %41 | %54 | %62 |
| Volta | 9,0 sn | 7,0 sn | 5,0 sn |
| Checkpoint'ten sonra şarj (Rezonatör / Volta / Mesmer) | 3 / 2 / 3 | 3 / 2 / 3 | 2 / 1 / 2 |
| Tam tur (otomatik pilot, birer tur) | zafer 372 sn, 1 ölüm (kütüphane) | zafer 303 sn, 1 ölüm (kule girişi) | zafer 298 sn, 1 ölüm (kütüphane) |

Birer tur seviyeleri kıyaslamaya yetmez: pilotun yakalanıp yakalanmaması turdan tura değişiyor. Gösterdiği tek şey, üç
seviyenin de baştan sona bitirilebildiği.

**Kütüphane dengesi:** Ölümlerin nedeni zorluk değil, kalabalıktı: avluda görünen AXIOM'un peşinden üç avlu muhafızı da içeri
giriyordu. Artık kapı, AXIOM girince arkasından kapanıyor (`GateShutsBehindPlayer`). Kovalayanlar onu kapıda kaybediyor; içeride
yalnızca kütüphanenin iki muhafızı kalıyor. Avluya dönüş zaten servis yolundan.

Plandan farklar:

- Şüphe çarpanı sivillere de uygulanır.
- Görev metni Easy ve Normal'de hep durur. Hard'da 10 sn sonra kaybolur ama duraklatınca geri gelir; yoksa unutan oyuncu ne yapacağını bilemezdi.
- Pilot kovalanınca checkpoint'e koşup açıkta bekliyordu; artık muhafızların görmediği bir yere saklanıyor.

Açık kalan: çömelerek merdivenin **yan kenarından** çıkmaya çalışınca pilot birkaç saniye takılıyor (kütüphane ve kule).

> **Deneme build'i ertelendi (kullanıcı kararı, 23 Aralık).** Build bugüne kadar bir kez bellek yüzünden alınamadı; ilk deneme
> R6'ya kalırsa sorunu çözmek için az zaman kalır.

### I8 — Dil altyapısı

**Bugünkü durum.** Metinler kodun içinde ve görev dosyalarında dağınık: 19 hedef, prolog replikleri, toplantı konuşması, 3 not,
muhafız sözleri, menüler, HUD yazıları. Muhafız sesi, İngilizce cümlenin kendisiyle aranıyor.

- `TextTable` (anahtar, İngilizce, Almanca) ve `LanguageSettings` ScriptableObject'leri; ekranda `LocalizedText` bileşeni.
- Unity'nin Localization paketi yerine küçük kendi sistemimiz: iki dil için yeterli, demoda anlatması kolay, ek paket yok.
- Dil Ayarlar'dan **oyun içinde** değişir; ilk açılışta sistem dili Almanca ise Almanca gelir.
- Muhafız sözleri cümle yerine anahtarla aranır (`guard.suspicious`), böylece her dilin sesi ayrı olabilir.
- Eksik çeviri denetimi: bir Editor menüsü boş ya da kullanılmayan anahtarları listeler.

**Bitti sayılır:** Oynanıştaki hiçbir metin kodda kalmaz; oyun eskisi gibi İngilizce çalışır.

**Sonuç (23 Aralık): bitti.** 187 metin `Data/Localization/AXIOM_Texts.csv` dosyasında: anahtar; İngilizce; Almanca; çevirmene not.
Dosya Excel'de açılır; kaydedilince oyun içindeki yazılar da yenilenir (Play açıkken bile).

- `TextTable` dosyayı okur, `LanguageSettings` seçilen dili tutar (kayıtlı), `LocalizedText` ekrandaki her yazının yanında durur.
- Görev, alet, zorluk ve ses ayarı dosyalarında cümle yerine anahtar var. Muhafız sesi de anahtarla bulunuyor (`guard.chase`).
- `AXIOM/Debug/Check Texts`: bilinmeyen anahtar, kullanılmayan metin, anahtarsız yazı ve kodda kalan söz **yok**.
- `AXIOM/Debug/Check Language` (Play): ilk turda Almanca sütun geçici olarak "sahte Almanca" ile dolduruldu (her metin «» içinde ve %30 uzun).
  İki sahnede de her yazı dille birlikte değişti, İngilizceye dönünce hepsi aynı kaldı, font ä ö ü ß harflerini taşıyor.
- Kutusuna sığmayan yazı, boyunun en az %60'ına kadar küçülür.

**Tamamlandı (23 Aralık, ikinci tur).** İlk turda Almanca sütun boştu; I12'nin çevirisi ve I9'un fontları buraya alındı.

- 187 metnin **hepsi Almanca** (İngilizceden ortalama %15 uzun). Kessler ve muhafızlar "Sie", Lenz öğrencisine "du" der.
- Fontlar (`UiFonts`): Cinzel başlık ve düğme, EB Garamond metin, Unifraktur gazete adı, Special Elite damga.
- Kutular metne göre büyür (`UiLayout`: Unity'nin `VerticalLayoutGroup` + `ContentSizeFitter` bileşenleri). Menü en uzun düğmesi kadar geniş,
  görev / ipucu / diyalog / not kutusu satır sayısı kadar yüksek. Gazete, tahta, alet yuvaları ve can yazısı sabit; orada yazı küçülür.
- `Check Language` artık gerçek Almancayı dener: HUD'un gösterebildiği 75 metin iki dilde de kutusuna sığıyor, ekran dışına çıkan yok.
- `AXIOM/Debug/Language` dili tek tıkla değiştirir.

Açık kalan: çeviriyi ana dili Almanca olan biri okumadı. Muhafızların sesi hâlâ İngilizce (**P2**). Yeni sinematiğin metinleri I11'de yazılır.

### I9 — Arayüz

**Bugünkü durum.** Menü arka planı düz lacivert renk, butonlar düz renkli kutu, yazı tipi TextMeshPro'nun varsayılanı
(LiberationSans). GDD'nin istediği krem kâğıt, pirinç çerçeve, mum mühür ve Cinzel / EB Garamond hiç uygulanmadı.

**Yöntem: Blender + Unity**

| Parça | Nasıl |
| --- | --- |
| Pirinç çerçeve, buton (normal, seçili, basılı), levha | Blender'da model → saydam PNG → Unity'de 9 parçalı sprite (her boyuta uzar) |
| Alet ikonları, can çerçevesi, ∴ mührü, göz | I5'teki gerçek modellerin ikon render'ı |
| Kâğıt ve gazete | Yordamsal kâğıt dokusu |
| Ana menü arka planı | Akademi'nin gece görüntüsü: gökyüzü, şehir, bina ve ön plan ayrı katman; hafif kayma, sis, yanıp sönen pencere |
| Yazı tipi | Cinzel (başlık), EB Garamond (metin); ikisi de OFL, Ä Ö Ü ß destekli |

Hazır paket yedek seçenek: [Kenney Fantasy UI Borders](https://kenney-assets.itch.io/fantasy-ui-borders) (CC0). Fantastik RPG
tarzında olduğu için ana yol olarak önerilmiyor.

**Ekranlar:** Ana menü (Start → zorluk, Continue, Settings, **Controls**, **Credits**, Quit), duraklatma, ayarlar (dil ve
zorluk eklenir), kontroller, game over, zafer gazetesi; HUD: can, alet çarkı, hedef, alarm göstergesi, etkileşim, diyalog, not.
GDD'nin istediği üç şey bugün eksik: ana menüde Controls ve Credits, HUD'da **alarm göstergesi** (Sakin / Tetikte / Alarm; bugün
yalnızca müzik değişiyor). Credits ayrıca CC BY kaynaklar için gerekli.

**Bitti sayılır:** 1280×720 ve 1920×1080'de taşma yok; yalnızca klavye ve yalnızca gamepad ile gezilebiliyor; HUD olay tabanlı.

**Hazır olanlar (23 Aralık, I8 ile birlikte):** Materyaller `Art/UI` klasöründe, ekranlara henüz **giydirilmedi**.

| Klasör | İçerik | Kaynak |
| --- | --- | --- |
| `Fonts` | Cinzel, EB Garamond, UnifrakturMaguntia, La Belle Aurore (OFL), Special Elite (Apache) | Google Fonts, Fontsource |
| `Sprites` (pirinç) | Çerçeve, düğme (normal, seçili, basılı), yuva, can çerçevesi, sürgü topuzu, ∴ amblemi, mum mühür, üç alet ikonu | Kendi tasarımımız: `Tools/blender/render_ui_kit.py` |
| `Sprites` (düz) | Yapraklı çerçeve, çiçekli çerçeve, başlık levhası (1901-1905 Art Nouveau), kâğıt, sis, vinyet | Wikimedia (kamu malı), OpenGameArt (CC0), `Tools/make_ui_textures.py` |
| `Icons` | Klavye, fare ve Xbox tuşları | Kenney Input Prompts (CC0) |

**Tamamlandı (24 Aralık).**

| Parça | Sonuç | Nerede |
| --- | --- | --- |
| Görünüm | Bütün menüler pirinç çerçeveli kâğıt, düğmeler pirinç levha, HUD kutuları koyu mine kart | `Editor/UI/UiSkin.cs` (hangi görsel nereye, tek yerde) |
| Ana menü arka planı | Oyunun kendi sahnesinden dört katman: gökyüzü, şehir, Akademi, yanan pencereler; kayma, sis, titreme | `AXIOM/Art/Render Main Menu Backdrop`, `MenuBackdrop` |
| Ana menü | Altı düğme; Controls ve Credits sayfaları eklendi | `MainMenuView`, `MenuPageView`, `CreditsMenuBuilder` |
| Alarm göstergesi | Üst ortada göz: kapalı (sakin), yarı açık (tetikte), kırmızı (alarm); yalnızca `LevelChanged` olayıyla değişir | `AlertLevelView` |
| Alet çarkı | Her alette kendi ikonu; şarj bitince ikon soluk | `GadgetWheelView`, `GadgetData.icon` |
| Tuş resimleri | Metinde `[E]` yazar, ekranda tuş görünür; gamepad kullanılınca Xbox düğmesine döner | `InputGlyphs`, `InputDeviceWatcher` |

Kontroller (Play modunda): `Check UI` 4/4 (1280×720; ana menü yalnızca gamepad ve yalnızca klavye ile; alarm gözü; tuş resimleri),
`Check Language` iki dilde temiz, `Check Texts` 210/210,
ana menüden tam tur zafer (330 sn, bir ölüm, hatasız). Akademi değişince arka planı yeniden çekmek için menü öğesi bir kez çalıştırılır.

### I10 — Kara tahta ve bayraklar ✔

**Tahta — bugün:** Tahta modelinde zaten tebeşir çizimleri var. Kontroller iki uzun satır hâlinde **bunların üstüne**, varsayılan
yazı tipiyle basılmış; bu yüzden oturmamış duruyor.

- Tahta üç alana bölünür: **solda** mercek çizimi ve `1/f = 1/u + 1/v`, **ortada** dersin başlığı "Light and Sound",
  **sağda** "Laboratory rules" başlıklı kısa liste hâlinde kontroller.
- Rezonans formülü `f = v / 2L` ve ∴ işareti hikâyeye bağlanır. Formüller ve tebeşir çizgileri tek dokuda olur; kontroller
  ayrı yazı kalır, çünkü dile göre değişir.
- Tebeşir hissi veren el yazısı tipi (OFL), hafif silik kenar. Lenz'in anlattığı satır, o anda parlar.

**Bayraklar:** Avlunun kuzey girişinde **yan yana iki direk**: Konkordato rejim bayrağı ve Akademi bayrağı (kitap, mercek ve ∴
içeren özgün arma). Rejim bayrağı biraz daha yüksekte: işgali tek bakışta anlatır. Rüzgârda dalgalanma malzemeyle
yapılır. Bütün semboller kurgusaldır.

**Bitti sayılır:** Tahta, oyuncunun sırasından okunur; bayraklar avlunun girişinden ikisi birden görünür.

**Tamamlandı (24 Aralık).**

| Parça | Sonuç | Nerede |
| --- | --- | --- |
| Tahta modeli | Meşe çerçeve, pirinç köşeler, tebeşir rafı; üstünde artık çizim geometrisi yok | `blackboard()`, `build_interior_props.py` |
| Çizimler | Doğru ölçülü mercek çizimi, telin temel titreşimi, iki formül ve ∴ tek dokuda; silinmiş eski dersin izleri | `Tools/make_board_and_flags.py` |
| Yazılar | Başlıklar ve on satır kontrol; dile ve cihaza (klavye / gamepad) göre değişir | `BlackboardBuilder`, `board.*` metinleri |
| Parlama | Lenz formülü, rezonansı ve tahtayı anlatırken yalnızca o bölüm altın tebeşirle yanar | `ChalkHighlight`, Timeline'da "Chalk ..." izleri |
| Bayraklar | Kütüphane kapısının sağında iki direk; Konkordato bayrağı 1,4 m daha yüksek ve daha büyük | `FlagsBuilder` |
| Rüzgâr | Köşe noktalarını oynatan, ışık ve gölge alan kumaş gölgelendiricisi | `Art/Shaders/AxiomFlag.shader` |

Kontroller (Play modunda): `Check Blackboard` hepsi tamam (doğru anda doğru bölüm yanar, yazılar iki dilde ve iki cihazda yerine sığar),
`Check Language` ve `Check UI` temiz. Ana menüden tam tur zafer (326 sn, bir ölüm, hatasız).

### I11 — Açılış sinematiği ✔

Prolog doğrudan derste başlıyordu. Önüne 64 sn'lik bir film geldi. **Ders kısalmadı:** ilk planın "~35 sn'ye iner" maddesi
kaldırıldı; Lenz'in dersi, tahta ve baskın aynı kaldı.

Anlatım bir ispat gibi kurulur: Lucian olguları sırayla sayar, "Öyleyse:" der ve sonuç AXIOM'un kendisidir.

| # | Sn | Çekim | Anlatılan |
| --- | --- | --- | --- |
| 1–3 | 0 | İşgal altındaki şehir, kilisedeki "Order is Reason" bayrağı, avludaki iki bayrak | Konkordato şehri aldı, Akademi artık onun |
| 4 | 13 | Kessler, HELIOS'un kondansatörü önünde | Düşman ve tehdit |
| 5–6 | 20 | Hale bir subayın karşısında, Marsh masasında | Boyun eğenler |
| 7 | 27 | Lenz ve elindeki mercek | Boyun eğmeyen öğretmen |
| 8 | 33,5 | Clara, arkasından yürüyen askerler | Kaybedilecek olan |
| 9 | 39,5 | Lucian | Anlatan |
| 10 | 44,5 | Dolapta asılı maske | Bir şehir, bir silah, bir maske |
| 11–12 | 49 | Ayın önünde AXIOM, sonra oyunun adı ve ∴ | Sonuç |
| 13 | 57,5 | Kamera amfiye süzülür, dersin ilk karesinde durur | "Ama önce bu dersten sağ çıkmam gerek." |

**Tamamlandı (24 Aralık).**

| Parça | Sonuç | Nerede |
| --- | --- | --- |
| Senaryo | Bütün süreler, kamera yolları, cümleler, isim yazıları ve müzik tek dosyada | `Editor/Story/OpeningScript.cs` |
| Kamera | Tek sanal kamera; yolunu Timeline izi verir. Son çekim dersin ilk kamerasının tam yerinde biter | `CameraShotTrack`, `ShotCamera` |
| Oyuncular ve ışık | Kişiler sahnede hazır durur, yalnızca kendi çekimlerinde açılır | `OpeningSetBuilder`, `PosedActor` |
| Yazılar | Lucian'ın düşünceleri, beş isim yazısı, oyunun adı; İngilizce ve Almanca | `OpeningUiBuilder`, `opening.*` ve `card.*` metinleri |
| Müzik | Marş Kessler'de vurur, Lenz'de keman çalar, son vuruş oyunun adına denk gelir; duraklatınca o da durur | `FilmMusicTrack` |
| Atlama | Enter önce derse, ikinci basış oyuna geçirir | `PrologueDirector` |

Kontroller (Play modunda): `Check Opening` iki dilde temiz (13 çekim, yazılar yerine sığar, müzik en çok 0,10 sn kayar,
filmden derse geçişte kamera en çok 0,001 m oynar); `Check Opening (Skip)`, `Check Blackboard`, `Check Language`, `Check UI`,
`Check NPC Behaviour` temiz, `Check Texts` 233/233. Her kayıt noktasında ölen tur: 7/7, film yalnızca yeni oyunda oynadı.
Ana menüden Start ile tam tur: zafer, 262 sn, ölüm yok, hatasız.

Açık kalan: filmi bir insan henüz baştan sona izlemedi, ses dengesi kulakla denetlenmedi. Seslendirme **P1** ve **P2**'de.

### I12 — Almanca metinler ✔ (I8 ile yapıldı)

I8'deki tablonun Almanca sütunu doldurulur: menüler, HUD, hedefler, diyaloglar, notlar, gazete, tahta, sinematik.
Almanca cümleler daha uzun olduğu için kutular bu dille denenir. Kısa bir üslup kuralı: Kessler ve muhafızlar "Sie",
Lenz öğrencisine "du" der.

**Bitti sayılır:** Oyun Almanca baştan sona gezilir; taşan ya da İngilizce kalan metin yok. Çeviriyi mümkünse Almanca bilen
biri okur; ben çevirebilirim ama ana dil denetimi yerine geçmez.

---

## 4. Perfection Cycle ayrıntıları

### P1 — İngilizce seslendirme ✔ (24 Aralık)

Her karakter ayrı bir sesle, gruplar ayrı modellerle konuşur; böylece iki kişi aynı kişiymiş gibi duyulmaz.

| Rol | Model | Lisans |
| --- | --- | --- |
| Lenz, Kessler | Pocket TTS (Kyutai), yalnızca CC0 ya da CC BY olan hazır sesler | CC BY 4.0 |
| Lucian (AXIOM), Clara | Kokoro-82M | Apache 2.0 |
| Muhafızlar, subay, Hale, Marsh | Piper, en_GB vctk'nin farklı konuşmacıları | CC BY 4.0 |

Elenenler: Qwen3-TTS (4,5 GB) ve Parler (3,8 GB) bu bilgisayarın belleğine sığmıyor; Pocket TTS'in "cosette" ve "jean" sesleri
ticari kullanıma kapalı.

Metinler tablodan toplu üretilir; Kessler'in anonsuna hoparlör, uzaktakilere oda yankısı eklenir. Gerçek bir kişinin sesi
**taklit edilmez**, yalnızca hazır sesler kullanılır. Yapay ses kullanıldığı README'de ve Credits'te yazılır.

Yapılan: 32 hikâye satırı (film 10, ders 11, toplantı 4, not 3, yeni hoparlör anonsu 4) ve muhafızların uyanma sözü (3 ses).
`Tools/Audio/make_voices.py` metinleri tablodan okur, kaydı üretir, satır süresine sığıp sığmadığını yazar; Unity'de 25. adım bağlar.
`LineVoice` kutulardan ve notlardan gelen olayı dinler, sesi konuşanın ağzına koyar. Lenz'in sözleri sığsın diye ders 62 sn'den 67,5 sn'ye uzadı.
Denetim: `Check Voices`. Açık kalan: seslerin doğallığını ve ses dengesini bir insan kulağıyla denetlemedi. Sivillerin alarm çığlığı yok (**P4** adayı).

### P2 — Almanca seslendirme ✔ (24 Aralık)

| Rol | Model | Lisans |
| --- | --- | --- |
| Lenz, Kessler | Pocket TTS'in Almanca modeli, İngilizcedekiyle aynı iki ses | CC BY 4.0 |
| Lucian | Piper `thorsten` (Thorsten Müller sesini herkese bağışladı) | CC0 |
| Clara | Piper `kerstin` | CC0 |
| Muhafızlar, subay, Hale, Marsh | Piper `mls`, beş ayrı konuşmacı | CC BY 4.0 (model kartından doğrulandı) |

Elenenler: Kokoro'nun Almanca "Martin" ve "Victoria" sesleri başka bir ses aracının ürettiği kayıtlarla eğitilmiş, hangisi olduğu
yazmıyor; `thorsten-high` İngilizce lessac sesinden türetilmiş; `pavoque` ticari kullanıma kapalı.

Yapılan: 32 hikâye satırı ve 11 muhafız sözü × 3 ses (`make_voices.py DE`). `GuardVoice` da artık oyunun dilini konuşur. Filmin ve
dersin süreleri iki dilde ortaktır; 25. adım iki kaydın uzununa göre ölçer. Denetim: `Check Voices (German)`.

### P3 — Baygın muhafızı saklama ✔ (26 Aralık)

Bayılan muhafız sürüklenip gölgeye ya da bir brandanın altına çekilir. Bulunmasını geciktirdiği için I5'i tamamlar.

| Kural | Değer | Nerede |
| --- | --- | --- |
| Çekme hızı | 1,3 m/sn, geri geri, çömelik | `PlayerMovementSettings` |
| Sürtme sesi | 0,8 sn'de bir, 2,5 m | `NoiseSettings` |
| Karanlıkta bulunma | görüş mesafesinin yarısı | `GuardProfile` (`darkRangeMultiplier`) |
| Branda | 12 yer, birer beden, 1,9 m'den | 31. adımdaki tablo, `PlayerBodyDrag` |
| Bırakma | E, koşma, darbe, düşme, bacakların takılması | `PlayerBodyDrag` |

İpucu Kolay'da hep, Normal'de ilk iki bedende çıkar, Zor'da hiç çıkmaz. Denetim: `Check Body Hiding` ve
`Check Body Hiding (Key and Hit)`. Siviller de sürüklenen bedeni görür ve haber verir; branda altındakini görmezler.

### P4 — Kalan süsler

R5'ten kalan isteğe bağlı parçalar: gaz maskesi, kütüphaneci, dekan, zeplin, kamyon.

### P5 — Kapanış sahnesi ✔ (26 Aralık)

Oyuncu çatıdan kaçınca zafer ekranı hemen açılmaz; önce 40 sn'lik bir film oynar. (Planda 25–30 sn'ydi; manifesto orta tempoda
okununca 29 sn yalnızca konuşma tutuyor.)

| Çekim | Görüntü | Radyodaki cümle |
| --- | --- | --- |
| 1 | Yatakhanede bir radyo, Clara dinliyor | "The Concordat says that order is reason." |
| 2 | Şehrin üstünde Konkordat bayrağı | "It is not. Order without questions is only fear." |
| 3 | Avludaki iki bayrak, kamera Akademi'ninkine geçer | "They cannot burn what you have understood." |
| 4 | Saat kulesinin altında yürüyen askerler | "A law of nature does not ask who wears the uniform." |
| 5 | Kule çatısında AXIOM ve kendi ∴ bayrağı | "So ask questions. Check every proof." |
| 6 | ∴ bayrağı şehre karşı, sonra siyahta ∴ Q.E.D. | "Reason cannot be chained." |

- **Akış:** `Playing` → `Closing` → `Victory`. `ClosingDirector` oyuncuyu, herkesi, çanı ve Kessler'i siyahın arkasında kapatır.
- **Ses:** ses 330–3100 Hz arasına sıkıştırılır (`make_voices.py`, `radio`), cızırtı ayrı bir dosyadır (`synth_radio.py`), altta Lenz'in kemanı çalar.
- **Değiştirmek için:** süreler, kamera ve cümleler `ClosingScript` içinde; sonra 32. ve 25. adım.
- **Denetim:** `Check Closing`, `Check Closing (German)`, `Check Closing (Skip)`.

---

## 5. Takvim ve kesme sırası

Hedef tarihler teslimden geriye doğru konuldu; iş uzarsa kesme sırası uygulanır.

| Tarih | Hedef |
| --- | --- |
| 22–23 Aralık | I1, I2, I3 |
| 24 Aralık | I4, I5 |
| 25 Aralık | I6, I7, I8 |
| 26 Aralık | I9, I10, I11 |
| 27 Aralık | sabah I12, P1 · **öğlen dondurma** · öğleden sonra R6 (build, README, video) |
| 28 Aralık | son build, demo provası, teslim |

**Önce kesilecekler (sırayla):** P4 → P3 → P2 → P5 → sinematik çekimleri 3 ve 5 → Mesmer'in sivil emri → menüdeki katman kayması → P1'de
yan karakterler. **Kesilmez:** I1, I2, I3, silahların görünmesi, bayıltma, zorluk seviyeleri, yeni menü, R6.

**En büyük risk:** Bu liste altı gün için yoğun. Her madde bittiğinde oyun oynanabilir durumda bırakılır; böylece nerede
durulursa durulsun teslim edilebilir bir oyun vardır.

---

## 6. Her maddede uyulacak kurallar

1. Nesneler sahnede edit modda durur; kurulum Editor menüsüyle yapılır; geçici efektler havuzdan gelir.
2. Durum başına bir sınıf, ~250 satır sınırı, ayarlar ScriptableObject'te, HUD olay tabanlı.
3. Bitti sayılması için: Play'de denendi, Console temiz, `DEVLOG` yazıldı, commit atıldı, denenmeyen şey açıkça söylendi.
4. **Her maddenin sonunda kısa Türkçe açıklama.** Rubrik, anlatamadığın özelliği yok sayıyor. En çok I2, I3 ve I6'yı çalış.
5. Değişen tasarım GDD'ye işlenir (algı değerleri, zorluk, görev tipleri).

## 7. Senden gerekecekler

| Ne zaman | Ne |
| --- | --- |
| I1 | Bir tam turu kendin oynaman |
| I9 | İndirme izni: Cinzel, EB Garamond ve bir tebeşir yazı tipi (Google Fonts, OFL) |
| P1 | İndirme izni: Kokoro-82M |
| P2 | İndirme izni: Almanca Piper sesleri |
| I12 | Varsa, Almanca bilen birinin metinleri okuması |
