<p align="center">
  <img src="Assets/Resources/OVA_Header_Logo.png" alt="OpenVetAtlas VR (oVa) Logo" width="320"/>
</p>

<h1 align="center">OpenVetAtlas VR — From Zero to APK<br/><sub>Sıfırdan Uygulama Üretimine Kadar Tam Rehber</sub></h1>

This tutorial takes you from an empty Windows computer to a working **OpenVetAtlas VR** app on a **Meta Quest 3 / 3S / 2** headset: installing Unity, opening the project, preparing bones in Blender, adding them to the app, building the APK and installing it on the headset.

Bu rehber, boş bir Windows bilgisayardan başlayıp **Meta Quest 3 / 3S / 2** gözlükte çalışan bir **OpenVetAtlas VR** uygulamasına kadar her adımı anlatır: Unity kurulumu, projenin açılması, kemiklerin Blender'da hazırlanması, uygulamaya eklenmesi, APK üretimi ve gözlüğe kurulum.

> Every step is written in **English** first and **Türkçe** below it. / Her adım önce **İngilizce**, altında **Türkçe** yazılmıştır.

---

## 📑 Contents / İçindekiler

0. [What you need / Gerekenler](#0-what-you-need--gerekenler)
1. [Install Unity Hub / Unity Hub kurulumu](#1-install-unity-hub--unity-hub-kurulumu)
2. [Install the Unity Editor with Android tools / Unity Editor'ü Android araçlarıyla kurma](#2-install-the-unity-editor-with-android-tools--unity-editörü-android-araçlarıyla-kurma)
3. [Download the project from GitHub / Projeyi GitHub'dan indirme](#3-download-the-project-from-github--projeyi-githubdan-indirme)
4. [Add and open the project in Unity / Projeyi Unity'ye ekleme ve açma](#4-add-and-open-the-project-in-unity--projeyi-unityye-ekleme-ve-açma)
5. [First-open settings / İlk açılış ayarları](#5-first-open-settings--i̇lk-açılış-ayarları)
6. [Run the automatic setup / Otomatik kurulumu çalıştırma](#6-run-the-automatic-setup--otomatik-kurulumu-çalıştırma)
7. [Test in the Editor without a headset / Gözlüksüz Editor testi](#7-test-in-the-editor-without-a-headset--gözlüksüz-editor-testi)
8. [Prepare a bone in Blender / Kemiği Blender'da hazırlama](#8-prepare-a-bone-in-blender--kemiği-blenderda-hazırlama)
9. [Add the bone to the app / Kemiği uygulamaya ekleme](#9-add-the-bone-to-the-app--kemiği-uygulamaya-ekleme)
10. [Build the Quest APK / Quest APK'sını üretme](#10-build-the-quest-apk--quest-apksını-üretme)
11. [Install the APK on Meta Quest / APK'yı Meta Quest'e kurma](#11-install-the-apk-on-meta-quest--apkyı-meta-queste-kurma)
12. [Troubleshooting / Sorun giderme](#12-troubleshooting--sorun-giderme)
13. [Quick reference / Hızlı başvuru](#13-quick-reference--hızlı-başvuru)

---

## 0. What you need / Gerekenler

| Item / Gereksinim | Notes / Açıklama |
| :--- | :--- |
| **Windows 10/11 (64-bit)** PC | 16 GB RAM or more recommended, **~40 GB free disk** (Unity Editor + Android tools + project Library + build cache). / 16 GB+ RAM önerilir, **~40 GB boş disk** (Unity, Android araçları, proje Library klasörü ve derleme önbelleği). |
| **Internet connection** | Unity, Android tools and packages are downloaded on first use. / Unity, Android araçları ve paketler ilk kullanımda indirilir. |
| **Unity account** (free) | Needed to sign in to Unity Hub and get a free *Personal* license. / Unity Hub'a giriş ve ücretsiz *Personal* lisans için gerekir. |
| **Blender 4.x / 5.x** | Only if you prepare or edit bone models (section 8). / Yalnızca kemik modeli hazırlayacak/düzenleyecekseniz (bölüm 8). |
| **Meta Quest 3 / 3S / 2** + USB-C data cable | Only to install and run the APK (section 11). / Yalnızca APK'yı kurup çalıştırmak için (bölüm 11). |
| **Meta account + Meta Horizon mobile app** | Needed to enable *Developer Mode* on the headset. / Gözlükte *Geliştirici Modu*'nu açmak için gerekir. |

> **Exact Unity version / Tam Unity sürümü:** this project uses **Unity `6000.6.12f1`**. Use exactly this version; a different version may upgrade or break project files. / Bu proje **Unity `6000.6.12f1`** kullanır. Tam olarak bu sürümü kurun; farklı bir sürüm proje dosyalarını yükseltebilir veya bozabilir.

---

## 1. Install Unity Hub / Unity Hub kurulumu

**EN**
1. Go to **https://unity.com/download** and download **Unity Hub** for Windows.
2. Run the installer (`UnityHubSetup.exe`) and keep the default options.
3. Open Unity Hub and **sign in** (or create a free Unity account).
4. When Hub asks for a license, choose **Get a free personal license** (*Preferences → Licenses → Add → Get a free personal license*).

**TR**
1. **https://unity.com/download** adresinden Windows için **Unity Hub**'ı indirin.
2. Kurulum dosyasını (`UnityHubSetup.exe`) çalıştırın, varsayılan seçeneklerle kurun.
3. Unity Hub'ı açın ve **giriş yapın** (hesabınız yoksa ücretsiz bir Unity hesabı oluşturun).
4. Hub lisans isterse **Get a free personal license** seçin (*Preferences → Licenses → Add → Get a free personal license*).

> Hub may offer to install the latest Unity version automatically. **Skip it** — you need `6000.6.12f1` (next step). / Hub en güncel Unity sürümünü otomatik kurmayı önerebilir. **Atlayın (Skip)** — `6000.6.12f1` gerekiyor (sonraki adım).

---

## 2. Install the Unity Editor with Android tools / Unity Editor'ü Android araçlarıyla kurma

The app runs on Meta Quest, which is an **Android** device, so the Editor must be installed **together with the Android modules**.

Uygulama bir **Android** cihaz olan Meta Quest'te çalışır; bu yüzden Editor **Android modülleriyle birlikte** kurulmalıdır.

**EN**
1. With Unity Hub installed, paste this link into your web browser's address bar and press Enter. It opens Hub directly on the right version:
   ```text
   unityhub://6000.6.12f1/ab2f669eaf9f
   ```
   *(Alternative: in Hub open **Installs → Install Editor → Archive → download archive**, find **Unity 6000.6.12f1** on the archive web page and click **Install** / **Unity Hub**.)*
2. In the **Add modules** list, tick:
   * ☑ **Android Build Support**
     * ☑ **OpenJDK**
     * ☑ **Android SDK & NDK Tools**
   * ☑ **Microsoft Visual Studio Community** *(optional, only if you want to read/edit C# code)*
3. Accept the Android SDK license agreement when asked and click **Install**. The download is several GB; wait until Hub shows the version under **Installs** without a progress bar.

**TR**
1. Unity Hub kuruluyken aşağıdaki bağlantıyı tarayıcının adres çubuğuna yapıştırıp Enter'a basın. Hub doğrudan doğru sürümle açılır:
   ```text
   unityhub://6000.6.12f1/ab2f669eaf9f
   ```
   *(Alternatif: Hub'da **Installs → Install Editor → Archive → download archive** açın, arşiv sayfasında **Unity 6000.6.12f1**'i bulun ve **Install** / **Unity Hub**'a tıklayın.)*
2. **Add modules** listesinde şunları işaretleyin:
   * ☑ **Android Build Support**
     * ☑ **OpenJDK**
     * ☑ **Android SDK & NDK Tools**
   * ☑ **Microsoft Visual Studio Community** *(isteğe bağlı; yalnızca C# kodunu okuyacak/düzenleyecekseniz)*
3. Sorulursa Android SDK lisans sözleşmesini kabul edip **Install**'a tıklayın. İndirme birkaç GB'dir; Hub **Installs** altında sürümü ilerleme çubuğu olmadan gösterene kadar bekleyin.

> **Forgot the Android modules? / Android modüllerini unuttunuz mu?** Hub → **Installs** → click the ⚙ (gear) next to `6000.6.12f1` → **Add modules** → tick the three Android items above → **Install**. / Hub → **Installs** → `6000.6.12f1` yanındaki ⚙ (dişli) → **Add modules** → yukarıdaki üç Android öğesini işaretleyin → **Install**.

---

## 3. Download the project from GitHub / Projeyi GitHub'dan indirme

**EN**
1. Open **https://github.com/eoyavas/OpenVetAtlas-VR**.
2. Click the green **`<> Code`** button → **Download ZIP**.
3. Create a short folder **without spaces or Turkish characters**, for example `C:\Projects\`.
4. Right-click the downloaded `OpenVetAtlas-VR-main.zip` → **Extract All…** → extract into `C:\Projects\`.
5. ⚠️ **Check the folder level.** Windows usually creates a folder inside a folder (`C:\Projects\OpenVetAtlas-VR-main\OpenVetAtlas-VR-main\…`). The **project folder** is the one that directly contains **`Assets`**, **`Packages`** and **`ProjectSettings`**. Move or rename it so you have, for example:
   ```text
   C:\Projects\OpenVetAtlas-VR\
   ├── Assets\
   ├── Packages\
   ├── ProjectSettings\
   ├── README.md
   └── TUTORIAL.md
   ```

**TR**
1. **https://github.com/eoyavas/OpenVetAtlas-VR** adresini açın.
2. Yeşil **`<> Code`** butonuna → **Download ZIP**'e tıklayın.
3. **Boşluk ve Türkçe karakter içermeyen** kısa bir klasör oluşturun, örneğin `C:\Projects\`.
4. İnen `OpenVetAtlas-VR-main.zip` dosyasına sağ tıklayın → **Tümünü Ayıkla…** → `C:\Projects\` içine çıkarın.
5. ⚠️ **Klasör seviyesini kontrol edin.** Windows genelde klasör içinde klasör oluşturur (`C:\Projects\OpenVetAtlas-VR-main\OpenVetAtlas-VR-main\…`). **Proje klasörü**, içinde doğrudan **`Assets`**, **`Packages`** ve **`ProjectSettings`** bulunan klasördür. Örneğin şu yapıyı elde edecek şekilde taşıyın veya yeniden adlandırın:
   ```text
   C:\Projects\OpenVetAtlas-VR\
   ├── Assets\
   ├── Packages\
   ├── ProjectSettings\
   ├── README.md
   └── TUTORIAL.md
   ```

> **Why a short path? / Neden kısa yol?** Android builds (Gradle) can fail with very long paths or with spaces / non-English characters in the path. / Android derlemesi (Gradle) çok uzun yollarda veya yolda boşluk / Türkçe karakter olduğunda hata verebilir.
>
> **Updating later / Sonradan güncelleme:** a ZIP download does not update itself. To get a newer version, download the ZIP again and extract it into a **new** folder; copy over only your own new files (e.g. models you added). / ZIP indirme kendini güncellemez. Yeni sürüm için ZIP'i yeniden indirip **yeni** bir klasöre çıkarın; yalnızca kendi eklediğiniz dosyaları (ör. eklediğiniz modeller) taşıyın.

---

## 4. Add and open the project in Unity / Projeyi Unity'ye ekleme ve açma

**EN**
1. In Unity Hub open the **Projects** tab.
2. Click the arrow next to **Add** → **Add project from disk**.
3. Select the **project folder** from step 3 (`C:\Projects\OpenVetAtlas-VR` — the one containing `Assets`) and click **Select Folder**.
4. The project appears in the list. Check that the **Editor Version** column says **`6000.6.12f1`**. If it shows a warning, click it and choose `6000.6.12f1`.
5. Click the project name to open it.
6. **The first open takes a long time (10–40 minutes)**: Unity downloads packages and imports every model and texture into the `Library` folder. Do not close Unity while the progress bar is running. Later opens take about a minute.
7. If Unity asks to enter **Safe Mode**, choose **Ignore** only if you know why; otherwise choose **Enter Safe Mode** and see [Troubleshooting](#12-troubleshooting--sorun-giderme).
8. When the Editor is open, open the main scene: in the **Project** window go to **`Assets/Scenes`** and double-click **`MainLab`**.

**TR**
1. Unity Hub'da **Projects** sekmesini açın.
2. **Add** yanındaki oka → **Add project from disk**'e tıklayın.
3. 3. adımdaki **proje klasörünü** (`C:\Projects\OpenVetAtlas-VR` — içinde `Assets` olan) seçip **Klasör Seç**'e tıklayın.
4. Proje listede görünür. **Editor Version** sütununun **`6000.6.12f1`** olduğunu kontrol edin. Uyarı varsa tıklayıp `6000.6.12f1`'i seçin.
5. Açmak için proje adına tıklayın.
6. **İlk açılış uzun sürer (10–40 dakika):** Unity paketleri indirir ve tüm model ve dokuları `Library` klasörüne aktarır. İlerleme çubuğu varken Unity'yi kapatmayın. Sonraki açılışlar yaklaşık bir dakika sürer.
7. Unity **Safe Mode** (Güvenli Mod) önerirse, nedenini bilmiyorsanız **Enter Safe Mode** seçin ve [Sorun giderme](#12-troubleshooting--sorun-giderme) bölümüne bakın.
8. Editor açılınca ana sahneyi açın: **Project** penceresinde **`Assets/Scenes`** klasörüne gidip **`MainLab`**'e çift tıklayın.

> **Unity windows used in this tutorial / Bu rehberde geçen Unity pencereleri:** **Project** (files, bottom), **Hierarchy** (scene objects, left), **Inspector** (settings of the selected item, right), **Console** (messages and errors — *Window → General → Console*, or `Ctrl+Shift+C`). / **Project** (dosyalar, alt), **Hierarchy** (sahne nesneleri, sol), **Inspector** (seçili öğenin ayarları, sağ), **Console** (mesajlar ve hatalar — *Window → General → Console* veya `Ctrl+Shift+C`).

---

## 5. First-open settings / İlk açılış ayarları

### 5.1 Switch the platform to Android / Platformu Android'e geçirme

**EN**
1. Open **File → Build Profiles**.
2. Select **Android** in the platform list and click **Switch Platform**. This re-imports textures for Android and can take several minutes.
3. Close the window when the switch is finished.

*(The APK builder also switches to Android automatically, but doing it once now makes the later steps faster and lets you check the Android module is installed.)*

**TR**
1. **File → Build Profiles** menüsünü açın.
2. Platform listesinde **Android**'i seçip **Switch Platform**'a tıklayın. Dokular Android için yeniden işlenir, birkaç dakika sürebilir.
3. Geçiş bitince pencereyi kapatın.

*(APK oluşturucu da Android'e otomatik geçer; ama bunu şimdi bir kez yapmak sonraki adımları hızlandırır ve Android modülünün kurulu olduğunu doğrular.)*

### 5.2 Re-enable the Meta Quest OpenXR features / Meta Quest OpenXR özelliklerini yeniden açma

On the first open of a freshly downloaded project Unity may switch off the Meta Quest features for Android. **Without them the APK does not start on the headset**, so check them once:

Yeni indirilen bir projenin ilk açılışında Unity, Android için Meta Quest özelliklerini kapatabilir. **Bunlar olmadan APK gözlükte açılmaz**, bu yüzden bir kez kontrol edin:

**EN**
1. Open **Edit → Project Settings → XR Plug-in Management**.
2. Select the **Android** tab (robot icon). **OpenXR** must be ticked under *Plug-in Providers*.
3. Click **OpenXR** (below *XR Plug-in Management* on the left) and select the **Android** tab again.
4. Under **Enabled Interaction Profiles** make sure these three are listed; add missing ones with **+**:
   * **Oculus Touch Controller Profile**
   * **Meta Quest Touch Pro Controller Profile**
   * **Meta Quest Touch Plus Controller Profile**
5. Under **OpenXR Feature Groups** make sure **Meta Quest Support** is ticked.
6. Close the window. These settings are kept for later opens.

**TR**
1. **Edit → Project Settings → XR Plug-in Management** açın.
2. **Android** sekmesini (robot simgesi) seçin. *Plug-in Providers* altında **OpenXR** işaretli olmalı.
3. Soldaki **OpenXR**'a (*XR Plug-in Management* altında) tıklayın ve yine **Android** sekmesini seçin.
4. **Enabled Interaction Profiles** listesinde şu üçünün olduğundan emin olun; eksikleri **+** ile ekleyin:
   * **Oculus Touch Controller Profile**
   * **Meta Quest Touch Pro Controller Profile**
   * **Meta Quest Touch Plus Controller Profile**
5. **OpenXR Feature Groups** altında **Meta Quest Support** işaretli olmalı.
6. Pencereyi kapatın. Bu ayarlar sonraki açılışlarda korunur.

> The APK builder checks **Meta Quest Support** and stops with a message if it is still off. / APK oluşturucu **Meta Quest Support**'u kontrol eder; hâlâ kapalıysa bir mesajla durur.

### 5.3 Optional: OpenVetAtlas preferences / İsteğe bağlı: OpenVetAtlas tercihleri

**Edit → Preferences → OpenVetAtlas** contains per-computer settings (not shared with others):

**Edit → Preferences → OpenVetAtlas** bilgisayara özel ayarları içerir (başkalarıyla paylaşılmaz):

| Setting / Ayar | Default / Varsayılan | Purpose / Amaç |
| :--- | :--- | :--- |
| **İçe aktarma sonrası sor / Ask after import** | On / Açık | Shows a dialog when a bone model changes (section 9.4). / Bir kemik modeli değişince diyalog gösterir (bölüm 9.4). |
| **Senkronizasyonu aç / Enable sync** | Off / Kapalı | Copies models from an external folder tree automatically (advanced, see Wiki 3). / Harici klasör ağacından modelleri otomatik kopyalar (ileri düzey, bkz. Wiki 3). |
| **APK çıktı klasörü / APK output folder** | `<project>/Builds` | Where APK files are written (section 10). / APK dosyalarının yazıldığı klasör (bölüm 10). |

---

## 6. Run the automatic setup / Otomatik kurulumu çalıştırma

The project contains an editor tool that builds the whole laboratory for you.

Proje, laboratuvarın tamamını sizin için kuran bir editör aracı içerir.

**EN**
1. Make sure the **MainLab** scene is open (section 4, step 8).
2. In the top menu click **`Tools → OpenVetAtlas Tools → Full System Setup`**.
3. Wait until the **Console** shows:
   ```text
   [AnatomySetupTool] ✅ Kurulum tamamlandı ve sahne kaydedildi.
   ```

What it does, in order:
* Prepares the URP render pipeline for Quest, TextMeshPro resources, physics and environment materials.
* Fixes the import settings of every bone model (*Read/Write*, 32-bit index format).
* **Removes bones whose model was deleted**: their prefab goes to the Windows **Recycle Bin** and their Addressable entry is removed.
* Builds one **prefab per bone** in `Assets/Prefabs/Bones/` at the standard **2.5× real size**, with collider, physics, grabbing and anatomical pins.
* Builds the **menu data** (`Assets/Data/*_MenuData.asset`): a bone is unlocked in the menu when its model exists.
* Rebuilds the **laboratory scene** (room, tables, Smart Screen, XR rig) and **saves** `MainLab`.
* Registers every unlocked bone in **Addressables** (loaded on demand at runtime).

The Console also prints one `[BoneSize]` line per bone with its size in cm and its vertex/triangle count — a quick way to check new models.

**TR**
1. **MainLab** sahnesinin açık olduğundan emin olun (bölüm 4, adım 8).
2. Üst menüden **`Tools → OpenVetAtlas Tools → Full System Setup`**'a tıklayın.
3. **Console**'da şu satırı görene kadar bekleyin:
   ```text
   [AnatomySetupTool] ✅ Kurulum tamamlandı ve sahne kaydedildi.
   ```

Sırasıyla yaptıkları:
* Quest için URP render hattını, TextMeshPro kaynaklarını, fizik ve ortam materyallerini hazırlar.
* Her kemik modelinin içe aktarma ayarlarını düzeltir (*Read/Write*, 32-bit index).
* **Modeli silinmiş kemikleri temizler:** prefab'ı Windows **Geri Dönüşüm Kutusu**'na taşınır, Addressables kaydı kaldırılır.
* `Assets/Prefabs/Bones/` içinde **her kemik için bir prefab** üretir; standart ölçek **gerçek boyutun 2,5 katı**dır; collider, fizik, tutma ve anatomik pinler eklenir.
* **Menü verisini** üretir (`Assets/Data/*_MenuData.asset`): modeli olan kemik menüde açılır.
* **Laboratuvar sahnesini** (oda, masalar, Akıllı Ekran, XR rig) yeniden kurar ve `MainLab`'i **kaydeder**.
* Açık her kemiği **Addressables**'a kaydeder (çalışma anında ihtiyaç olunca yüklenir).

Console ayrıca her kemik için cm cinsinden boyutu ve vertex/üçgen sayısını gösteren bir `[BoneSize]` satırı yazar — yeni modelleri kontrol etmenin hızlı yolu.

---

## 7. Test in the Editor without a headset / Gözlüksüz Editor testi

**EN** — Press **▶ Play** at the top of the Editor. You can use the laboratory with mouse and keyboard:

**TR** — Editor'ün üstündeki **▶ Play** butonuna basın. Laboratuvarı fare ve klavyeyle kullanabilirsiniz:

| Key / Tuş | Function / İşlev |
| :--- | :--- |
| **Right-click + mouse** (or arrow keys / Q-E) | Look around / Etrafa bakma |
| **W A S D** (+ Left Shift) | Walk / Yürüme |
| **[M]** or **[Tab]** | Open / close the Smart Screen menu / Menüyü aç-kapat |
| **Left-click** on a menu button | Select species → system → region → (group) → bone / Tür → sistem → bölge → (grup) → kemik seçimi |
| **Left-click** or **[F]** on a bone | Grab / release / Kemiği tut-bırak |
| **Mouse wheel** (while holding) | Closer / further / Yaklaştır-uzaklaştır |
| **[R] + mouse** or **middle-click** | Rotate 360° / 360° döndür |
| **[G]** | Zero-G mid-air suspension / Havada sabitle |
| **[X]** or **[L]** | Show / hide anatomical pins / Pinleri göster-gizle |
| **Left-click** on a pin | Open / close its Latin label / Latince etiketi aç-kapat |
| **[B]** | Colored bone regions on / off (VR: hold X / A) / Renkli kemik bölgelerini aç-kapat (VR'da X / A basılı tut) |
| **Mouse over** a colored region | Shows the region name (e.g. *Os frontale*) / Bölgenin adını gösterir |
| **Scale bar** under the screen (0.5× … 3.0×) | Resizes every bone on the table; 1.0× = real size, 2.5× = default. Pins shrink and grow with the bone / Ekranın altındaki ölçek barı tüm kemikleri boyutlandırır; 1.0× = gerçek boyut, 2.5× = varsayılan. Pinler kemikle birlikte küçülüp büyür |

Press **▶ Play** again to stop. / Durdurmak için tekrar **▶ Play**'e basın.

> Menu structure / Menü yapısı: **Canis → Systema Skeletale → Columna Vertebralis → Vertebrae cervicales → Atlas, Axis, C3–C7**. Bones without a model are shown locked `[ - ]`. / Modeli olmayan kemikler kilitli `[ - ]` görünür.

---

## 8. Prepare a bone in Blender / Kemiği Blender'da hazırlama

The app reads everything it needs from the FBX file: **real size**, **mesh** and **anatomical pins**. Prepare each bone once in Blender following these rules.

Uygulama ihtiyacı olan her şeyi FBX dosyasından okur: **gerçek boyut**, **mesh** ve **anatomik pinler**. Her kemiği Blender'da bir kez şu kurallara göre hazırlayın.

### 8.1 Real size in metric units / Metrik birimde gerçek boyut

**EN**
1. Open **Scene Properties** (cone icon) → **Units**: **Unit System = Metric**, **Unit Scale = 1.000000**, **Length = Centimeters** (centimeters are easier to read).
2. Select the bone and press **N** → **Item** tab → **Dimensions**. The values must be the **real size of the specimen** (e.g. a dog atlas ≈ `7.8 × 4.4 × 2.8 cm`, femur ≈ `18 cm`).
3. If the scan is not at real size, scale it (**S**) until *Dimensions* are correct, then apply the scale: **Ctrl+A → Scale**. *Scale* in the *Item* tab must read `1.000`.
4. Do **not** enlarge the bone for the app — the app shows every bone at **2.5× real size** automatically.

**TR**
1. **Scene Properties** (koni simgesi) → **Units**: **Unit System = Metric**, **Unit Scale = 1.000000**, **Length = Centimeters** (santimetre okumayı kolaylaştırır).
2. Kemiği seçip **N** → **Item** sekmesi → **Dimensions**'a bakın. Değerler **piyesin gerçek boyutu** olmalıdır (ör. köpek atlası ≈ `7,8 × 4,4 × 2,8 cm`, femur ≈ `18 cm`).
3. Tarama gerçek boyutta değilse **S** ile *Dimensions* doğru olana kadar ölçekleyin, sonra ölçeği uygulayın: **Ctrl+A → Scale**. *Item* sekmesindeki *Scale* `1.000` olmalıdır.
4. Kemiği uygulama için **büyütmeyin** — uygulama her kemiği otomatik olarak **gerçek boyutun 2,5 katı** gösterir.

### 8.2 Position and origin / Konum ve merkez noktası

**EN** — Select the bone → **Object → Set Origin → Origin to Geometry**, then set **Location** to `0, 0, 0` and apply rotation (**Ctrl+A → Rotation**).

**TR** — Kemiği seçin → **Object → Set Origin → Origin to Geometry**, ardından **Location**'ı `0, 0, 0` yapın ve dönüşü uygulayın (**Ctrl+A → Rotation**).

### 8.3 Polygon budget (performance) / Poligon bütçesi (performans)

Meta Quest is a mobile device. Very heavy meshes make the app stutter when the bone is spawned.

Meta Quest bir mobil cihazdır. Çok ağır mesh'ler, kemik çağrıldığında uygulamanın takılmasına yol açar.

**EN**
* Target: **below ~100,000 Unity vertices per bone** (in practice about **≤ 60,000 triangles**). Unity's vertex count is usually 1–2.3× the count Blender shows, because it splits vertices at UV and normal seams. *Add New Bone* and the `[BoneSize]` Console line show the Unity numbers.
* Reduce with **Modifier Properties (wrench) → Add Modifier → Generate → Decimate**, mode **Collapse**, lower **Ratio** until the triangle count in the status bar is in budget, check that the shape still looks right, then **Ctrl+A → Apply** the modifier (or keep *Apply Modifiers* ticked at export).
* Example: the original dog atlas scan had **299,160 triangles** and made the app stutter when spawned. Decimated to about **44,900 triangles** (`Ratio ≈ 0.15`), it shows **74,032 Unity vertices**, within budget, with the same size and pins.

**TR**
* Hedef: **kemik başına ~100.000 Unity vertex altı** (pratikte yaklaşık **≤ 60.000 üçgen**). Unity UV ve normal dikişlerinde vertex'leri böldüğü için sayısı genelde Blender'daki sayının 1–2,3 katıdır. Unity sayılarını *Add New Bone* penceresi ve Console'daki `[BoneSize]` satırı gösterir.
* Azaltmak için **Modifier Properties (anahtar) → Add Modifier → Generate → Decimate**, mod **Collapse**; durum çubuğundaki üçgen sayısı bütçeye girene kadar **Ratio**'yu düşürün, şeklin bozulmadığını kontrol edin, ardından modifier'ı **Ctrl+A → Apply** ile uygulayın (veya export'ta *Apply Modifiers* işaretli kalsın).
* Örnek: köpek atlasının orijinal taraması **299.160 üçgendi** ve çağrıldığında uygulamayı takıltıyordu. Yaklaşık **44.900 üçgene** (`Ratio ≈ 0,15`) düşürüldüğünde Unity'de **74.032 vertex** gösteriyor; bütçe içinde, boyut ve pinler aynı.

### 8.4 Anatomical pins (landmarks) / Anatomik pinler (oluşum noktaları)

**EN**
1. **Add → Empty → Plain Axes**.
2. Move the Empty onto the bone surface at the landmark (tip: enable **Snapping → Face Project** to snap onto the surface).
3. Rename it (**F2**) with the prefix **`Pin_`** + the Latin (NAV) term. Underscores become spaces in the label:
   * `Pin_Caput_humeri` → *Caput humeri*
   * `Pin_Fossa_atlantis` → *Fossa atlantis*
4. Parent every pin to the bone: select the pins, then the bone last, **Ctrl+P → Object**.
5. Rules:
   * Every name must be **unique** (Blender's `.001` suffix would appear in the label).
   * Use **English letters only** — no `ı, ş, ğ, ç, ö, ü` (e.g. write `interparietale`, not `interparıetale`).
   * Delete cameras, lights and any Empty that is not a landmark: every extra childless Empty also becomes a pin.

**TR**
1. **Add → Empty → Plain Axes**.
2. Empty'yi kemik yüzeyinde oluşumun olduğu noktaya taşıyın (ipucu: yüzeye yapışması için **Snapping → Face Project** açın).
3. **F2** ile **`Pin_`** ön eki + Latince (NAV) terimle adlandırın. Alt çizgiler etikette boşluğa dönüşür:
   * `Pin_Caput_humeri` → *Caput humeri*
   * `Pin_Fossa_atlantis` → *Fossa atlantis*
4. Tüm pinleri kemiğe bağlayın: pinleri seçin, en son kemiği seçin, **Ctrl+P → Object**.
5. Kurallar:
   * Her ad **benzersiz** olmalı (Blender'ın `.001` eki etikete yansır).
   * **Yalnızca İngilizce harf** kullanın — `ı, ş, ğ, ç, ö, ü` olmasın (ör. `interparıetale` değil `interparietale`).
   * Kamera, ışık ve oluşum olmayan Empty'leri silin: fazladan her alt objesiz Empty de pin olur.

### 8.5 File name / Dosya adı

```text
{Animal}_{Bone}.fbx
```

| `{Animal}` | Menu / Menü |
| :--- | :--- |
| `Dog` | *Canis* |
| `Horse` | *Equus* |
| `Cow` | *Ruminant* |
| `Pig` | *Sus* |

**EN** — `{Bone}` uses only English letters and digits, no spaces; multi-word names in PascalCase (`Dog_OsPenis.fbx`). Use the built-in names below and the bone goes to its menu place automatically.

**TR** — `{Bone}` yalnızca İngilizce harf ve rakam içerir, boşluk olmaz; çok kelimeli adlar PascalCase yazılır (`Dog_OsPenis.fbx`). Aşağıdaki hazır adları kullanırsanız kemik menüdeki yerine otomatik yerleşir.

| Region / Bölge | Group / Grup | `{Bone}` names / adları |
| :--- | :--- | :--- |
| *Ossa Membri Thoracici* | — | `Scapula`, `Humerus`, `Radius`, `Ulna`, `Carpal`, `Metacarpal`, `Phalanx` |
| *Ossa Membri Pelvini* | — | `Coxae`, `Femur`, `Tibia`, `Fibula`, `Tarsal`, `Metatarsal`, `Pelvini_Phalanx` (→ *Phalanx*) |
| *Columna Vertebralis* | *Vertebrae cervicales* | `Atlas`, `Axis`, `C3`, `C4`, `C5`, `C6`, `C7` |
| *Columna Vertebralis* | *Vertebrae thoracicae* | `Thoracic` *(placeholder until single vertebrae are defined / tek tek omurlar tanımlanana kadar yer tutucu)* |
| *Columna Vertebralis* | *Vertebrae lumbales* | `Lumbal` *(placeholder / yer tutucu)* |
| *Columna Vertebralis* | — | `Sacrum` (→ *Os sacrum*) |
| *Columna Vertebralis* | *Vertebrae caudales* | `Caudal` *(placeholder / yer tutucu)* |
| *Skeleton Thoracis* | — | `Costa`, `Sternum` |
| *Skeleton Axiale* | — | `Cranium`, `Mandibula` |

Examples / Örnekler: `Dog_Femur.fbx`, `Dog_Axis.fbx`, `Dog_C3.fbx`, `Horse_Atlas.fbx`.

### 8.6 Export to FBX / FBX olarak dışa aktarma

**EN** — Select the bone **and** its pins, then **File → Export → FBX (.fbx)** with:

**TR** — Kemiği **ve** pinlerini seçin, ardından **File → Export → FBX (.fbx)** şu ayarlarla:

| Section / Bölüm | Setting / Ayar |
| :--- | :--- |
| **Include** | ☑ *Limit to: Selected Objects* — *Object Types*: **Empty** + **Mesh** only / yalnızca |
| **Transform** | *Scale* **1.00**, *Apply Scalings* **All Local** (default / varsayılan), *Forward* **-Z Forward**, *Up* **Y Up**, ☑ *Apply Unit*, ☑ *Use Space Transform*, ☐ *Apply Transform* |
| **Geometry** | ☑ *Apply Modifiers* |
| **Armature / Animation** | Off / Kapalı (☐ *Bake Animation*) |

**EN** — Save the file directly into the project as `Assets\Models\Bones\{Animal}_{Bone}.fbx` (e.g. `C:\Projects\OpenVetAtlas-VR\Assets\Models\Bones\Dog_Axis.fbx`). Tip: save these settings as an **Operator Preset** (the **+** next to *Operator Presets* at the top of the export window) so every bone is exported the same way.

**TR** — Dosyayı doğrudan projeye `Assets\Models\Bones\{Animal}_{Bone}.fbx` olarak kaydedin (ör. `C:\Projects\OpenVetAtlas-VR\Assets\Models\Bones\Dog_Axis.fbx`). İpucu: bu ayarları bir **Operator Preset** olarak kaydedin (export penceresinin üstündeki *Operator Presets* yanındaki **+**), böylece her kemik aynı şekilde dışa aktarılır.

### 8.7 Colored bone regions (optional) / Renkli kemik bölgeleri (isteğe bağlı)

Use this when one model contains several bones or parts, e.g. the skull (*Os frontale*, *Os parietale* …). **Pins** stay for anatomical features (foramina, processes …); **regions** are painted with materials and need no pins.

Tek modelde birden fazla kemik veya kısım varsa kullanın, ör. kafatası (*Os frontale*, *Os parietale* …). **Pinler** anatomik oluşumlar (foramen, processus …) için kalır; **bölgeler** materyalle boyanır ve pin gerektirmez.

**EN**
1. Select the mesh → **Material Properties** (red sphere icon) → add one material slot per region with **+**.
2. In **Edit Mode** (Tab) select the faces of a region, choose its slot and click **Assign**. Set the slot's **Base Color**.
3. Name the materials:

| Material name | In the app |
| :--- | :--- |
| `Bone` (or no material) | Ivory like every other bone, no label |
| `os_frontale` | Its Blender color; pointing at it shows *Os frontale* (underscore → space, first letter capital) |
| `bosluk` / `cavitas` | Black (cavities, openings), no label |
| `_anything` (leading underscore) | Its Blender color, no label |

4. Use English letters only and correct NAV spelling — the material name **is** the label.
5. Export as in 8.6. During setup the Console prints one `[BoneRegions] Dog_X` line listing every slot and its label.

**TR**
1. Mesh'i seçin → **Material Properties** (kırmızı küre simgesi) → **+** ile her bölge için bir materyal yuvası ekleyin.
2. **Edit Mode**'da (Tab) bölgenin yüzeylerini seçin, yuvasını seçip **Assign**'a tıklayın. Yuvanın **Base Color**'ını ayarlayın.
3. Materyalleri adlandırın:

| Materyal adı | Uygulamada |
| :--- | :--- |
| `Bone` (veya materyal yok) | Diğer kemikler gibi fildişi, etiket yok |
| `os_frontale` | Blender rengi; üzerine gelince *Os frontale* yazar (alt çizgi → boşluk, ilk harf büyük) |
| `bosluk` / `cavitas` | Siyah (boşluklar, açıklıklar), etiket yok |
| `_herhangi` (alt çizgiyle başlayan) | Blender rengi, etiket yok |

4. Yalnızca İngilizce harf ve doğru NAV yazımı kullanın — materyal adı **etiketin kendisidir**.
5. 8.6'daki gibi dışa aktarın. Kurulumda Console her yuvayı ve etiketini listeleyen bir `[BoneRegions] Dog_X` satırı yazar.

In the app, **[B]** (VR: **hold X / A**) turns the region colors off and on; a short **X / A** press still toggles the pins. / Uygulamada **[B]** (VR'da **X / A basılı tut**) bölge renklerini kapatıp açar; kısa **X / A** basışı pinleri açıp kapatmaya devam eder.

---

## 9. Add the bone to the app / Kemiği uygulamaya ekleme

### 9.1 Bring the model into Unity / Modeli Unity'ye alma

**EN** — If you exported directly into `Assets\Models\Bones\`, just switch to Unity: it imports the file automatically. Otherwise drag the `.fbx` from Windows Explorer into the **Project** window folder **`Assets/Models/Bones`**. Do not create or copy `.meta` files yourself; Unity creates them.

**TR** — Doğrudan `Assets\Models\Bones\` içine export ettiyseniz Unity'ye geçmeniz yeterli: dosyayı otomatik içe aktarır. Aksi halde `.fbx` dosyasını Windows Gezgini'nden **Project** penceresindeki **`Assets/Models/Bones`** klasörüne sürükleyin. `.meta` dosyalarını kendiniz oluşturmayın veya kopyalamayın; Unity oluşturur.

### 9.2 Register with "Add New Bone" / "Add New Bone" ile kaydetme

**EN**
1. After the import a dialog offers **Add New Bone'u aç / Open Add New Bone** — click it. (Or open **`Tools → OpenVetAtlas Tools → Add New Bone`** and pick the model from the **Model** list.)
2. Check the five sections of the window:
   | Section | What to check |
   | :--- | :--- |
   | **1. File name** | Name follows `{Animal}_{Bone}`; shows the key (e.g. `Dog_Axis`). |
   | **2. Import settings** | If *Read/Write* or *32-bit index* shows ✘, click **Fix import settings**. |
   | **3. Mesh / Quest budget** | Unity vertex and triangle count; warning above 100,000 vertices → go back to 8.3. |
   | **4. Blender Pin_* empties** | Lists the pins that will be created; warns about names like `Empty.001`. |
   | **5. Menu & registration** | Built-in names (table in 8.5) have a fixed region. Other names: choose the region and type the Latin menu name. |
3. Click **Kaydet: Prefab + Menü + Addressables / Register**. The prefab, the menu entry and the Addressable entry are created; the bone is now unlocked in the menu.
4. Run **`Tools → OpenVetAtlas Tools → Full System Setup`** once more to refresh the scene, then test with **▶ Play** (section 7).

**TR**
1. İçe aktarmadan sonra açılan diyalogda **Add New Bone'u aç / Open Add New Bone**'a tıklayın. (Veya **`Tools → OpenVetAtlas Tools → Add New Bone`** açıp **Model** listesinden modeli seçin.)
2. Penceredeki beş bölümü kontrol edin:
   | Bölüm | Kontrol |
   | :--- | :--- |
   | **1. Dosya adı** | Ad `{Hayvan}_{Kemik}` kuralına uyuyor; anahtarı gösterir (ör. `Dog_Axis`). |
   | **2. İçe aktarma** | *Read/Write* veya *32-bit index* ✘ ise **Ayarları düzelt / Fix import settings**'e tıklayın. |
   | **3. Mesh / Quest bütçesi** | Unity vertex ve üçgen sayısı; 100.000 vertex üzerinde uyarı → 8.3'e dönün. |
   | **4. Blender Pin_* empty'leri** | Oluşacak pinleri listeler; `Empty.001` gibi adlar için uyarır. |
   | **5. Menü ve kayıt** | Hazır adların (8.5'teki tablo) bölgesi sabittir. Diğer adlarda bölgeyi seçip Latince menü adını yazın. |
3. **Kaydet: Prefab + Menü + Addressables / Register**'a tıklayın. Prefab, menü kaydı ve Addressables kaydı oluşturulur; kemik artık menüde açıktır.
4. Sahneyi yenilemek için **`Tools → OpenVetAtlas Tools → Full System Setup`**'ı bir kez daha çalıştırın, ardından **▶ Play** ile test edin (bölüm 7).

> Bones that are not in the built-in table are saved in `Assets/Data/BoneCatalog.asset` (region + menu name). / Hazır tabloda olmayan kemikler `Assets/Data/BoneCatalog.asset` dosyasına (bölge + menü adı) kaydedilir.

### 9.3 Check the size / Boyutu kontrol etme

**EN** — In the Console find the `[BoneSize] Dog_X` line from the last setup. `world size cm` is the size in the app (**2.5 × real size**): a 7.8 cm atlas shows about 19.6 cm. If the number is far off (e.g. 0.1 cm or several meters), the model was not exported at real size — go back to 8.1.

**TR** — Console'da son kurulumdan kalan `[BoneSize] Dog_X` satırını bulun. `world size cm`, uygulamadaki boyuttur (**2,5 × gerçek boyut**): 7,8 cm'lik atlas yaklaşık 19,6 cm görünür. Sayı çok farklıysa (ör. 0,1 cm veya birkaç metre) model gerçek boyutta export edilmemiştir — 8.1'e dönün.

### 9.4 Update or remove a bone / Kemiği güncelleme veya kaldırma

**EN**
* **Update:** export again with the **same file name** over the old file. Unity shows a dialog; choose **Yalnızca bunları güncelle / Rebuild these only**. Pins from the new FBX replace the old ones.
* **Remove:** delete the `.fbx` (and its `.meta`) from `Assets/Models/Bones/`. The next **Full System Setup** or APK build moves its prefab to the Recycle Bin, removes its Addressable entry and shows it locked in the menu.
* **Edit pins in Unity without Blender:** **`Tools → OpenVetAtlas Tools → Anatomical Pin Editor`** (see Wiki 3, section 5).

**TR**
* **Güncelleme:** aynı **dosya adıyla** eski dosyanın üzerine yeniden export edin. Unity bir diyalog gösterir; **Yalnızca bunları güncelle / Rebuild these only**'yi seçin. Yeni FBX'teki pinler eskilerin yerine geçer.
* **Kaldırma:** `.fbx` dosyasını (ve `.meta`'sını) `Assets/Models/Bones/` içinden silin. Bir sonraki **Full System Setup** veya APK derlemesi prefab'ı Geri Dönüşüm Kutusu'na taşır, Addressables kaydını kaldırır ve kemik menüde kilitli görünür.
* **Pinleri Blender'sız Unity'de düzenleme:** **`Tools → OpenVetAtlas Tools → Anatomical Pin Editor`** (bkz. Wiki 3, bölüm 5).

### 9.5 Share the bone on GitHub / Kemiği GitHub'da paylaşma

**EN** — Always commit each file **together with its `.meta`** file: the `.fbx` and `.fbx.meta`, the `.prefab` and `.prefab.meta`. The `.meta` file holds the bone's ID (GUID), which the prefab, the scene and Addressables use to find it, and its import settings. Without it, Unity gives the file a new ID on every computer, and the project opens with missing references for everyone who downloads it. Never delete `.meta` files to "clean up". Files to commit:
* `Assets/Models/Bones/{Key}.fbx` + `.meta`
* `Assets/Prefabs/Bones/{Key}.prefab` + `.meta`
* `Assets/Data/*.asset` (menus; `BoneCatalog.asset` for bones not in the built-in table)
* `Assets/AddressableAssetsData/AssetGroups/Default Local Group.asset`

**TR** — Her dosyayı **`.meta` dosyasıyla birlikte** commit edin: `.fbx` ile `.fbx.meta`, `.prefab` ile `.prefab.meta`. `.meta` dosyası kemiğin kimliğini (GUID) ve içe aktarma ayarlarını taşır; prefab, sahne ve Addressables kemiği bu kimlikle bulur. `.meta` olmazsa Unity her bilgisayarda dosyaya yeni bir kimlik verir ve projeyi indiren herkes için kırık referanslarla açılır. "Temizlik" için `.meta` dosyalarını silmeyin. Commit edilecek dosyalar:
* `Assets/Models/Bones/{Key}.fbx` + `.meta`
* `Assets/Prefabs/Bones/{Key}.prefab` + `.meta`
* `Assets/Data/*.asset` (menüler; hazır tabloda olmayan kemikler için `BoneCatalog.asset`)
* `Assets/AddressableAssetsData/AssetGroups/Default Local Group.asset`

---

## 10. Build the Quest APK / Quest APK'sını üretme

**EN**
1. Save your work (**Ctrl+S**) and make sure the Console has no red errors (click **Clear** first, then check).
2. Click **`Tools → OpenVetAtlas Tools → Build Quest VR APK`**.
3. The builder runs automatically:
   1. Applies the Android / OpenXR / Quest settings and switches to Android if needed.
   2. Runs **Full System Setup** (section 6).
   3. Checks that **Meta Quest Support** is on (section 5.2).
   4. Picks the next version number and increases the internal version code.
   5. Builds the **Addressables** (bone bundles).
   6. Builds the **APK** (IL2CPP + Gradle).
4. **The first build takes long (15–60 minutes)** — later builds are much faster. Unity may look frozen; watch the progress bar.
5. When it is finished the Console shows:
   ```text
   [AutoBuilder] [OpenVetAtlas Auto-Build] 4/4: APK BAŞARIYLA OLUŞTURULDU! Dosya: …\Builds\OpenVetAtlasVR_V1.apk | … | Boyut: … MB
   ```
6. The APK is in the project's **`Builds`** folder (or the folder set in *Preferences → OpenVetAtlas*). File names count up automatically:
   ```text
   Builds\OpenVetAtlasVR_V1.apk
   Builds\OpenVetAtlasVR_V2.apk
   Builds\OpenVetAtlasVR_V3.apk …
   ```
   Old APKs are never overwritten. Older files with other names (e.g. `OpenVetAtlas_VR_V2.apk`) are ignored when counting.

**TR**
1. Çalışmanızı kaydedin (**Ctrl+S**) ve Console'da kırmızı hata olmadığından emin olun (önce **Clear**'a tıklayıp sonra bakın).
2. **`Tools → OpenVetAtlas Tools → Build Quest VR APK`**'ya tıklayın.
3. Oluşturucu otomatik olarak:
   1. Android / OpenXR / Quest ayarlarını uygular, gerekirse Android'e geçer.
   2. **Full System Setup**'ı çalıştırır (bölüm 6).
   3. **Meta Quest Support**'un açık olduğunu kontrol eder (bölüm 5.2).
   4. Sıradaki sürüm numarasını seçer ve iç sürüm kodunu artırır.
   5. **Addressables**'ı (kemik paketleri) derler.
   6. **APK**'yı derler (IL2CPP + Gradle).
4. **İlk derleme uzun sürer (15–60 dakika)** — sonrakiler çok daha hızlıdır. Unity donmuş gibi görünebilir; ilerleme çubuğunu izleyin.
5. Bittiğinde Console'da şu görünür:
   ```text
   [AutoBuilder] [OpenVetAtlas Auto-Build] 4/4: APK BAŞARIYLA OLUŞTURULDU! Dosya: …\Builds\OpenVetAtlasVR_V1.apk | … | Boyut: … MB
   ```
6. APK, projenin **`Builds`** klasöründedir (veya *Preferences → OpenVetAtlas*'da ayarlanan klasörde). Dosya adları otomatik artar:
   ```text
   Builds\OpenVetAtlasVR_V1.apk
   Builds\OpenVetAtlasVR_V2.apk
   Builds\OpenVetAtlasVR_V3.apk …
   ```
   Eski APK'ların üzerine yazılmaz. Farklı adlı eski dosyalar (ör. `OpenVetAtlas_VR_V2.apk`) sayımda dikkate alınmaz.

---

## 11. Install the APK on Meta Quest / APK'yı Meta Quest'e kurma

### 11.1 Enable Developer Mode (once) / Geliştirici Modunu açma (bir kez)

**EN**
1. Sign in at **https://developers.meta.com** with the Meta account used on the headset and create (or join) a **developer organization** (free; Meta may ask you to verify the account).
2. On your phone open the **Meta Horizon** app → **Menu → Devices** → select the headset → **Headset settings → Developer Mode** → turn it **on**.
3. Restart the headset.

**TR**
1. Gözlükte kullanılan Meta hesabıyla **https://developers.meta.com** adresine giriş yapın ve bir **geliştirici organizasyonu** oluşturun (veya birine katılın; ücretsizdir, Meta hesabı doğrulamanızı isteyebilir).
2. Telefonda **Meta Horizon** uygulamasını açın → **Menü → Cihazlar** → gözlüğü seçin → **Gözlük ayarları → Geliştirici Modu** → **açın**.
3. Gözlüğü yeniden başlatın.

### 11.2 Install / Kurulum

**EN — Method A (recommended): Meta Quest Developer Hub (MQDH) or SideQuest**
1. Install **Meta Quest Developer Hub** (https://developers.meta.com/horizon/downloads/) or **SideQuest** (https://sidequestvr.com/setup-howto) on the PC.
2. Connect the headset with a **USB-C data cable**. Put the headset on and accept **Allow USB debugging** (tick *Always allow from this computer*).
3. Drag and drop `OpenVetAtlasVR_V{n}.apk` onto the MQDH device page (*Apps* → drop the file) or onto the SideQuest window.

**EN — Method B: ADB (command line)** — Unity's Android tools include `adb`:
```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r "C:\Projects\OpenVetAtlas-VR\Builds\OpenVetAtlasVR_V1.apk"
```
`-r` replaces an older installed version and keeps the app's data.

**TR — Yöntem A (önerilen): Meta Quest Developer Hub (MQDH) veya SideQuest**
1. Bilgisayara **Meta Quest Developer Hub** (https://developers.meta.com/horizon/downloads/) veya **SideQuest** (https://sidequestvr.com/setup-howto) kurun.
2. Gözlüğü **USB-C veri kablosu** ile bağlayın. Gözlüğü takıp **USB hata ayıklamaya izin ver** isteğini kabul edin (*Bu bilgisayardan her zaman izin ver* işaretleyin).
3. `OpenVetAtlasVR_V{n}.apk` dosyasını MQDH cihaz sayfasına (*Apps* → dosyayı bırakın) veya SideQuest penceresine sürükleyip bırakın.

**TR — Yöntem B: ADB (komut satırı)** — Unity'nin Android araçları `adb` içerir; yukarıdaki komutu PowerShell'de çalıştırın. `-r` eski kurulu sürümün yerine geçer ve uygulama verisini korur.

### 11.3 Launch / Başlatma

**EN** — In the headset press the **Meta** button → **Library** → filter **Unknown Sources** → **OpenVetAtlas VR**.

**TR** — Gözlükte **Meta** butonuna basın → **Kitaplık (Library)** → filtreden **Bilinmeyen Kaynaklar (Unknown Sources)** → **OpenVetAtlas VR**.

---

## 12. Troubleshooting / Sorun giderme

| Problem / Sorun | Solution / Çözüm |
| :--- | :--- |
| Hub: *"not a valid Unity project"* when adding the folder / klasör eklerken *"geçerli bir Unity projesi değil"* | You selected the outer ZIP folder. Select the folder that **directly contains `Assets`** (section 3, step 5). / Dıştaki ZIP klasörünü seçtiniz. **İçinde doğrudan `Assets` bulunan** klasörü seçin. |
| Hub asks to change/upgrade the Editor version / Hub sürüm değiştirmeyi/yükseltmeyi soruyor | Install and choose **`6000.6.12f1`** (section 2). Do not upgrade the project. / **`6000.6.12f1`** kurun ve seçin. Projeyi yükseltmeyin. |
| Unity opens in **Safe Mode** / **Güvenli Mod**'da açılıyor | Open the Console and read the first red error. Usually packages are still downloading: check the internet connection, then **Exit Safe Mode**. If it persists, close Unity, delete the project's `Library` folder and open again (the next open is long). / Console'daki ilk kırmızı hatayı okuyun. Genelde paketler henüz inmemiştir: interneti kontrol edip **Exit Safe Mode**. Devam ederse Unity'yi kapatın, projenin `Library` klasörünü silip yeniden açın (açılış uzun sürer). |
| *"Android Build Target geçişi başarısız oldu"* / Android platform greyed out | Android module missing → Hub → Installs → ⚙ → **Add modules** (section 2). / Android modülü eksik → Hub → Installs → ⚙ → **Add modules**. |
| *"OpenXR Meta Quest özellikleri kapalı…"* | Re-enable **Meta Quest Support** and the controller profiles (section 5.2). / **Meta Quest Support** ve kumanda profillerini yeniden açın (bölüm 5.2). |
| Gradle: *"Unable to establish loopback connection"* | Windows Firewall / antivirus / VPN blocks Unity's Java from connecting to the local computer. Allow `java.exe` from `…\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\` (or pause the VPN) and build again. / Güvenlik duvarı / antivirüs / VPN, Unity'nin Java'sının yerel bağlantısını engelliyor. `…\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\` içindeki `java.exe`'ye izin verin (veya VPN'i durdurun) ve tekrar derleyin. |
| Gradle fails with path errors / yol hataları | Move the project to a short path without spaces or Turkish characters (e.g. `C:\Projects\OpenVetAtlas-VR`). / Projeyi boşluksuz, Türkçe karaktersiz kısa bir yola taşıyın. |
| App installs but shows a black screen or does not start on Quest / Gözlükte siyah ekran veya açılmıyor | **Meta Quest Support** was off during the build (section 5.2). Fix it and build again. / Derlemede **Meta Quest Support** kapalıydı; düzeltip yeniden derleyin. |
| Bone missing in the menu / Kemik menüde yok | Run **`Tools → OpenVetAtlas Tools → Validate Bone Catalog`** and read the Console: wrong file name or no region → rename the file or register it with *Add New Bone*. / Console'u okuyun: dosya adı yanlış veya bölgesi yok → dosyayı yeniden adlandırın veya *Add New Bone* ile kaydedin. |
| Bone far too small or too big / Kemik çok küçük veya çok büyük | Check *Dimensions* in Blender (section 8.1) and re-export. The `[BoneSize]` Console line must be ≈ 2.5 × real size. / Blender'da *Dimensions*'ı kontrol edip yeniden export edin. `[BoneSize]` ≈ 2,5 × gerçek boyut olmalı. |
| App stutters when a bone is spawned / Kemik çağrılınca takılma | The mesh is too heavy → Decimate (section 8.3). / Mesh çok ağır → Decimate (bölüm 8.3). |
| Strange pins such as "Empty 001" / "Empty 001" gibi tuhaf pinler | Delete extra Empties, cameras and lights in Blender, rename pins with `Pin_` and re-export (section 8.4). / Blender'da fazla Empty/kamera/ışıkları silin, pinleri `Pin_` ile adlandırıp yeniden export edin. |
| `adb` says *unauthorized* / `adb` *unauthorized* diyor | Put the headset on and accept **Allow USB debugging**. / Gözlüğü takıp **USB hata ayıklamaya izin ver**'i kabul edin. |

---

## 13. Quick reference / Hızlı başvuru

| Menu / Menü | Purpose / Amaç |
| :--- | :--- |
| `Tools → OpenVetAtlas Tools → Full System Setup` | Full setup: prefabs (2.5× real size), menu, Addressables, scene; removes bones whose model was deleted. / Tam kurulum; modeli silinen kemikleri temizler. |
| `Tools → OpenVetAtlas Tools → Add New Bone` | Check and register one bone. / Tek kemiği kontrol et ve kaydet. |
| `Tools → OpenVetAtlas Tools → Rebuild All Bones` | Rebuild all bone prefabs, menu and Addressables (scene unchanged). / Tüm kemik prefab'larını, menüyü ve Addressables'ı yeniden üret (sahne değişmez). |
| `Tools → OpenVetAtlas Tools → Anatomical Pin Editor` | Place / edit pins inside Unity. / Unity içinde pin yerleştir/düzenle. |
| `Tools → OpenVetAtlas Tools → Validate Bone Catalog` | Read-only report of all bone models (Console). / Tüm kemik modellerinin salt okunur raporu. |
| `Tools → OpenVetAtlas Tools → Build Quest VR APK` | Build `Builds/OpenVetAtlasVR_V{n}.apk`. / APK üret. |
| `Tools → OpenVetAtlas Tools → Build PC VR (Windows)` | Build `Builds/PC/OpenVetAtlasVR_PC_V{n}/` for HTC Vive / Vive Pro and other PC VR headsets (run with SteamVR; share the whole folder). Switches the active platform to Windows. / HTC Vive / Vive Pro ve diğer PC VR gözlükleri için Windows derlemesi (SteamVR ile çalışır; klasörün tamamını paylaşın). Aktif platformu Windows'a geçirir. |

| Path / Yol | Content / İçerik |
| :--- | :--- |
| `Assets/Models/Bones/` | Bone FBX files `{Animal}_{Bone}.fbx` / Kemik FBX dosyaları |
| `Assets/Prefabs/Bones/` | Generated bone prefabs (do not edit by hand) / Üretilen kemik prefab'ları (elle düzenlemeyin) |
| `Assets/Data/` | Menu data and `BoneCatalog.asset` / Menü verisi ve `BoneCatalog.asset` |
| `Assets/Scenes/MainLab.unity` | The laboratory scene / Laboratuvar sahnesi |
| `Builds/` | Built APKs / Üretilen APK'lar |

**More detail / Daha fazla ayrıntı:** [Wiki 1 – User Guide & VR Controls](Wiki/1-User-Guide-and-VR-Controls.md) · [Wiki 3 – Adding Bones & Blender](Wiki/3-Adding-New-Bones-and-Blender-Workflow.md) · [Wiki 4 – APK Build & Installation](Wiki/4-APK-Build-and-Quest-Installation.md) · [CONTRIBUTING.md](CONTRIBUTING.md)
