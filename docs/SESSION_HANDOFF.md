# Yeni oturum devir promptu

Bu dosyanın tamamını (aşağıdaki çizginin altını) yeni Claude Code oturumuna ilk mesaj olarak yapıştır; GDD'yi de ekle.
Son güncelleme: 18 Aralık 2026, origin/main = 4f15470 (+ bu dosyanın commit'i).

---

AXIOM: Theorem of Rebellion projesine yeni bir oturumda devam ediyoruz. Önce bağlamı yükle, sonra bana kısa bir durum
özeti ver ve sıradaki işi sor; ben "başla" demeden kod yazma.

## Önce bunları oku (sırayla)
1. `CLAUDE.md`: kesin kurallar (Türkçe konuş; kod, yorum ve commit İngilizce; sahne objeleri edit modda; MenuItem
   araçları; ayarlar SO'larda; event ile iletişim; öğretme modu; git akışı).
2. `docs/GDD.md`: özellikle "Rubrik eşleştirme", "Teknik mimari ve Claude Code kuralları", "Sanat yönü ve asset
   üretim hattı" ve "Olmazsa olmaz" listesi.
3. `docs/ASSET_PLAN.md`: ücretsiz asset araştırmasının sonucu. Hangi asset nereden gelecek, lisanslar, LFS bütçesi,
   Blender'da neyin yapılacağı ve uygulama sırası. **Görsel işlerde tek kaynak bu.**
4. `docs/DEVLOG.md`: tarihli iş kaydı.
5. `.claude/settings.json`: izinler. Library/, Temp/, obj/ okunmaz; force push ve reset --hard yasak.

## Benim hedefim ve önceki oturumlardan öğrenilenler
- Mekanik altyapı oturdu ama oyun "oyun gibi hissettirmiyordu": her şey placeholder'dı ve hep bir yerlerde sıkıntı
  varmış gibi geliyordu. Artık hedef **gerçekten kaliteli, oynaması iyi hissettiren bir oyun**: mekaniği de görseli de
  sesi de birlikte ilerlet.
- Asset stratejisi: önce ücretsiz ve tarzı bozmayan asset'ler (araştırma bitti, `docs/ASSET_PLAN.md`), eksikler
  **Blender MCP ile senin üretmen** (özgünlük için), en kötü ihtimalle Meshy vb. ücretsiz kota.
- Çalışma beklentilerim:
  - Bir şeyi "çalışıyor" demeden önce **Play'de gerçekten dene**; göremediğin kısmı açıkça "test edemedim" diye yaz.
  - Küçük adımlar, her adımda commit, sonunda kısa Türkçe öğretici açıklama (demoda anlatabilmem için).
  - Bir karar gerçekten benimse tek soru sor; gerisinde makul varsayımla ilerle ve söyle.
  - Lisans ve kredi takibini kaçırma (README Credits tablosu).

## Şu ana kadar bitenler (hepsi pushlu)
- Kurulum, layer'lar, klasörler; oyuncu kontrolcüsü + Cinemachine 3 kamera; Amfi + Avlu greybox'ı ve NavMesh.
- Muhafız AI'ı: görüş, duyma, şüphe, telsiz; GuardBrain + 6 durum (Patrol, Suspicious, Investigate, Chase, Attack,
  Search); Avlu'da 2 muhafız. Profil: `Data/Guards/GuardProfile_Concordat.asset`.
- Oyun durumu: GameStateManager, ileriye dönük checkpoint'ler, HUD (sağlık, hasar flaşı, şüphe göstergesi),
  Pause / Game Over / Main Menu.
- Hasar ayarı: aimTime 0.8 s, isabet 2 m'de %70 → 12 m'de %30, engageRange 8 m.
- Akustik Rezonatör: GadgetData SO, GadgetBelt, ResonatorThrower (RMB/LT nişan, LMB/RT atış), ThrowTrajectory,
  AcousticResonator, Pickup, GadgetChargesView; 4'lü kapalı havuz `Pools/ResonatorPool`, Avlu'da 2 pickup.
- **Bu oturumda (18 Aralık):**
  - 5 ajanla ücretsiz asset araştırması → `docs/ASSET_PLAN.md`.
  - Blender 5.3 + `uv` + "MCP for Blender" eklentisi kuruldu; proje kökünde `.mcp.json` (git'te yok, makineye özel).
  - **Animasyonlu karakterler:** Quaternius Universal Base Characters (erkek gövde) + Universal Animation Library 1 ve 2
    (CC0, in-place) Humanoid olarak içe aktarıldı. `PlayerAnimator` (Speed, Crouch, Grounded + 0.15 s tolerans, Jump)
    ve `NavAgentAnimator` (Speed = agent'ın yatay hızı). `AC_Player` / `AC_Guard` controller'ları.
  - Blend eşikleri kliplerin ölçülen kök hızları: walk 0.97, jog 5.36, sprint 8.25, crouch walk 0.75 m/s.
    Oyun hızı en hızlı klibi aşarsa o klip hızlanır (crouch walk ×1.87).
  - Geçici görünüm: düz palet materyalleri (oyuncu #1E2130, muhafız #5A6068); kıyafetler Blender'da gelecek.
  - Play testi: oyuncu idle + çömelme ve muhafız devriye yürüyüşü doğrulandı. **Oyuncunun yürüme/koşma geçişi ve
    zıplaması görsel olarak doğrulanmadı.** Oyuncu yürüyüşü (2.6 m/s) walk ile jog arasında karışıyor; kötü
    görünürse `walkSpeed` 2.0'a indirilebilir.

## Editor menü araçları (AXIOM > Setup)
1. Run Full Project Setup
2. Build Player and Camera (Academy) — animasyonlu gövde hazırsa onu kullanır
3. Build Academy Level (Amphitheatre + Courtyard + Library)
4. Place Guards (Courtyard + Library) — muhafız prefab'ını animasyonlu gövdeyle kurar
5. Build Game State, HUD and Menus (Academy)
6. Build Main Menu Scene
7. Add Acoustic Resonator (Academy)
8. Build Animated Characters (Academy) — import ayarları, controller'lar, oyuncu gövdesi, 4'ü yeniden çalıştırır
   (tekrar çalışırsa blend tree'de elle yapılan eşik/timeScale ayarları sıfırlanır)
9. Build Lighting and Atmosphere (Academy)
13. Add Music (Academy + Main Menu) — muhafız listesini de günceller
14. Add Objectives and Gates (Academy) — görevler, kapılar, notlar, anahtar, HUD görev metni
15. Rebuild Academy Zones and Rewire — 3, 4, 5, 9, 13, 14, 16'yı sırayla çalıştırır (tüm bölgeler)
16. Add Victory Screen (Academy) — zafer ekranı ve RunStats
17. Place Civilians (Amphitheatre + Library) — sivil profil, prefab, rotalar, güvenli noktalar
18. Add Volta Trap (Academy) — Volta verisi, 2'lik havuz, oyuncu yerleştirici, muhafız Recover geçişi
19. Add Gadget Selection (Academy) — 1–3 / tekerlek / D-pad eylemleri ve HUD alet çarkı
20. Dress AXIOM (Costume) — Blender kostümünü (AXIOM_RawAssets/blender/AXIOM_Costume.blend) oyuncunun iskeletine bağlar

Debug (yalnızca Play'de): `AXIOM/Debug/Teleport/...`, `Complete Current Objective`, `Knock Out Archivist`,
`Teleport To Archivist`, `Stun Nearest Guard`, `Log All NPC States` (demo: her durum değişimi Console'a). Zafer: son görev (çatıdan kaçış) bitince GameStateManager Victory'ye geçer ve 16. adımın kurduğu gazete ön sayfası (VictoryView + RunStats) açılır.

Yardımcılar: `Editor/EditorAssetUtils.cs` (LoadOrCreate, LoadOrCreateLitMaterial, FindOrCreateRoot/Child, GetOrAdd,
Wire, SetInt), `Editor/UI/UiKit.cs`, `PlayerSetupTool.ActionRef("Action")`,
`Editor/Characters/` (CharacterAnimationImport.LoadClip, CharacterModelKit.AddModel / CharacterLook,
CharacterAnimatorBuilder, CharacterSetupTool.ApplyPlayerBody). Kalıp: araç sahneyi açar, objeleri bulur ya da
oluşturur, bağlar, sahneyi kaydeder.

## Önemli dosyalar
- Sahneler: `Assets/_Project/Scenes/Academy.unity`, `MainMenu.unity` (YAML'ı elle düzenleme).
- Input: `Data/Input/InputSystem_Actions.inputactions` (Player map: Move, Look, UseGadget, Interact, Crouch, Jump,
  Previous, Next, Sprint, Pause, Aim).
- Events: `Data/Events/NoiseChannel.asset`, `GuardAlertChannel.asset`. NoiseEvent(Position, Radius, Type, Source).
- Interface'ler: `IDamageable`, `INoiseListener` var; `IInteractable`, `IStunnable`, `ICommandable` henüz yok.
- Karakter art: `Art/Models/Characters/Base/`, `Art/Animations/Quaternius/` (içe aktarılmış ama kullanılmayan hazır
  klipler: OverhandThrow, Melee_Hook, Pistol_Idle_Loop / Aim_Neutral / Shoot, Hit_Chest / Head / Knockback, Death01,
  Interact, Idle_Talking_Loop, Sitting_Idle_Loop, Idle_FoldArms_Loop, Idle_Lantern_Loop, LayToIdle, Punch_Cross,
  Jump_Land), `Art/Animations/Controllers/`.
- Ham indirmeler (repo dışında): `C:\Users\keremozakca\AXIOM_RawAssets\` (zip'ler + `extracted/`; Mixamo
  "Crouch Idle" / "Crouched Walking" FBX'leri de orada, şimdilik kullanılmıyor). Root-motion GLB'ler klip hızı ölçmek
  için orada.

## Blender MCP
- Blender 5.3 kurulu. Eklenti N-panel → "MCP for Blender" → Start Server ile `localhost:9876`'da çalışır; Blender
  açık ve sunucu başlatılmış olmalı.
- `.mcp.json` sunucuyu `uvx.exe` tam yoluyla başlatır
  (`C:/Users/keremozakca/AppData/Local/Microsoft/WinGet/Packages/astral-sh.uv_Microsoft.Winget.Source_8wekyb3d8bbwe/uvx.exe mcp-for-blender`).
  Masaüstü uygulamasında `claude` CLI yok; MCP'yi bu dosya ekliyor.
- Geçen oturumda MCP "CONNECT_TIMEOUT" ile bağlanamadı (uvx ilk açılışta yavaş). Elle başlatınca 13 araç
  listeliyordu (execute_blender_code, get_scene_info, look, search_assets, import_asset, generate_3d …).
  Bağlanırsa **ilk iş `disable_telemetry`**; bağlanmazsa bana söyle.
- Güvenlik: eklenti Blender'da rastgele Python çalıştırır; her işten önce .blend kaydet, sunucu yalnızca localhost.
- FBX dışa aktarma: 1 birim = 1 m, transform'ları uygula, Forward −Z / Up Y, Apply Scalings = FBX All,
  Add Leaf Bones kapalı, dokular ayrı PNG. Kıyafetler gövdenin iskeletine (Quaternius rig) bağlanmalı.

## Öğrenilen püf noktaları
- `git push origin main` hep 403 veriyor. Commit'ten sonra dene; olmazsa benden GitHub Desktop'tan pushlamamı iste.
  "Pushladım" deyince doğrula: `git fetch -q origin && git status -sb && git log --oneline -1 origin/main`
- Derleme ve Console: `C:/Users/keremozakca/AppData/Local/Unity/Editor/Editor.log`. İşe başlamadan `wc -c` ile boyutu
  not et, sonra `tail -c +N | grep -E "error CS|warning CS|Exception|\[AXIOM\]"`. Unity yeniden açılınca log sıfırlanır.
- Unity'yi sürmek (computer-use):
  - Önce `request_access(["Unity"])`. Arka planda `app_menu` ile menüler çalışır: derleme için
    `Assets > Refresh`, Play için `Edit > Play Mode > Play`, menü araçları için `AXIOM > Setup > …`.
  - Unity **küçültülmüşse** arka planda hiçbir şey yapılamaz; benden geri açmamı iste.
  - Arka plandaki Game görünümü güncellenmez ve klavye girişi gitmez; oyunu oynamak için `request_full_control`.
  - **Esc oyunu duraklatır** (Pause menüsü açılır, zaman durur). Devam için Pause menüsündeki Resume'a tıkla.
  - **Sol tık rezonatör fırlatır**; Game görünümüne odaklanmak için tıklamak bir şarj harcar.
  - Tıklama bazen kaçıyor: önce fareyi götür, 0.3 sn bekle, sonra tıkla. Play'i durdurmak: `ctrl+p`.
  - `hold_key` bittikten sonra ekran görüntüsü alınır; hareket halindeki pozu yakalamak zor. Muhafızları izlemek için
    Scene görünümü Game'in sağına yerleştirildi; muhafızı seçip Scene'de `shift+F` ile takip et.
- Play sırasında Inspector değişiklikleri yalnızca Editor'ün Pause'u açıkken tutar. SO değeri diske hemen yazılmayabilir;
  commit'ten önce .asset dosyasına bak.
- Muhafız Inspector'ında "Log Transitions" açılınca durum geçişleri, atışlar ve duyma mesafeleri loglanır.
- Teleport: Player'ın CharacterController'ını kapat-aç; pozisyon geri dönerse hedefe yürü.
- Avlu düzeni: giriş checkpoint'i z≈22, çeşme (0, 38); muhafız A batıda (x −14…−6, z 25…48), B doğuda (x 6…13);
  pickup'lar (−18, 30) ve (18, 42).
- Repo **private**; Asset Store ve Sonniss dosyaları yalnızca private repoda kalabilir. LFS kotası ~1 GB, hedef sanat +
  ses < 500 MB (şu an ~53 MB karakter/animasyon). Ham dosyalar repo dışında tutulur.

## Sıradaki işler (öneri sırası)
1. **Işık ve atmosfer:** Poly Haven HDRI gökyüzü (gece `kloppenheim_02_puresky`, gün batımı `belfast_sunset_puresky`),
   URP Volume (ACES, renk düzenlemesi, lambalarda bloom, vignette, SSAO), sis, hacimsel ışık (CristianQiu, MIT),
   avluda ay ışığı + projektör. Işığın dili GDD'de.
2. **Takedown** (IStunnable, Baygın durumu; arkadan yaklaşma + basılı E) — animasyonla birlikte; senkron takedown
   çifti Blender'da keyframe edilecek.
3. **Ses temeli:** zemine göre ayak sesleri, rezonatör çınlaması (Freesound 220747), ortam, müzik katmanları
   (Kevin MacLeod, aynı 100 BPM), AudioMixer.
4. **Oyuncu aksiyon animasyonları:** atışta OverhandThrow, nişan pozu; muhafızda Pistol_* ve Melee_Hook, isabet tepkisi.
5. **Blender MCP ile:** 4 m mimari modüller + trim sheet (Amfi ve Avlu giydirme), 3 alet (Rezonatör, Volta Tuzağı,
   Mesmer Lensi), AXIOM pelerini + porselen maske, muhafız üniforması + miğfer.
6. Ertelenenler: şarjların checkpoint'e kaydı, nişan kamerası (FOV), alet seçimi (1–3 / tekerlek), AlertLevelManager,
   Victory/hedef, Settings sayfaları, fontlar (Cinzel, EB Garamond, Courier Prime), kalan bölgeler (Kütüphane, Kule),
   sivil AI, Volta Tuzağı, Mesmer Lensi.

Takvim: hoca demosu 21 Aralık, teslim 28 Aralık.

Her script değişikliğinden sonra kısa bir Türkçe açıklama ver: ne yapıyor, nasıl bağlanıyor, hangi Inspector değerleri
önemli. Her küçük çalışan adımda Conventional Commit at; .meta dosyalarını dahil et; Co-Authored-By satırı ekleme.
