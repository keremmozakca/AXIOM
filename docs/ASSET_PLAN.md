# AXIOM — Asset planı

Son güncelleme: 18 Aralık 2026. Kaynak: 5 araştırma ajanının web taraması (karakter, mimari, prop, ses, VFX/UI/araçlar).
Bu belge GDD'deki "Sanat yönü ve asset üretim hattı" bölümünün uygulama planıdır.

## Ana kararlar

1. **Hazır gotik kit yok.** Stilize-gerçekçi ve ücretsiz bir Viktoryen/gotik modüler kit bulunamadı (ücretsizler ya
   çizgi film tarzı ya da ücretli). Mimari = kendi 4 m modüllerimiz (Blender MCP ile script) + CC0 dokular + 1 trim sheet.
2. **Tek gövde, tek rig.** Altı karakterin hepsi Quaternius Universal Base Characters (CC0) gövdesinden başlar;
   kıyafetler Blender'da eklenir. Animasyonlar aynı rig'de: Quaternius UAL 1+2, Kevin Iglesias Basic Motions, Mixamo.
3. **Tutarlılık ışıktan gelir.** Farklı kaynaklı modeller renk düzenlemesi (albedo'yu paletimize çekme), ortak
   post-processing ve sis ile birleştirilir. Foto-gerçekçi tarama (Poly Haven model) yalnızca düşük poly olanlardan seçilir.
4. **Kahraman objeler bizden.** 3 alet, AXIOM maskesi ve pelerini, muhafız miğferi, Tesla bobini, saat kadranı,
   kürsü, vitray: ücretsiz uyan hiçbir şey yok → Blender MCP.
5. **Meshy son çare.** Ücretsiz plan: ayda 100 kredi (~10 model, 10 indirme), çıktı CC BY 4.0 (kredi şart),
   en yeni model sürümleri ücretsiz planda indirilemiyor. Yalnızca küçük dolgu proplar (teleskop, orrery, halı).

## Kurallar (lisans ve repo)

- Repo **private**. Asset Store (Standard EULA) ve Sonniss dosyaları yalnızca private repoda kalabilir; repo public
  olursa bu dosyalar çıkarılmalı. CC0 her durumda güvenli.
- **Git LFS kotası ~1 GB.** Hedef: repoya giren tüm sanat + ses < 500 MB.
  - Ham indirmeler repo dışında durur: `C:/Users/keremozakca/AXIOM_RawAssets/` (paket başına ayrı klasör).
  - Repoya yalnızca kullanılan dosyalar kopyalanır. Dokular 1K–2K, ses OGG (Vorbis q5).
- Rubrik hazır oyun kitlerine izin vermez: Starter Assets controller'ı, paketlerle gelen demo script'leri **alınmaz**,
  yalnızca mesh, doku, animasyon klibi ve ses alınır.
- Her CC-BY asset README'deki kredi listesine o gün yazılır.
- Kaçınılacaklar: NC (ticari olmayan) lisanslar, Suno/Udio/Stable Audio ücretsiz çıktıları, BBC Sound Effects,
  "ücretsiz indir" ayna siteleri (korsan), gerçek WW2 nişanlı modeller, Red Alert Tesla bobini (fan art, IP riski),
  Pixabay müziği (YouTube Content ID videoyu işaretleyebilir).
- Ajanların Asset Store sayfalarının bir kısmını açamadığı (403) yerler "doğrulanmadı" işaretli; indirmeden önce
  Package Manager'da Unity 6 / URP desteğine bakılır.

## Karakterler ve animasyon

| İhtiyaç | Kaynak | Lisans | Not |
| --- | --- | --- | --- |
| Ortak gövde + rig | [Quaternius Universal Base Characters](https://quaternius.itch.io/universal-base-characters) | CC0 | ~13k üçgen, gerçekçi oran. Yalnızca FBX + doku alınır (~15 MB). URP Lit materyal biz kurarız |
| Yürüme, koşma, idle, oturma, ölüm, silah | [Quaternius UAL 1](https://quaternius.itch.io/universal-animation-library), [UAL 2](https://quaternius.itch.io/universal-animation-library-2) | CC0 | Aynı rig, in-place sürümleri var. UAL2: OVERHAND_THROW, MELEE_HOOK, KNOCKBACK |
| 8 yön yürüme, sprint, zıplama, konuşma | [Kevin Iglesias Basic Motions FREE](https://assetstore.unity.com/packages/3d/animations/basic-motions-free-154271) | Asset Store EULA | Unity 6 için yapılmış. Yazar kredi istiyor |
| Çömelme, tabanca, isabet, sinsi yürüme, etrafa bakma, siper, baygın | [Mixamo](https://www.mixamo.com) | Oyunlarda ücretsiz, kredi gerekmez | Adobe ID gerekir (sen indirirsin). "Without Skin" + In Place |
| Cop sallama | Kevin Iglesias Melee Warrior FREE ya da Mixamo | EULA | |
| Oturma, okuma, siper (sivil) | [CMU mocap retarget](https://rancidmilk.itch.io/free-character-animations) | Ücretsiz, satılamaz | 441 MB: repo dışında tut, yalnızca seçilen klipleri al |
| Takedown çifti (saldıran + kurban) | **Blender'da keyframe** | Bizim | Ücretsiz senkron çift yok |
| Pelerin hareketi | Pelerine 3–4 kemik zinciri + spring-bone script | Bizim | Unity Cloth kaldırılma yolunda ve CharacterController ile çakışıyor |

Karakter başına iş (Blender): AXIOM (pelerin, yüksek yaka, porselen maske, lacivert üniforma), Muhafız (gri yün
üniforma, kurgusal miğfer, kol bandı, cop, tabanca), Öğrenci (blazer, çanta; 2 renk), Hademe (önlük, kasket),
Lenz (tüvit, beyaz saç), Kessler (uzun deri palto, kasket). Öncelik: AXIOM ve Muhafız → Öğrenci → diğerleri.
Miğfer başlangıç noktası: [WW2 Headwear](https://sketchfab.com/3d-models/ww2-headwear-cc0-7092309d3b0d4ca6bcd4bfeec9640e29) (CC-BY kabul et, gerçek fraksiyon şekli değil İngiliz/değiştirilmiş form).

## Mimari, doku ve gökyüzü

**Yöntem:** Blender MCP ile Python'dan üretilen 4 × 4 m modüller (duvar, sivri kemerli duvar, pencereli duvar,
sütun, kaburga tonoz, merdiven, korkuluk) + tek 2048² taş/ahşap trim sheet + tileable dokular. Collider'lar basit kalır,
NavMesh temiz kalır.

| Yüzey | Doku (CC0, 2K) |
| --- | --- |
| Taş duvar | Poly Haven `medieval_blocks_02` (sıcak kumtaşı), `castle_brick_07`, `large_sandstone_blocks` (trim sheet), `plastered_stone_wall` |
| Zemin | `worn_planks` (amfi basamakları), `herringbone_parquet` (kütüphane), `marble_01` (lab, salon) |
| Avlu | `cobblestone_floor_08` ya da ambientCG `PavingStones142` |
| Çatı | `roof_slates_02` |
| Metal | ambientCG `Metal048B` / `Metal048C` (pirinç), `Metal047B` (bakır), Poly Haven `rusty_metal_02` (Konkordato) |
| Kumaş / deri | `velour_velvet` (kırmızı bayrak, koltuk), `brown_leather`, `poly_wool_herringbone` (üniforma) |
| Bitki | ambientCG `LeafSet029`, `LeafSet017` (sarmaşık kartları), `Grass001` |

Gökyüzü (Poly Haven puresky HDRI, 2K): gece `kloppenheim_02_puresky` (paletin gece mavisine boyanır),
gün batımı `belfast_sunset_puresky`.

Poly Haven modelleri (CC0, Blender'da poligon azaltılarak): `large_iron_gate` (avlu kapısı), `large_castle_door`.

Blender'da yapılacak: modüller, vitray (prosedürel kurşun çizgi + emissive), saat kadranı ve akrep-yelkovan, çan,
katlı çeşme, ferforje korkuluk, çit (kutu + yaprak kartları), sarmaşık şeritleri, ölü ağaç.

## Proplar

| Prop | Kaynak | Lisans |
| --- | --- | --- |
| Kitaplık, küre, antika masa, şamdan, mürekkep hokkası, tablo çerçevesi, şömine saati | [Matthew Collings](https://sketchfab.com/mtcollings) (tek yazar, el boyaması PBR → en iyi stil eşleşmesi) | CC-BY ("Matthew Collings") |
| Kara tahta, okul sırası, yağ lambası, mikroskop, dede saati, şişeler | [Poly Haven models](https://polyhaven.com/models) (düşük poly olanlar) | CC0 |
| Sandık, varil, askerî sandık, elektrik kutusu, borular, kafesli lamba, megafon | Poly Haven | CC0 |
| Kum torbası | [Sandbag Low Poly Realist](https://sketchfab.com/3d-models/sandbag-low-poly-realist-7d52600a15c747749d845d9f906045cf) (712 üçgen) | CC-BY |
| Tank engeli, kirişler | [Battlefield Pack](https://sketchfab.com/3d-models/battlefield-pack-dcd0ade8c80e46d982a54fe4619f1c87) | CC-BY |
| Projektör | [Flak Searchlight](https://sketchfab.com/3d-models/flak-searchlight-bc6233051f70457a9a13b38c46fc9cb9) ya da Poly Haven `portable_searchlight` | CC-BY / CC0 |
| Telsiz | [A7B Military Radio](https://sketchfab.com/3d-models/a7b-ussr-military-radio-cda6635a84d24937aeea2f2470200bb1) — yazılar yeniden boyanır | CC-BY |
| Sigorta kutusu | [Vintage Fuse Box](https://sketchfab.com/3d-models/freebie-game-art-vintage-fuse-box-4109ae3e180d4ed8b3427fe6a97d58b6) + Blender'da şalter kolu | CC-BY |

Blender'da yapılacak: **Akustik Rezonatör, Volta Tuzağı, Mesmer Lensi**, Tesla bobini, kondansatör, kontrol konsolu
(kadranlar, vakum tüpleri), yayın vericisi, kürsü ve ders sırası sıraları, gaz aplik, düşük poly avize, saat dişlileri,
bayraklar (boş kumaş + amblem decal), Konkordato hoparlörü, dikenli tel, propaganda afişleri.

## VFX, shader ve UI

| İhtiyaç | Kaynak | Lisans |
| --- | --- | --- |
| Kıvılcım, toz, duman, zZ, yıldız dokuları | [Kenney Particle Pack](https://kenney.nl/assets/particle-pack) | CC0 |
| Vuruş, puf, küçük alev | [Cartoon FX Remaster Free](https://assetstore.unity.com/packages/p/cartoon-fx-remaster-free-109565) (renkler bastırılır; URP Depth Texture açık olmalı) | EULA |
| Ses dalgası halkası, Mesmer ∴ halkası | Kendi Shader Graph / Particle System efektimiz | Bizim |
| Elektrik arkı | Particle System + LineRenderer (kendimiz); yedek [Vefects Zap VFX](https://vefects.itch.io/zap-vfx-unity-urp) (lisans paket içinde kontrol edilecek) | — |
| Hacimsel ışık ve sis | [CristianQiu URP Volumetric Light](https://github.com/CristianQiu/Unity-URP-Volumetric-Light) (Unity 6 Render Graph) | MIT |
| Çeşme suyu | Shader Graph "Production Ready Shaders" örneği (Package Manager) | Unity |
| Duvar arkası silüet | URP Render Objects renderer feature (depth Greater) | — |
| Tebeşir ∴ işaretleri | URP Decal Projector + kendi dokumuz | Bizim |
| Fontlar | Cinzel (başlık), EB Garamond (metin), Courier Prime (görev metni daktilo) — üçü de OFL ve Türkçe karakterli | OFL |
| UI çerçeve ve panel | Kenney UI Pack / Fantasy UI Borders (pirinç ve parşömene boyanır) + ambientCG kağıt dokusu | CC0 |
| İkonlar | [game-icons.net](https://game-icons.net) (her ikonun yazarı kredilerde) | CC BY 3.0 |

## Ses ve müzik (~27 dosya, OGG olarak ~60–90 MB)

| Katman | Parça | Lisans |
| --- | --- | --- |
| Menü keman motifi | ["Lament" — peastman](https://opengameart.org/content/lament) | CC-BY 3.0 |
| Sakin | "Long Note One" — Kevin MacLeod | CC BY 4.0 |
| Tetikte | "Gloom Horizon" — Kevin MacLeod (100 BPM) | CC BY 4.0 |
| Alarm | "Evil March" — Kevin MacLeod (100 BPM, Gloom Horizon ile aynı tempo) | CC BY 4.0 |
| Yedek | ["Lurking Layers"](https://imperial-dawn-audio.itch.io/lurking-layers) — aynı BPM'de 5 katmanlı (gerçek katman sistemi için) | CC0 (etiket) |

Efektler: [Footsteps on different surfaces](https://opengameart.org/content/footsteps-on-different-surfaces) (CC-BY 3.0),
[Metal footsteps](https://opengameart.org/content/metal-footsteps-on-concrete) (CC0, muhafız botu), Kenney Impact /
Interface Sounds (CC0) ve Freesound CC0 kayıtları: diyapazon 220747 (Rezonatör'ün temeli), şişe kırılması 212698,
Tesla 675760, şarkı söyleyen cam 145512 (Mesmer), tabanca 163456, telsiz cızırtısı 805685, alarm zili 575236,
demir kapı 460556, kilitli kapı 768656, şalter 797930, saat tiki 42139, kilise çanı 426642, kumaş 435293,
düşen beden 417994, yumruk 406464, inleme 547209, sayfa 425467, toplama 735168.
Ortam: gece rüzgârı + cırcır 826093, baykuş 871239, uzak patlamalar 320788, kütüphane 138259, elektrik vızıltısı 855983.

Replikler: **Piper TTS** `en_GB vctk` sesi (CC BY 4.0, çok konuşmacılı → farklı muhafız sesleri), yerelde üretilir.
Hoparlör/telsiz etkisi AudioMixer'da High/Lowpass + Distortion ile.

## Araçlar

**Blender MCP (topluluk sürümü "MCP for Blender", ahujasid/blender-mcp).** Windows kurulumu (senin yapacağın):

```powershell
winget install --id=BlenderFoundation.Blender -e
winget install --id=astral-sh.uv -e
```
Sonra yeni bir terminalde `uvx mcp-for-blender install-addon`, Blender'da eklentiyi aç, N-panel → MCP for Blender →
Start Server. Claude Code'a: `claude mcp add blender uvx mcp-for-blender`. Güvenlik: sunucu localhost'ta kalır,
`BLENDER_MCP_SAFE_MODE=1` ile çalıştırılır, Blender dosyası her işten önce kaydedilir (eklenti rastgele Python çalıştırır).

**Blender → Unity FBX:** birim 1 = 1 m, Ctrl+A ile rotation/scale uygula, Forward −Z / Up Y, Apply Scalings = FBX All,
Add Leaf Bones kapalı, dokular ayrı PNG. Unity'de Bake Axis Conversion açık.

**AI 3D:** Meshy (CC BY 4.0, ayda ~10 model) birinci, Hunyuan3D online (çıktı hakları bizde, AI içerik notu README'de)
ikinci. Luma Genie kapandı; Rodin ve CSM ücretsiz kotası çok küçük.

## Uygulama sırası (oyun hissine etkisine göre)

1. **Canlı karakterler:** Quaternius gövde + animasyonlar → oyuncu ve muhafız Animator blend tree
   (idle/walk/run/crouch), `NavAgentAnimator`. Kapsüller gider; rubrikte Animation 8 puan.
2. **Işık ve atmosfer:** HDRI gökyüzü, URP Volume (ACES, renk düzenlemesi, bloom, vignette, SSAO), sis,
   hacimsel ışık, avluda ay ışığı ve projektör. En ucuz ama en büyük görsel sıçrama.
3. **Ses temeli:** ayak sesleri (zemine göre), rezonatör çınlaması, ortam, müzik katmanları + AudioMixer.
4. **Mimari giydirme:** Blender modülleri + trim sheet ile Amfi ve Avlu.
5. **Proplar:** Collings seti, Poly Haven, kum torbası, projektör.
6. **Kahraman modeller:** 3 alet, AXIOM ve Muhafız kıyafetleri.
7. **Kalan karakterler ve dolgu:** Öğrenci, Hademe, Lenz, Kessler; Meshy ile küçük proplar.

Mekanik sıra ayrı yürür (takedown → şarjların checkpoint'e kaydı → nişan kamerası); her adım hem mekanik hem görsel
tarafı birlikte ilerletir (örneğin takedown animasyonuyla birlikte gelir).
