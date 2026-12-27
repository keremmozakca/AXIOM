# AXIOM — Geliştirme yol haritası

Son güncelleme: 22 Aralık 2026. Tasarımın kaynağı `docs/GDD.md`, asset kaynakları `docs/ASSET_PLAN.md`.
Bu belge **hangi işin hangi sırayla** yapılacağını söyler. Her oturum buradaki sıradaki adımla başlar.

> **Güncel sıra (22 Aralık):** Faz 1–4 ve `docs/REDESIGN_PLAN.md` R1–R5 bitti. Şimdi `docs/INNOVATION_PLAN.md` içindeki
> **I1 → I12** ve **P1 → P4** yapılır. R6 / Faz 5 (build, README, video) bunlardan **sonra**, 27 Aralık öğleden sonra başlar.
> Aşağıdaki "Şu an neredeyiz" tablosu 19–20 Aralık'ın durumudur.

## Çalışma kuralları

1. **Sıra bozulmaz.** Bir faz bitmeden sonrakine geçilmez. Araya giren fikir bu belgenin uygun fazına yazılır.
2. **Önce oyunun tamamı, sonra güzelleştirme.** Önce baştan sona oynanabilen bir oyun (5 bölge, görevler, zafer),
   sonra görsel kimlik, en son cila. Böylece her an teslim edilebilir bir oyun olur.
3. **Yeni bölgeler gri kutu değil, gerçek mimari kitle kurulur.** Kit bir kez yapılır; her bölge onunla kurulur.
   Aynı işi iki kez yapmayız.
4. **Her adımın bitti tanımı var:** Play'de test, temiz Console, commit. Fazların sonunda Windows build.
5. **Steam hedefi:** Bundan sonra yalnızca ticari kullanıma izin veren assetler (CC0, CC BY, Asset Store EULA).
   "Ticari olmayan" ya da "satılamaz" lisanslar (ör. CMU mocap paketi) kullanılmaz.

## Şu an neredeyiz

| Alan | Durum |
| --- | --- |
| Oyuncu ve kamera | Bitti: yürüme, koşma, çömelme, zıplama, Cinemachine omuz kamerası, çarpışma |
| Muhafız AI | 10 durum (Devriye, Nöbet, Dinleme, Şüphelenme, Araştırma, Kovalama, Saldırı, Arama, Sersemleme, Emir altında) + Baygın; görüş, duyma, telsiz, ekip kuralı, odaya giriş tepkisi, ceset bulma |
| Sivil AI | 6 durum (Rutin, Fark etme, Kaçış, İhbar, Siper alma, Sakinleşme); muhafızla aynı görüş/duyma; ihbar telsiz kanalından. Amfi'de 6, Kütüphane'de 4 sivil (2.2 bitti) |
| Aletler | Akustik Rezonatör, Volta Tuzağı (yere kurulur, panelli kapıyı açar), takedown; alet seçimi 1–3 / tekerlek / D-pad ve HUD alet çarkı (2.4). Eksik: Mesmer Lensi |
| Bölgeler | Beş bölge de gotik kitle kuruldu: Amfi, Avlu, Büyük Kütüphane, Laboratuvar Kanadı, Saat Kulesi (1.1–1.6 bitti) |
| Görev ve zafer | Görev sistemi, E ile etkileşim, bölge kapıları, genel alarm, çatıdan kaçış ve gazete manşetli zafer ekranı (süre, alarm sayısı, bayıltma, alet, Ghost / Strategist / Brute) — Faz 1 bitti |
| Görsel | Gece ışığı, sis, post-processing, ışık gizlilik ilişkisi. Gotik mimari kit (PBR taş, sıva, ahşap, vitray). AXIOM kostümü (maske, ∴, yaka, pelerin, lacivert üniforma; 3.1), Konkordato muhafızı (yün üniforma, miğfer, kol bandı, cop, tabanca; 3.2), öğrenciler (iki renk) ve hademe (3.3), Lenz (tüvit ceket, beyaz saç) ve Kessler (siyah deri, siyah miğfer, kırmızı kol bandı; 3.7). Blender prop seti (3.4): 22 model, kitaplıklar, okuma masaları, yeşil lambalar, kürsüler, sıralar, kara tahta, kum torbaları, sandık, projektör, çeşme, afişler, Tesla bobini, kondansatör, tezgâh, makine dolabı, sigorta kutusu, telsiz konsolu, çan. VFX ve geri bildirim (3.5): rezonatör ses halkaları, Volta arkı ve kıvılcımlar, toz, Tesla kıvılcımları, kütüphanede toz zerreleri, hasar ve patlamada Cinemachine Impulse sarsıntısı. Mesmer Lensi (3.6): Q / RB, 3 kullanım, 15 m, göz teması (muhafız seni görüyor ama alarm vermemiş), her NPC'ye bir kez; emirler Kapıyı aç (arşivci), Şurada ara (nişan alırken), Unut ve uyu; Emir altında durumu, altın ∴ hedef halkası, sol gözde ∴, HUD emir yazısı. Prolog (3.7): 40 sn Timeline (dört sabit kamera, diyalog kutuları, NavMesh üzerinde yürüyen Lenz, Kessler ve muhafız), kara tahtada tebeşirle kontroller, Enter ile atlama; Mesmer Lensi Lenz'in kitabından alınır (hedef 00) |
| Ses | Efektler, mixer, ayarlar, alarm seviyesine bağlı müzik. Eksik: ortam sesi, replikler |
| Menü ve HUD | Ana menü, duraklatma, ayarlar, game over, can, şarj, takedown istemi, şüphe göstergesi |
| Build | İlk Windows build alındı (28 Aralık, 1.0.0); demo zafere kadar oynadı |

## Faz 1 — Baştan sona oynanabilir oyun (hedef: 20 Aralık akşamı)

| # | Adım | Bitti sayılması için |
| --- | --- | --- |
| 1.1 | **Gotik mimari kiti:** 4 × 4 m modüller (duvar, pencereli duvar, sivri kemerli kapı, sütun, zemin, tavan, merdiven, korkuluk), CC0 taş ve ahşap dokular, URP materyaller, Unity prefabları | Kit bir test sahnesinde dizili; ölçü 1 birim = 1 m; NavMesh temiz bake ediliyor |
| 1.2 | **Amfi ve Avlu'yu kitle yeniden kur** | Oynanış ve muhafız rotaları aynı; gri kutu kalmadı |
| 1.3 | **Görev ve etkileşim altyapısı:** `IInteractable` (E ile), `ObjectiveManager` + görev SO'ları, HUD'da sol üstte daktilo efektli görev metni, görev bitince açılan bölge kapıları | Avlu'da bir görev → kapı açılır → yeni görev metni |
| 1.4 | **Bölge 3, Büyük Kütüphane:** raflar, üst galeri, masa lambası ışık adacıkları, Lenz'in notları (görev), arşiv kapısı (anahtar bir muhafızda), 2 muhafız | Notları topla → arşivden geç → Laboratuvar kapısı açılır |
| 1.5 | **Bölge 4, Laboratuvar Kanadı:** sigorta kutusu (30 sn karartma, bir muhafız gelip tekrar açar), panelli kapı, kondansatör sabotajı (E basılı), 3 muhafız | Karartma → sabotaj → kule kapısı açılır |
| 1.6 | **Bölge 5, Saat Kulesi:** merdivenler, HELIOS planları, yayın konsolu → genel alarm (60 sn, tüm muhafızlar kuleye), çatıda kaçış noktası | Yayın → alarm altında kaçış → zafer |
| 1.7 | **Zafer ekranı:** süre, fark edilme sayısı, kullanılan aletler, unvan (Ghost / Strategist / Brute) | Ana menüden başlayıp zafere kadar kesintisiz tam tur |

## Faz 2 — Eksik çekirdek mekanikler (hedef: 21 Aralık sabahı, demodan önce)

| # | Adım | Bitti sayılması için |
| --- | --- | --- |
| 2.1 | `GuardBrain`'i böl (249 satır). Algı ve hareket yardımcıları ayrı sınıflara | Davranış aynı, dosyalar < 250 satır |
| 2.2 | **Sivil AI (6 durum):** Rutin, Fark etme, Kaçış, İhbar, Siper alma, Sakinleşme; `CivilianProfile` SO; ihbar telsiz kanalını kullanır. Amfi'ye 6, Kütüphane'ye 4 sivil | Sivil AXIOM'u görür → muhafıza koşar → muhafız araştırmaya gelir |
| 2.3 | **Volta Tuzağı + Sersemleme durumu:** yere kurulur, giren muhafız 5 sn yere çöker; panelli kapıyı açar | Muhafız tuzağa basar → Sersemleme → Araştırma |
| 2.4 | **Alet seçimi:** 1–3 / tekerlek / D-pad, HUD'da alet çarkı | Rezonatör ↔ Volta arasında geçiş |
| 2.5 | **İlk Windows build** + Player.log + FPS ölçümü | Build ana menüden zafere kadar oynanıyor, Console temiz |

**21 Aralık demosunda gösterilecek:** ana menüden zafere kadar 5 bölgenin tamamı, muhafız ve sivil AI, Rezonatör,
Volta, takedown, karartma, katmanlı müzik, Windows build. Karakterler hâlâ kıyafetsiz olabilir.

## Faz 3 — Görsel kimlik ve his (22–25 Aralık)

| # | Adım |
| --- | --- |
| 3.1 | **AXIOM:** siyah yüksek yakalı pelerin, beyaz porselen maske, alnında altın ∴, lacivert üniforma (Blender, Quaternius gövdesi) |
| 3.2 | **Konkordato muhafızı:** gri yün üniforma, kurgusal miğfer, kırmızı kol bandı, cop ve tabanca |
| 3.3 | Öğrenci (2 renk), hademe, Lenz, Kessler |
| 3.4 | **Prop seti:** sıralar, kürsü, kara tahta, kitap rafları, yeşil lambalar, kum torbaları, projektör, Tesla bobini, kondansatör, saat kadranı, propaganda afişleri |
| 3.5 | **VFX ve geri bildirim:** rezonatör ses halkası, Volta arkı, kıvılcım ve toz, hasar ve patlamada kamera sarsıntısı |
| 3.6 | **Mesmer Lensi + Emir altında durumu:** göz teması, tek emir, sol gözde altın ∴ halkası |
| 3.7 | **Prolog (Timeline):** Lenz'in son dersi, Kessler'in baskını, kara tahtada kontroller, kısa diyalog kutuları |

## Faz 4 — Cila (25–27 Aralık)

Yeni özellik sınırı 27 Aralık öğlene kaydı (`docs/INNOVATION_PLAN.md` §5).

- Ortam sesi (rüzgâr, saat kulesi, Tesla uğultusu), muhafız replikleri (Piper TTS), ana menüde "Lament".
- Ayarlar: fare hassasiyeti, Y ekseni ters, kalite. Duraklatma menüsünde Kontroller sayfası.
- Denge: görüş, şüphe, hasar ve şarj değerleri; baştan sona en az 3 tam oyun testi.
- Performans: Profiler'da 60 FPS, baked lighting, occlusion culling. İki günde bir build.

## Faz 5 — Teslim (27–28 Aralık)

- 2–3 dakikalık oynanış videosu (GDD'deki rubrik tablosunun "gösterilecek an" sütununun hepsi).
- README: kontroller, rubriğe eşlenmiş özellikler, tüm krediler, Profiler ekran görüntüsü.
- Son build ve demo provası (GDD "Demo hazırlığı" listesi).

## Faz 6 — Steam (ders bittikten sonra, Ocak 2027 ve sonrası)

- Lisans denetimi: her asset ticari kullanıma uygun mu, tüm CC BY kredileri oyun içi Credits ekranında.
- İçerik: daha uzun bölümler, Mekanik Av Köpeği, Duman Şişesi, epilog, kayıt sistemi.
- Platform: çözünürlük ve görüntü ayarları, gamepad testleri, Türkçe dil seçeneği (Almanca I12'de ekleniyor).
- Dış oyun testleri, mağaza sayfası görselleri ve fragman, Steamworks kaydı (Steam Direct ücreti).

## Süre sıkışırsa kesilecekler (alttan başlayarak)

1. Prolog Timeline sahnesi → yerine kara tahta + diyalog kutusu.
2. Lenz ve Kessler modelleri (Kessler yalnızca hoparlör sesiyle var).
3. Mesmer'in emirleri yalnızca *Şurada ara*.
4. Laboratuvar'daki panelli kapı (yalnızca sigorta kutusu ve kondansatör kalır).

Kesilmeyecekler: sivil AI, 5 bölge ve zafer, Rezonatör, takedown, Volta, build.
