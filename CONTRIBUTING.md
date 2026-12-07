# Contributing / Katkıda Bulunma

## 🌐 English

Thank you for helping **OpenVetAtlas VR (oVa)** grow. Contributions from veterinary anatomy departments, students and developers are welcome — new bone scans, anatomical landmarks, translations, bug fixes and documentation.

### Requirements
* **Unity `6000.6.12f1`** (the version in `ProjectSettings/ProjectVersion.txt`) **with the Android Build Support module** (Unity Hub → *Installs* → *Add modules*). Windows and macOS (Intel / Apple Silicon) are both supported.
* **Git**. Optional: **Blender** for preparing scans and landmarks.
* No machine-specific folders are needed. Personal settings (optional external scan folder, APK output folder) live in **Preferences → Anatomi VR** and are never committed.

### First Open After Cloning
After cloning, Unity's first open of the project may switch off four OpenXR features for Android. Open **Edit > Project Settings > XR Plug-in Management > OpenXR**, select the **Android** tab and re-enable: **Meta Quest Support** (*OpenXR Feature Groups* list), and the **Oculus Touch**, **Meta Quest Touch Pro** and **Meta Quest Touch Plus** controller profiles (add any that are missing to the *Enabled Interaction Profiles* list at the top with the **+** button). Later opens do not change them again. Do not commit `Assets/XR/Settings/OpenXR Package Settings.asset` or `ProjectSettings/BuildProfileUtilityOpenXR.asset`.

### Adding a New Bone (short version)
1. Export the model as **`Assets/Models/Bones/{Animal}_{Bone}.fbx`**
   * `{Animal}` = `Dog`, `Horse`, `Cow` or `Pig`
   * `{Bone}` = ASCII letters/digits only; **multi-word names in PascalCase** (*Os penis* → `Dog_OsPenis.fbx`).
2. In Blender, mark landmarks with Empties named **`Pin_<NAV term>`** (e.g. `Pin_Caput_humeri`). The `Pin_` prefix is recommended for new bones; Empties without it also become pins (the built-in dog bones use unprefixed names), so delete every Empty that is not a landmark.
3. In Unity open **`Tools → Anatomi VR → Add New Bone`**, fix any ✘ items and click **Register**. When Unity imports a new model it also offers to open this window for you. When you re-export a model that is already registered and its content changed (the dialog compares the file's SHA-256, so opening a fresh clone or *Reimport* never prompts), the import dialog's default, **Rebuild these only**, rebuilds just that bone; avoid **Rebuild all bones** unless you mean it, because it can change other bones' prefabs.
4. Commit the model, its prefab, the `Assets/Data/*.asset` files and `Default Local Group.asset` (see the Wiki).

Full guide: **[Wiki → 3. Adding New Bones & Blender Workflow](Wiki/3-Adding-New-Bones-and-Blender-Workflow.md)**.

### Anatomical Terminology
* Latin anatomical terms follow **Nomina Anatomica Veterinaria (NAV)** (e.g. *Vertebrae thoracicae*, *Tuberculum majus*, *Fossa olecrani*).
* User-facing UI text is bilingual (Turkish / English); Latin terms are not translated.
* Code comments are written in English.

### Pull Requests
1. Fork the repository and create a branch from `main` (e.g. `bones/dog-fibula`).
2. Keep one topic per pull request (one bone or one fix).
3. Before opening the PR:
   * The project compiles without errors in Unity.
   * `Tools → Anatomi VR → Kemik Kataloğunu Doğrula (Validate Bone Catalog)` shows no problems in the Console.
   * Do not rename or delete existing assets and never change an existing `.meta` GUID — prefabs, menu data and Addressables reference assets by GUID.
   * Do not commit `Library/`, `Temp/`, `Logs/`, `Builds/` or `UserSettings/`.
   * Do not commit changes to `Assets/XR/Settings/OpenXR Package Settings.asset` or `ProjectSettings/BuildProfileUtilityOpenXR.asset`; Unity may rewrite them locally. Revert them with `git restore <file>`.
4. Describe the specimen (species, bone, scanning method) and attach a screenshot of the bone in the Smart Screen or in VR.

### Licensing of Contributions
* **Source code** contributions are accepted under **AGPL-3.0** (see `LICENSE`).
* **3D models and textures** are accepted under **CC BY-NC-SA 4.0**. Contribute only scans you have the right to share, and name the institution / specimen source in the PR so it can be credited.

### Reporting Bugs
Open an issue with steps to reproduce, the Unity version and the headset model. Security issues: see [SECURITY.md](SECURITY.md).

---

## 🇹🇷 Türkçe

**OpenVetAtlas VR (oVa)** projesine katkıda bulunduğunuz için teşekkür ederiz. Veteriner anatomi anabilim dallarından, öğrencilerden ve geliştiricilerden gelen katkılara açığız — yeni kemik taramaları, anatomik noktalar (pinler), çeviriler, hata düzeltmeleri ve dokümantasyon.

### Gereksinimler
* **Unity `6000.6.12f1`** (`ProjectSettings/ProjectVersion.txt` içindeki sürüm) **ve Android Build Support modülü** (Unity Hub → *Installs* → *Add modules*). Windows ve macOS (Intel / Apple Silicon) desteklenir.
* **Git**. Opsiyonel: taramaları ve pinleri hazırlamak için **Blender**.
* Makineye özel bir klasör gerekmez. Kişisel ayarlar (opsiyonel harici tarama klasörü, APK çıktı klasörü) **Preferences → Anatomi VR** altında tutulur ve repoya girmez.

### Klonladıktan Sonra İlk Açılış
Klonladıktan sonra Unity projeyi ilk açtığında Android için dört OpenXR özelliğini kapatabilir. **Edit > Project Settings > XR Plug-in Management > OpenXR** altında **Android** sekmesini seçin ve şunları yeniden etkinleştirin: **Meta Quest Support** (*OpenXR Feature Groups* listesi) ile **Oculus Touch**, **Meta Quest Touch Pro** ve **Meta Quest Touch Plus** kontrolcü profilleri (eksik olanları üstteki *Enabled Interaction Profiles* listesine **+** düğmesiyle ekleyin). Sonraki açılışlarda tekrar değişmezler. `Assets/XR/Settings/OpenXR Package Settings.asset` ve `ProjectSettings/BuildProfileUtilityOpenXR.asset` dosyalarını commit etmeyin.

### Yeni Kemik Ekleme (kısa özet)
1. Modeli **`Assets/Models/Bones/{Hayvan}_{Kemik}.fbx`** olarak dışa aktarın
   * `{Hayvan}` = `Dog`, `Horse`, `Cow` veya `Pig`
   * `{Kemik}` = yalnızca İngilizce harf/rakam; **çok kelimeli adlar PascalCase** yazılır (*Os penis* → `Dog_OsPenis.fbx`). Boşluk, tire ve Türkçe karakter kullanılmaz.
2. Blender'da anatomik noktaları **`Pin_<NAV terimi>`** adlı Empty objelerle işaretleyin (ör. `Pin_Caput_humeri`). Yeni kemiklerde `Pin_` ön eki önerilir; ön eki olmayan Empty'ler de pin olur (hazır köpek kemikleri öneksiz adlar kullanır), bu yüzden anatomik nokta olmayan tüm Empty'leri silin.
3. Unity'de **`Tools → Anatomi VR → Add New Bone`** penceresini açın, ✘ işaretli maddeleri düzeltin ve **Kaydet (Register)** butonuna basın. Unity yeni bir modeli içe aktardığında bu pencereyi açmayı kendisi de önerir. Kayıtlı bir modeli yeniden dışa aktardığınızda ve içeriği değiştiğinde (diyalog dosyanın SHA-256 değerini karşılaştırır; yeni bir klonu açmak veya *Reimport* soru sormaz) içe aktarma diyaloğundaki varsayılan **Yalnızca bunları güncelle** seçeneği yalnızca o kemiği yeniden üretir; **Tüm kemikleri yeniden üret** seçeneğini bilinçli olarak kullanın, çünkü diğer kemiklerin prefab'larını da değiştirebilir.
4. Modeli, prefab'ını, `Assets/Data/*.asset` dosyalarını ve `Default Local Group.asset` dosyasını commit edin (ayrıntılar Wiki'de).

Ayrıntılı rehber: **[Wiki → 3. Yeni Kemik ve Pin Ekleme Rehberi](Wiki/3-Adding-New-Bones-and-Blender-Workflow.md)**.

### Anatomik Terminoloji
* Latince anatomik terimler **Nomina Anatomica Veterinaria (NAV)** ile uyumlu yazılır (ör. *Vertebrae thoracicae*, *Tuberculum majus*, *Fossa olecrani*).
* Kullanıcı arayüzü metinleri iki dillidir (Türkçe / İngilizce); Latince terimler çevrilmez.
* Kod yorumları İngilizce yazılır.

### Pull Request Süreci
1. Repoyu fork'layın ve `main` dalından yeni bir dal açın (ör. `bones/dog-fibula`).
2. Her pull request tek bir konuyu içersin (tek kemik veya tek düzeltme).
3. PR açmadan önce:
   * Proje Unity'de hatasız derlenmelidir.
   * `Tools → Anatomi VR → Kemik Kataloğunu Doğrula (Validate Bone Catalog)` Console'da sorun göstermemelidir.
   * Mevcut asset'leri yeniden adlandırmayın veya silmeyin; mevcut bir `.meta` GUID'ini asla değiştirmeyin — prefab'lar, menü verisi ve Addressables asset'lere GUID ile bağlıdır.
   * `Library/`, `Temp/`, `Logs/`, `Builds/` ve `UserSettings/` klasörlerini commit etmeyin.
   * `Assets/XR/Settings/OpenXR Package Settings.asset` ve `ProjectSettings/BuildProfileUtilityOpenXR.asset` değişikliklerini commit etmeyin; Unity bunları yerelde yeniden yazabilir. `git restore <dosya>` ile geri alın.
4. Örneği (tür, kemik, tarama yöntemi) açıklayın ve kemiğin Akıllı Ekran'da veya VR'da göründüğü bir ekran görüntüsü ekleyin.

### Katkıların Lisansı
* **Kaynak kod** katkıları **AGPL-3.0** lisansı ile kabul edilir (`LICENSE` dosyasına bakın).
* **3B modeller ve kaplamalar** **CC BY-NC-SA 4.0** lisansı ile kabul edilir. Yalnızca paylaşma hakkına sahip olduğunuz taramaları gönderin ve kurum / piyes kaynağını PR'da belirtin.

### Hata Bildirimi
Yeniden üretme adımları, Unity sürümü ve gözlük modeliyle birlikte bir issue açın. Güvenlik konuları için: [SECURITY.md](SECURITY.md).
