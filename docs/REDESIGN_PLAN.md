# AXIOM — Yeniden tasarım planı (Akademi, şehir, orman, karakterler)

Tarih: 22 Aralık 2026. Teslim: 28 Aralık 2026. Bu belge **uygulamadan önce** her parçayı tanımlar: ne korunur,
ne üretilir, hangi ölçüde, hangi sırayla. Uygulama sırasında yeni bir parça gerekirse önce buraya eklenir.

İşaretler: **[Z]** zorunlu (demo ve teslim için gerekli), **[O]** opsiyonel (zaman kalırsa, kesme sırası §12),
**[K]** mevcut asset korunur / yeniden kullanılır, **[Y]** yeni üretilir.

---

## 0. Kısıtlar ve bütçeler

| Kısıt | Değer | Neden |
| --- | --- | --- |
| Süre | 22–26 Aralık içerik, 27 dondurma + teslim dosyaları, 28 teslim | ROADMAP'teki "25'ten sonra yeni özellik yok" kuralı bu plan için 26'ya kayar; daha fazlası riskli |
| Bellek | 7,7 GB RAM, ~3,5 GB boş sanal bellek | Blender'da en fazla **3 ajan aynı anda**, her ajan kendi koleksiyonunda; Unity açıkken lightmap pişirme yok |
| Kare bütçesi (1080p, High) | CPU ≤ 10 ms, GPU ≤ 9 ms (şu an 6 / 5 ms) | Hedef 60 FPS; yeni alanlar bütçenin en fazla %60'ını yiyebilir |
| Görünen üçgen | ≤ 1,5 milyon / kare | Orman ve şehir uzakta, düşük detay ve sis arkasında |
| Gerçek zamanlı ışık | ≤ 120 (şu an 64), gölgeli ≤ 4 | Forward+ kaldırır; ışık oyun mekaniği (karartma), pişirme yok |
| Disk | Art klasörü 113 MB → ≤ 200 MB | Tek dosya < 50 MB kuralı |
| Kurallar | Her nesne edit modda sahnede; kurulum Editor MenuItem araçlarıyla; .unity elle düzenlenmez | CLAUDE.md |

**Üçgen bütçeleri (asset başına):** mimari modül 200–1.500 · küçük prop 300–1.500 · büyük prop 1.500–4.000 ·
ağaç 1.200–3.000 · şehir cephesi 1.500–2.500 · saat kulesi 10.000 · kostüm parçası (karakter başı toplam) ≤ 8.000.

---

## 1. Korunan envanter [K]

| Grup | Mevcut | Yeni planda kullanımı |
| --- | --- | --- |
| Mimari kit (19 prefab) | Wall_4m, Wall_4m_Plaster, Wall_Window_4m(+Plaster), Wall_Door_4m(+Plaster), Wall_Gate_4m, Wall_Gable_8m, Column_4m, Pillar_4m, Railing_4m, Roof_Slope_4m, Stairs_2m(+Stone), Floor_4x4 ×5 | Tümü: iç duvarlar, koridor, ofisler, kule gövdesi, servis yolu. Yeni modüller (§3) bunların **yanına** eklenir |
| PBR dokular (7) + HDRI | medieval_blocks_02, plastered_stone_wall, worn_planks, herringbone_parquet, marble_01, cobblestone_floor_08, roof_slates_02, kloppenheim_02 | Tümü. Şehir taş/çatı, orman yolu (cobble), antik tiyatro (marble + blocks) |
| Prop seti (22) | Bookshelf, ArchiveShelf, ReadingDesk, BankerLamp, ReadingLectern, SandbagWall, Crate, SearchlightBase/Drum, Poster, Barrel, Fountain, TeslaCoil, Capacitor, Workbench, MachineCabinet, FuseBox, Lectern, LectureDesk, Blackboard, RadioConsole, Bell | Tümü, yeni odalarda da: ofislerde Bookshelf/ReadingDesk/BankerLamp, şehir kapısında Sandbag/Crate/Searchlight/Poster, servis yolunda Barrel/Crate |
| Karakter gövdeleri | Superhero_Male (kullanılıyor), **Superhero_Female (pakette var, kullanılmıyor)** | Kadın öğrenciler, kadın hoca, kütüphaneci |
| Saç modelleri (pakette, kullanılmıyor) | Hair_Long, Hair_Buns, Hair_SimpleParted, Hair_Beard, Hair_Buzzed(+Female), Eyebrows ×2 | Hocalar (sakal, topuz), kadın öğrenciler (uzun, topuz), muhafız (kısa) |
| Kostümler (4) | AXIOM, GUARD, STUDENT, JANITOR (+ Lenz ve Kessler renk varyantları) | Tümü korunur; STUDENT kostümü artık **Lucian'ın maskesiz hâli** olur |
| Animasyonlar (25 içe aktarılmış, UAL1+UAL2 kütüphanesinde ~200) | Idle, Walk, Jog, Sprint, Crouch, Jump, Pistol, Hit, Death, Interact, **Idle_Talking, Sitting_Idle, Idle_FoldArms, Idle_Lantern**, LayToIdle, Throw, Punch | Hocalar: Talking / Sitting / FoldArms. Muhafız fenerle: Idle_Lantern. Gerekirse kütüphaneden 3–5 klip daha (oturup yazma vb.) |
| Ses | Ortam döngüleri (5, sentez), müzik (3 katman + Lament), muhafız replikleri (Piper, 3 ses), efektler | Tümü. Yeni bölgelere yeni AmbientZone kutuları (§5) |
| Sistemler | AI (muhafız 9 durum, sivil 6 durum), algı, Mesmer, Volta, rezonatör, VFX havuzu, prolog Timeline, hedefler, checkpoint, HUD, menüler, ayarlar | Tümü korunur. Değişen tek şey yerleşim ve hedef zinciri (§8) |
| Kütüphane, Laboratuvar | İç mekânlar ve oynanış nesneleri | Yerinde korunur (koordinatlar aynı); yalnızca giriş/çıkış kapıları değişir |

---

## 2. Yeni dünya planı

Akademi bir tepenin üstünde. **Batı**: ormanlık arazi (aşağı doğru iner). **Doğu**: şehir, tepenin altında bir
vadide; avlu duvarının üstünden çatılar, kuleler ve fabrika bacaları görünür. Şehre ve ormana **çıkılamaz**
(alçak taş duvar + demir parmaklık çarpıştırıcısı, NavMesh dışı).

Kuzey +Z. Mevcut eksen korunur: Amfi (z 0–20), Kütüphane (z 56–96), Laboratuvar (z 97–133).

```
          x: -140 ............ -36  -24      0        24  44   56 ........... 160
 z 160                                                         .
       ORMAN (ağaçlar, sis)                          SERVİS YOLU  .   ŞEHİR
 z 133   ~~~~~~~~~~~~~~~~~~        [ LAB (korunur) ]==doğu kapı==||    (vadide,
 z  97   ~~~~~~~~~~~~~~~~~~        [ KÜTÜPHANE     ]             ||    yalnızca
 z  56   ~~~~~~~~~~~~~~~~~~   -----[ kütüphane kapısı ]----------||    çatılar,
         ~~~~ balüstrad ~~~~ |  AVLU (40x30)        [SAAT KULESİ]||    kuleler,
 z  26   ~~~~~~~~~~~~~~~~~~  |__ batı kapı                       ||    bacalar)
 z  20                  [ANTİK TİYATRO]==[ BÜYÜK KORİDOR (kuzey cephe, 3 kat) ]
 z   0                  (açık hava)      [Batı kanat][ AMFİ A ][Doğu kanat: yatakhane,
 z  -4                                                          ofisler, toplantı]
```

**Kritik yol (oyuncunun izlediği sıra):**
1. Amfi A — prolog, Lenz'in merceği. (korunur)
2. Doğu kanat koridoru → **Lucian'ın yatakhane odası: maskeyi takar** (yeni anahtar an, §8.1).
3. Hocalar koridoru: üç ofis, toplantı salonu (Konkordato subayı hocalara HELIOS'u dayatıyor). Gizlilik.
4. Büyük Koridor (kuzey bant) batıya → batı kapı.
5. **Antik açık hava tiyatrosu** (orman manzaralı) → avlunun batı kapısı.
6. Avlu: kapı vinci → Kütüphane → Laboratuvar. (korunur)
7. Lab doğu kapısı → **Servis Yolu** (şehir duvarı boyunca, şehir manzarası, Konkordato kontrol noktası) → avluya geri.
8. Avludaki **bağımsız Saat Kulesi** → planlar → yayın → çatıdan kaçış.

Süre hedefi: ilk oynanış 10–14 dk (GDD'deki 6–8 dk uzar; GDD güncellenir).

---

## 3. Mimari stil ve yeni modüller

**Stil:** Batı katedrali gövdesi (sivri kemer, payanda, gül pencere, kuleler) + barok cephe dili (balüstrad, alınlık,
volüt, kubbeli tepe fener) + Viktoryen malzeme (kırmızı tuğla gövde, açık taş kuşaklar ve köşeler, dökme demir
parmaklık, gaz lambaları). Ana bina **3 kat + çatı katı**, kuzey cephesi avluya bakar (~18 m korniş, orta kulede
32 m sivri). Üst katlar **gezilmez**: cephe ve ışıklı pencereler (ucuz); iç mekân yalnızca zemin kat.

Yeni modüller [Y] (Blender, 4 m ızgara, kökeni alt orta, ön yüz −Y, mevcut malzeme isimleri + 2 yeni malzeme):

| Kod | Modül | Ölçü (G×Y×D m) | Üçgen | Parçalar | Malzeme | Adet (yerleşim) | |
| --- | --- | --- | --- | --- | --- | --- | --- |
| A1 | Wall_Brick_4m | 4×4×0,5 | 300 | tuğla yüz, taş kuşak üst/alt, köşe taşı yuvası | Brick(yeni), Stone | ~120 | Z |
| A2 | Wall_TallWindow_4x8 | 4×8×0,5 | 1.200 | iki katlık sivri pencere, taş söve, tracery (2 kemer + daire), vitray düzlem (emisyon) | Stone, Brick, StainedGlass(yeni) | ~30 | Z |
| A3 | Buttress_8m | 1,2×8×2 | 500 | kademeli payanda, eğimli başlıklar | Stone | ~24 | Z |
| A4 | Pinnacle_3m | 0,8×3×0,8 | 400 | sekizgen sivri, çiçek uçlu tepe | Stone | ~30 | Z |
| A5 | RoseWindow_6m | 6×6×0,6 | 1.500 | dairesel çerçeve, 12 kollu tracery, vitray (emisyon, sarı-kırmızı) | Stone, StainedGlass | 2 (ana cephe, tiyatro tarafı) | Z |
| A6 | Balustrade_4m | 4×1×0,4 | 600 | korkuluk babaları ×8, küpeşte, taban | Stone | ~40 (cephe, tiyatro, avlu batı) | Z |
| A7 | Pediment_8m | 8×3×0,6 | 800 | üçgen alınlık, akademi arması (kabartma pusula + ∴ yok) | Stone | 3 | Z |
| A8 | Cornice_4m | 4×0,8×0,8 | 250 | profilli korniş, dişli frize | Stone | ~60 | Z |
| A9 | Spire_Central | 6×14×6 | 2.000 | sekizgen sivri kule, lucarneler, bakır tepe | Stone, CopperRoof(malzeme) | 1 | Z |
| A10 | Vault_Ceiling_4x4 | 4×1,5×4 | 600 | çapraz kaburgalı tonoz, kilit taşı | Plaster, Stone | ~40 (koridorlar) | Z |
| A11 | Wainscot_Wall_4m | 4×4×0,3 | 400 | alt yarı meşe lambri (pano çerçeveli), üst sıva, korniş | Oak(prop), Plaster | ~60 (koridor, ofis) | Z |
| A12 | Door_Double_Ornate | 2,4×3,6×0,3 | 900 | oymalı çift kanat, üst vasistas camı, pirinç kollar | DarkWood, Brass, Glass | ~12 | Z |
| A13 | Dormer_Roof | 2×2,5×2 | 400 | çatı penceresi, mini alınlık | Stone, Slate | ~16 | O |
| A14 | Cupola_Lantern | 4×6×4 | 1.500 | kubbe, fener, sütunçuklar | Stone, CopperRoof | 1 | O |
| A15 | Stair_Grand | 8×4×10 | 1.500 | iki kollu taş merdiven, demir korkuluk | Marble, Iron | 1 (giriş holü, gezilmez üst kat) | O |

Yeni dokular (Poly Haven / ambientCG, CC0, 2k — **indirme iznin gerekecek**): kırmızı tuğla (1), orman zemini
yaprak/toprak (1), ağaç kabuğu (1), yaprak kartı alfa (1), çim (1). Vitray ve bakır çatı yalnızca malzeme
(doku yok). Toplam ~40–50 MB.

---

## 4. İç mekânlar (zemin kat, gezilebilir)

Tüm koridorlar: 4 m genişlik, 5,5 m tavan, tonoz (A10), lambri (A11), meşe parke (herringbone), halı yolluk,
duvar gaz lambaları (sarı, mevcut ışık dili), her 8 m'de bir portre/büst. Işık: sarı adacıklar + karanlık aralar
(gizlilik dili korunur).

| Oda | Konum (x, z) | Boyut | İçerik (prop kodları §6) | Oynanış | |
| --- | --- | --- | --- | --- | --- |
| Amfi A | −12..12, 0..20 | mevcut | mevcut + doğu yan kapı | Prolog | K |
| Doğu kanat koridoru | 12..36, 0..20 (L) | 4 m | P1 lamba ×6, P3 portre ×4, P4 büst ×2, P6 bank ×2, P7 ilan panosu ×2, P8 radyatör ×3 | 1 muhafız (maskeden sonra), sivil yok | Z |
| Lucian'ın yatakhane odası | 30..36, 14..20 | 6×6 | P20 ranza, P21 dolap (etkileşim: maske), P22 sandık, BankerLamp, Crate(kitap yığını yerine) | **Maskeyi tak** (§8.1) | Z |
| Lenz'in ofisi (kilitli, camlı kapıdan görünür) | 12..20, 2..10 | 8×8 | P10 hoca masası, P11 sandalye, Bookshelf ×2, P12 küre, P13 yazı tahtası, P14 şömine, keman (P15) | Hikâye: boş, dağınık; bir not (O) | Z |
| Prof. Vale ofisi | 20..28, 2..10 | 8×8 | P10, P11, P16 dosya dolabı, P17 cam vitrin (radyum şişeleri parlıyor) | Hoca oturuyor (Sitting_Idle) | Z |
| Prof. Hale ofisi | 28..36, 2..10 | 8×8 | P10, P11, TeslaCoil küçük ölçek (0,4×), MachineCabinet | Hoca ayakta (FoldArms) | O |
| Toplantı salonu | 12..28, −4..2 → genişletme 12..28, −12..0 | 16×12 | P18 uzun masa, P11 ×10, P19 duvar haritası, Konkordato bayrağı (P9), BankerLamp ×4, avize (P2) | Subay + 2 hoca (Talking), diyalog kutuları (§9.4) | Z |
| Büyük Koridor (kuzey bant) | −32..32, 20..26 | 6 m | A10 tonoz, A2 iç tarafı (avluya bakan uzun pencereler), P3/P4, P5 vitrin ×2, P2 avize ×3 | 1 muhafız devriye, fenerli (C9-G3) | Z |
| Batı kanat | −32..−12, 0..20 | — | Amfi B (O) ya da öğrenci salonu (O). Z: yalnızca bir koridor + batı çıkış kapısı (A12) | — | Z (koridor) / O (oda) |
| Giriş holü + büyük merdiven | −8..8, 26 dışa çıkıntı | — | A15, avize | Görsel | O |

---

## 5. Dış alanlar

### 5.1 Antik açık hava tiyatrosu [Z]
Konum x −70..−36, z −4..30. Batıya (ormana) bakan yarım daire, yarıçap 14 m, **8 basamak** × 0,5 m (taş,
blocks + marble), ortada orkestra (Ø 10 m mermer), arkada **scaenae frons**: 6 Column_4m [K] + yeni T1 saçaklık
(entablature) + 2 kırık sütun (T2). Basamaklar Blender'da tek parça değil, **T3 tiyatro basamak segmenti**
(30°'lik dilim, ×6 dönerek). Işık: ay ışığı + 4 meşale/fener (sarı). 1 muhafız. Ortam: rüzgâr + cırcır.

| Kod | Parça | Ölçü | Üçgen | |
| --- | --- | --- | --- | --- |
| T1 | Entablature_8m (arşitrav, friz, korniş) | 8×1,5×1 | 600 | Z |
| T2 | Column_Broken (kırık sütun + düşmüş parça) | 1×2,5×1 + parça | 700 | Z |
| T3 | Theatre_Tier_Segment (30° dilim, 8 basamak, merdiven yarığı) | r 6–14 m | 1.500 | Z |
| T4 | Statue_Philosopher (kaidede pelerinli figür, basit) | 1×2,8×1 | 3.000 | O |

### 5.2 Avlu + bağımsız Saat Kulesi [Z]
Avlu z 26..56 (derinlik 30 m), x −24..44 (genişlik 68 m; doğu yarısı yeni). Güney cephe = ana binanın kuzey
cephesi (§3, 3 kat). Batı kenar: **alçak balüstrad (A6)** + arkasında orman. Doğu kenar: 1,2 m taş duvar + 2 m
demir parmaklık; arkasında şehir (aşağıda). Mevcut çeşme, kum torbası noktası, projektör, vinç korunur (konumlar
yeni plana kaydırılır).

**Saat Kulesi** (bağımsız, avlunun kuzeydoğusu, x 26..38, z 38..50, 4 m boşlukla duvarlardan ayrı):
mevcut kule iç kurgusu (zemin, iki galeri, çatı) **12×12** taban ile yeniden kurulur; dış gövde [Y]:

| Kod | Parça | Ölçü | Üçgen | |
| --- | --- | --- | --- | --- |
| K1 | ClockTower_Shell (tuğla gövde, taş köşeler, kat kornişleri, 4 cephede saat yuvası) | 12×24×12 | 4.000 | Z |
| K2 | ClockFace_4m (kadran, roma rakamları, akrep-yelkovan ayrı obje → döndürülebilir) | 4×4×0,3 | 800 ×4 | Z |
| K3 | Belfry_Spire (çan katı kemerleri, sivri çatı, bakır uç; mevcut Bell [K] içinde) | 12×12×12 | 3.000 | Z |

### 5.3 Servis Yolu [Z]
Lab'ın doğu kapısından avlunun kuzeydoğusuna: x 24..44, z 56..133, 6 m genişlik, arnavut kaldırımı. Doğuda
şehir duvarı (A1 + parmaklık), batıda kütüphane/lab dış cephesi (A1, A3). Konkordato kontrol noktası: Sandbag,
Crate ×4, Barrel ×6, Searchlight [K], P9 bayrak ×2, Poster ×6 [K], P23 sokak gaz lambası ×6, P24 askerî kamyon
(O). 1–2 muhafız. Ortam: rüzgâr + uzak şehir uğultusu (yeni sentez döngüsü S1).

### 5.4 Orman [Z]
Batıda x −140..−24, z −30..150, zemin tepeden aşağı eğimli tek mesh (yeni F7, 2–3 m dalgalı), **~160 ağaç
örneği** GPU instancing ile, sis yoğunluğu batıda artar. Oyuncu giremez (balüstrad + görünmez duvar).

| Kod | Parça | Ölçü | Üçgen | Adet | |
| --- | --- | --- | --- | --- | --- |
| F1 | Tree_Pine (gövde + 5 kat yaprak konisi) | Ø 5, 14 m | 1.500 | 70 | Z |
| F2 | Tree_Oak (gövde, 6 dal, yaprak kart kümeleri) | Ø 9, 12 m | 3.000 | 50 | Z |
| F3 | Tree_Dead (çıplak dallar) | Ø 6, 9 m | 1.200 | 20 | Z |
| F4 | Bush (yaprak kart kümesi) | Ø 2, 1,2 m | 500 | 60 | Z |
| F5 | Rock ×3 varyant | 1–3 m | 300 | 40 | Z |
| F6 | Fence_Iron_4m (dökme demir parmaklık, mızrak uçlu) | 4×2×0,1 | 400 | ~50 (orman + şehir sınırı) | Z |
| F7 | Ground_Forest (eğimli zemin, 120×180 m, 40×60 ızgara) | — | 4.800 | 1 | Z |

### 5.5 Şehir (vadide, yalnızca görünür kısım) [Z]
Doğuda x 56..160, z −20..160, zemin akademiden 12 m aşağıda → avludan bakınca **üst katlar ve çatılar** görünür
(alt katlar modellenmez, ucuz). 3 sıra halinde ~40 bina örneği, pencerelerde rastgele sarı ışık (emisyon, ışık
kaynağı değil), çatılarda Konkordato pankartları, gökyüzünde 2 projektör huzmesi (mevcut projektör VFX'i).

| Kod | Parça | Ölçü | Üçgen | Adet | |
| --- | --- | --- | --- | --- | --- |
| C1 | Townhouse_A (Viktoryen sıra ev üst yarısı, 3 kat + mansart çatı, baca) | 8×12×10 | 2.000 | 16 | Z |
| C2 | Townhouse_B (cumbalı, üçgen alınlıklı) | 8×12×10 | 2.200 | 14 | Z |
| C3 | Townhouse_C (dar, yüksek, kuleli köşe) | 6×16×10 | 2.400 | 8 | Z |
| C4 | Church_Spire (şehir katedrali kulesi, saat yok) | 10×40×10 | 3.000 | 1 | Z |
| C5 | Factory_Chimney (tuğla baca + fabrika çatısı; dumanı mevcut parçacık sistemiyle) | 20×30×12 | 2.000 | 2 | Z |
| C6 | Banner_Vertical (Konkordato pankartı, kırmızı-siyah, dişli+kılıç; Poster malzemesi) | 2×8×0,1 | 200 | 12 | Z |
| C7 | Zeppelin (uzakta, projektörlü, yavaş dönen) | 40×10×10 | 2.000 | 1 | O |

---

## 6. Yeni iç mekân prop kataloğu [Y]

| Kod | Prop | Ölçü (m) | Üçgen | Ayrıntı | Adet | |
| --- | --- | --- | --- | --- | --- | --- |
| P1 | WallGasLamp | 0,3×0,6×0,4 | 600 | pirinç kol, cam fanus (emisyon); ışık Unity'de | ~30 | Z |
| P2 | Chandelier | Ø1,4×1,2 | 2.000 | pirinç halkalar, 8 mum-ampul | ~8 | Z |
| P3 | Portrait_Frame | 1×1,3×0,08 | 300 | yaldızlı çerçeve; tuval = **yağlı boya tarzı portre dokusu** (hocalar/kurucular, Blender'da prosedürel boyalı) | ~16 | Z |
| P4 | Bust_Plinth | 0,5×1,8×0,5 | 2.500 | mermer kaide + baş büstü | ~6 | Z |
| P5 | DisplayCase | 1,5×1,8×0,6 | 1.500 | camlı vitrin, içinde pirinç aletler (sekstant, prizma, kütle) | 4 | Z |
| P6 | Bench_Corridor | 2×0,9×0,5 | 600 | meşe bank, oyma ayak | 6 | Z |
| P7 | NoticeBoard | 1,6×1×0,05 | 500 | mantar pano, kâğıtlar, bir Konkordato bildirisi | 4 | Z |
| P8 | Radiator | 1×0,7×0,2 | 600 | dökme demir peteği | 8 | Z |
| P9 | Banner_Concordat (iç mekân) | 1,2×3×0,05 | 200 | kırmızı-siyah, dişli+kılıç | 6 | Z |
| P10 | ProfessorDesk | 1,8×0,8×0,9 | 2.000 | çift çekmeceli, deri yüzey, kâğıt yığını, mürekkep, daktilo | 4 | Z |
| P11 | Chair_Wood | 0,5×1×0,5 | 500 | Viktoryen sandalye (toplantı ×10, ofis ×4) | 16 | Z |
| P12 | Globe_Stand | Ø0,6×1,1 | 800 | ahşap ayaklı küre | 2 | Z |
| P13 | Chalkboard_Small | 1,5×1×0,1 | 300 | ofis tahtası, formüller (tebeşir) | 3 | Z |
| P14 | Fireplace | 2×1,6×0,6 | 1.500 | mermer şömine, ızgara, közler (emisyon) | 2 | Z |
| P15 | Violin_Case | 0,8×0,2×0,3 | 400 | Lenz'in kemanı (açık kutu) | 1 | O |
| P16 | FilingCabinet | 0,5×1,4×0,6 | 400 | 4 çekmece, pirinç etiketler | 3 | Z |
| P17 | Vitrine_Radium | 1×1,8×0,4 | 900 | yeşil parlayan şişeler (emisyon) | 1 | O |
| P18 | MeetingTable_Long | 6×0,8×1,4 | 1.200 | koyu meşe, yeşil keçe şerit | 1 | Z |
| P19 | WallMap | 3×2×0,05 | 200 | kıta haritası + HELIOS ayna dizisi işaretleri | 1 | Z |
| P20 | BunkBed | 2×1,8×1 | 1.200 | demir ranza, yatak, battaniye | 2 | Z |
| P21 | Wardrobe | 1×2×0,6 | 800 | kapılı dolap; **içinde AXIOM pelerini askıda** (ayrı mesh, maske takılınca gizlenir) | 1 | Z |
| P22 | Trunk | 0,8×0,5×0,5 | 500 | deri kayışlı sandık | 2 | Z |
| P23 | StreetGasLamp | 0,4×4×0,4 | 800 | dökme demir direk, fener | 10 | Z |
| P24 | MilitaryTruck | 6×3×2,4 | 3.500 | 1940'lar kamyonu, branda | 1 | O |
| P25 | Carpet_Runner | 2×4 düzlem | 2 | desenli halı (doku: prosedürel) | ~10 | Z |
| P26 | Torch_Bracket (tiyatro) | 0,3×1×0,3 | 300 | demir meşale tutucu, alev VFX mevcut kıvılcım + ışık | 4 | Z |

Prop toplamı: **Z 22 · O 4** (P15, P17, P24 ve T4/A13/A14/A15/C7 ayrıca).

---

## 7. Karakterler

Mevcut kostüm hattı (Blender'da gövdeden kesilmiş parçalar → CostumeKit ile yeniden bağlama) aynen kullanılır.
Kadın gövdesi için CostumeKit'in `BoneMap/Frame` hizalaması aynı iskelet isimlerini kullandığı için çalışmalı;
**ilk iş tek bir kadın parçasıyla deneme** (risk §12).

| Kod | Karakter | Gövde | Parçalar (yeni [Y] / mevcut [K]) | Esin | Adet | |
| --- | --- | --- | --- | --- | --- | --- |
| H1 | Lucian (maskesiz) | Male | STUDENT kostümü [K], koyu saç [K] | — | oyuncu | Z |
| H2 | AXIOM | Male | AXIOM kostümü [K] — yatakhanede giyilir | — | oyuncu | Z |
| H3 | Prof. Albrecht **Lenz** | Male | [Y] dağınık beyaz saç (hacimli, kafaya rijit), [Y] gür bıyık, [Y] hırka + yamalı tüvit ceket, [K] pantolon, [Y] yuvarlak gözlük (O) | Einstein | 1 | Z |
| H4 | Prof. Marguerite **Vale** | Female | [Y] yüksek yakalı bluz, [Y] baldıra kadar A-kesim etek, [Y] kısa ceket, [K] Hair_Buns | Marie Curie | 1 | Z |
| H5 | Prof. Ignatius **Hale** | Male | [Y] üç parça takım (yelek + ceket + papyon), [K] Hair_SimpleParted (siyah), [Y] ince bıyık | Nikola Tesla | 1 | Z |
| H6 | Prof. Ewan **Marsh** | Male | H5 takımı [Y'nin rengi], [K] Hair_Beard (gür sakal) | James Clerk Maxwell | 1 | Z |
| H7 | Dekan Cornelius **Archer** | Male | [Y] akademik cübbe (dize kadar), [K] Hair_Beard (beyaz), favori | Lord Kelvin | 1 | O |
| H8 | Kız öğrenci | Female | [Y] akademi ceketi (kadın kesim), [Y] pliseli diz eteği, [Y] diz çorabı, [K] ayakkabı, [K] Hair_Long / Hair_Buns; 2 renk (lacivert/bordo) | — | 4 | Z |
| H9 | Kütüphaneci | Female | [Y] hırka + uzun etek (H4 eteği farklı renk), [K] Hair_Buns, gözlük | — | 1 | O |
| H10 | Muhafız – kaputlu | Male | [K] GUARD + [Y] diz boyu yün kaput (palto), kemer | — | 4 | Z |
| H11 | Muhafız – çavuş/subay | Male | [K] GUARD − miğfer + [Y] siperlikli kasket (kırmızı bant), [Y] çapraz kemer | — | 2 | Z |
| H12 | Muhafız – fenerli | Male | H10 + [Y] gaz feneri (sağ ele rijit) + Idle_Lantern animasyonu, fener ışığı (küçük nokta ışık) | — | 2 | Z |
| H13 | Muhafız – gaz maskeli (lab) | Male | [K] GUARD + [Y] gaz maskesi (kafaya rijit) | — | 3 | O |
| H14 | Albay **Kessler** | Male | [Y] diz boyu siyah deri palto, [Y] subay kasketi, [Y] monokl, [K] kol bandı | — | 1 | Z |
| H15 | Clara | Female | H8 kostümü, kızıl saç (Hair_Long), prologda adlandırılır | — | 1 | Z |

Yeni kostüm parçası sayısı: **Z ≈ 16 · O ≈ 5**. Sivil toplam: 10 → ~17 (4 hoca, 4 kız öğrenci, mevcut 9 + 1 hademe).
Muhafız toplam: 9 → 12 (yeni: doğu koridor 1, büyük koridor 1, tiyatro 1, servis yolu 1, kulenin dışı −1).

---

## 8. Oynanış ve hikâye değişiklikleri

### 8.1 Maskenin takılması (yeni anahtar an) [Z]
Prolog ve doğu koridoru boyunca Lucian **öğrenci üniformasıyla** (H1). Yatakhanede dolaba (P21) "PUT ON THE MASK"
(E basılı): kamera 2 sn yakın plan (Timeline'sız, mevcut kesme kamerası mantığı), kıyafet değişir (oyuncu
modelinde iki kostüm grubu hazır, biri kapanır biri açılır), sol gözde ∴ parlar, müzik katmanı "Tense"e geçer,
hedef ilerler. Maskesizken: sınıf arkadaşları ve hocalar onu tanır (Classmate profili); muhafızlar yine şüphelenir
(sokağa çıkma yasağı). Maskeliyken: tüm siviller onu yabancı görür (öğrenci profili).

### 8.2 Hedef zinciri (yeni) [Z]
00 merceği al → 01 yatakhaneye git, maskeyi tak → 02 hocalar koridorundan fark edilmeden geç, batı kapıya ulaş →
03 antik tiyatroyu geç, avlunun batı kapısından gir → 04 kapı vinci → 05 kütüphaneye gir → 06 notlar (3) →
07 arşiv anahtarı → 08 arşivi aç → 09 sürgü → 10 laba gir → 11 sigorta → 12 panel kapı → 13 kondansatör →
14 servis yolundan avluya dön → 15 saat kulesine gir → 16 planlar → 17 yayın → 18 çatıdan kaç.
Checkpoint'ler: amfi, yatakhane (maskeden sonra), avlu, kütüphane, lab, servis yolu, kule.

### 8.3 NPC yerleşimi
Hocalar: Vale ofisinde oturur; Hale ve Marsh toplantı salonunda subayla (Talking); Lenz yalnızca prologda.
Hocalar sivil AI kullanır (yeni "Professor" profili: daha yavaş fark etme, kaçmak yerine "Cower"). Kız öğrenciler
amfi (2) ve kütüphanede (2). Fenerli muhafızlar büyük koridor ve tiyatroda (karanlık alanlar, fener = görünür tehdit).

### 8.4 Etkilenen sistemler
Seviye kurucuları (yeni: MainBlockBuilder, TheatreBuilder, ServiceWalkBuilder, ClockTowerShell, ForestBuilder,
CityBuilder; değişen: CourtyardBuilder, TowerBuilder konumu, ObjectiveSetupTool, GuardSetupTool, CivilianSetupTool,
LabGameplayBuilder çıkış kapısı, AmbienceSetupTool bölgeleri, ışık kurucuları), NavMesh, occlusion, prolog
(Lucian'ın masa konumu değişmez).

---

## 9. Metinler (B2 İngilizce, akademik terimler korunur)

Kural: kısa cümleler (≤ 16 kelime), bir cümlede bir talimat, terimler korunur (focal length, resonance,
capacitor, frequency), ilk geçtiği yerde basitçe açıklanır.

### 9.1 Hedefler
| # | Metin |
| --- | --- |
| 00 | Professor Lenz left something in your book. Pick it up from your desk. |
| 01 | Go to your dormitory room at the end of the east corridor. Tonight, Lucian becomes AXIOM. |
| 02 | Cross the professors' corridor without being seen. Leave through the west door. |
| 03 | Cross the old open-air theatre. Enter the courtyard through the west gate. |
| 04 | The Library gate is locked. Release the gate winch in the east arcade. |
| 05 | Enter the Great Library. |
| 06 | Find Professor Lenz's hidden notes: one on his desk, two on the reading galleries upstairs. |
| 07 | The archivist on the gallery carries the archive key. Knock him out from behind, or use the Mesmer Lens on him. |
| 08 | Unlock the archive door under the north gallery. |
| 09 | Pull the bolt release at the back of the archive. It opens the Laboratory wing. |
| 10 | Enter the Laboratory wing. |
| 11 | A magnetic lock seals the capacitor hall. Cut the power at the fuse box on the west wall. |
| 12 | The lock has no power now. Open the panel door before the guards switch it back on. |
| 13 | Overload the HELIOS capacitor at its console. Then get away before it blows. |
| 14 | Leave by the east service door. Follow the outer wall back to the courtyard. |
| 15 | Get into the Clock Tower. |
| 16 | Climb to the first gallery and take the HELIOS plans. |
| 17 | Broadcast the manifesto from the radio under the clock face. Every guard will hear it. |
| 18 | The general alarm is ringing. Climb to the roof and escape. |

### 9.2 Lenz'in dersi (prolog, yeni sıra; toplam ~40 → ~50 sn)
1. "Good evening, everyone. Tonight we talk about light and sound."
2. "Light travels in straight lines, until a lens bends it. A convex lens collects the light at one point: the focal point."
3. "On the board: one over f equals one over u plus one over v. f is the focal length."
4. "Sound is a wave, too. Every object has a natural frequency. If you hit it at that frequency, it rings. We call this resonance."
5. "A small sound, at the right frequency, can travel very far. Remember that."
6. "The board, please. Copy it down. One day you will need every line of it." (kontroller tahtada)
7. KESSLER: "Professor Lenz. Your lecture is over."
8. LENZ: "Colonel. Optics is not a crime."
9. KESSLER: "Resonance is. The laboratory needs your hands, Professor. Now."
10. LENZ (quietly): "Page forty-two, Lucian. Look through it. Reason cannot be chained."
11. CLARA: "Lucian... what did he leave in your book?"

### 9.3 Lenz'in notları (okununca ekranda, yeni NoteView) [Z]
1. Desk: "HELIOS is not a lamp. It is a weapon. Mirrors focus sunlight, and a capacitor stores the energy. Without the capacitor, the mirrors are useless."
2. West gallery: "The capacitor sits behind a magnetic lock. A magnetic lock needs power. No power, no lock."
3. North gallery: "If the capacitor charges too fast, it overloads. Kessler's men call that a failure. I call it a chance."

### 9.4 Toplantı salonu diyaloğu (yaklaşınca, diyalog kutusu) [Z]
- OFFICER: "The Concordat does not ask twice. HELIOS will be ready in a week."
- PROF. HALE: "The capacitor cannot hold that much charge. It will burn."
- OFFICER: "Then make it hold, Professor. Or we find someone who can."
- PROF. MARSH: "Without Lenz, nobody here understands the optics."

### 9.5 Diğer
Etkileşim yazıları aynı kalır, yenileri: "PUT ON THE MASK", "READ NOTE". Kara tahta: kontroller (mevcut) +
ders formülü (mevcut tebeşir çizimleri). Kontroller sayfası değişmez.

---

## 10. Fazlar

> **22 Aralık:** R1–R5 bitti. R6'dan önce `docs/INNOVATION_PLAN.md` (I1–I12, P1–P4) yapılır.

| Faz | Tarih | İçerik | Kabul ölçütü |
| --- | --- | --- | --- |
| **R1 – Kabuk ve yol** [Z] | 22–23 Ara | Yeni harita greybox'ı mevcut kit ile: doğu kanat, yatakhane, ofisler, toplantı, büyük koridor, batı çıkış, tiyatro (basit kutu basamaklar), genişletilmiş avlu + bağımsız kule konumu, servis yolu. Hedef zinciri + metinler (§9) + NoteView. Maske anı (§8.1). Muhafız/sivil yeniden yerleşim. NavMesh + yol kontrolleri | Baştan sona tüm yol `PathComplete`; her hedef debug'la tamamlanabiliyor; maske değişimi Play'de görülüyor |
| **R2 – Mimari** [Z] | 23–24 Ara | Blender ajanları (2 ajan): A1–A12 + T1–T3 + K1–K3. Kurucular modülleri yerleştirir; 3 katlı kuzey cephe, gül pencere, sivri kule | Seviye çekimleri: cephe 3 kat, katedral silueti, avludan kule bağımsız |
| **R3 – İç donatım** [Z] | 24 Ara | Blender ajanları (3 ajan): P1–P14, P16, P18–P23, P25–P26. Odalar §4'teki listeye göre döşenir; ışıklar (sarı adacıklar) | Her oda için bir seviye çekimi; konsol temiz; kare bütçesi tutuyor |
| **R4 – Orman ve şehir** [Z] | 25 Ara | 2 ajan: F1–F7, C1–C6, yeni dokular (izinle). Kurucular örnekler, sis ve ışık ayarı | Avlunun bir yanından orman, öbür yanından şehir görünüyor; CPU ≤ 10 ms, GPU ≤ 9 ms |
| **R5 – Karakterler** [Z] | 25–26 Ara | Kadın gövde testi → H3, H4, H5/H6, H8, H10–H12, H14 kostümleri; NPC çeşitlendirme; hoca profili | Portre çekimleri (ön/arka) her karakter için; yürürken kumaş kopmuyor |
| **R6 – Dondurma** | 27 Ara | Denge (yeni bölgeler), performans ölçümü, occlusion yeniden pişirme, **Windows build denemesi**, README, video | Build açılıyor; 3 tam oyun testi (sen) |
| **Teslim** | 28 Ara | Son build, demo provası | — |

Paralellik: R2 ve R3 Blender'da çalışırken Unity tarafında R1'in kurucuları ve metinler ilerler (aynı dosyalara
dokunmadan). Blender'da aynı anda en fazla 3 ajan.

---

## 11. Üretim özeti (ne kadar korunuyor, ne kadar yeni)

| | Korunan [K] | Yeni zorunlu [Z] | Yeni opsiyonel [O] |
| --- | --- | --- | --- |
| Mimari modül | 19 | 12 (A1–A12) + 3 tiyatro + 3 kule | 3 (A13–A15) |
| Prop | 22 | 22 | 4 (+T4) |
| Doğa | 0 | 7 | 0 |
| Şehir | 0 | 6 | 1 |
| Doku | 7 + HDRI | 5 (indirme) | 0 |
| Kostüm parçası | 4 set | ~16 parça | ~5 parça |
| Gövde / saç | 1 / 0 | +1 gövde, 6 saç (paketten, indirme yok) | — |
| Ses | hepsi | 1 sentez döngüsü (şehir uğultusu) | — |
| Sistem kodu | hepsi | NoteView, CostumeSwitch, ProfessorProfile, yeni kurucular | — |

Toplam yeni model: **~70 (zorunlu)**. Blender ajan oturumu başına ~5 model → ~14 ajan oturumu, 3'er 3'er.

---

## 12. Riskler ve kesme sırası

| Risk | Olasılık | Önlem |
| --- | --- | --- |
| Süre yetmez | Yüksek | Kesme sırası aşağıda; R1 her durumda bitirilir (oynanabilir yeni yol) |
| Kadın gövdesi CostumeKit ile uyumsuz | Orta | R5'in ilk işi tek parça testi; olmazsa kadın karakterler erkek gövde + saç/etek ile değil, **kesilir** (H4/H8/H9/H15 → opsiyonel) |
| Etek/palto deformasyonu (bacaklarda gerilme) | Orta | Etek ve paltoda kalça/uyluk ağırlığı, diz boyunda kesik; yürüyüşte portre testi |
| Bellek (Blender + Unity) | Orta | ≤ 3 ajan, her oturum sonu kaydet, ağır görsel kontrol yok |
| Build hâlâ denenmedi | Yüksek | R6 başında build; bellek için Blender kapalı |
| Kare bütçesi aşılır | Düşük | Orman/şehir sis arkasında, GPU instancing, occlusion; ölçüm her fazda |

**Kesme sırası (zaman daralırsa önce bunlar gider):** C7 zeplin → A14 kubbe, A13 çatı pencereleri, A15 büyük
merdiven → P24 kamyon, P15, P17 → H13 gaz maskesi, H9 kütüphaneci, H7 dekan → Hale ofisi → batı kanat odası →
tiyatro heykeli T4 → toplantı diyaloğu (yalnızca görsel kalır) → üst kat cephe detayları (A2 yerine Wall_Window).
**Hiçbir koşulda kesilmeyen:** yeni yol (R1), maske anı, B2 metinler, orman + şehir silueti, bağımsız saat kulesi.

---

## 13. Senin kararın gereken noktalar

1. Teslim tarihi sabit (28 Aralık) olduğu için bu plan Faz 4'ün kalan cilasını ve Faz 5'i 27 Aralık'a sıkıştırıyor. Kabul ediyor musun?
2. §3'teki 5 doku (Poly Haven / ambientCG, CC0, ~50 MB) için indirme izni.
3. Hocaların gerçek bilim insanlarından **esinlenmiş kurgusal isimler** (Lenz–Einstein, Vale–Curie, Hale–Tesla, Marsh–Maxwell, Archer–Kelvin) uygun mu, yoksa başka isimler mi?
