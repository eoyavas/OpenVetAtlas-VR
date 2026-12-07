# 🦴 3. Adding New Bones & Blender Workflow / Yeni Kemik ve Pin Ekleme Rehberi

**OpenVetAtlas VR (oVa)** discovers bone models from their **file name** inside the Unity project. Any contributor can add a bone on any operating system: copy the model into `Assets/Models/Bones/`, open **`Tools -> Anatomi VR -> Add New Bone`**, check the report and click **Register**. No C# changes and no external folders are needed.

**OpenVetAtlas VR (oVa)**, kemik modellerini Unity projesi içindeki **dosya adından** tanır. Her katkıcı, işletim sistemi fark etmeksizin yeni bir kemik ekleyebilir: modeli `Assets/Models/Bones/` klasörüne kopyalayın, **`Tools -> Anatomi VR -> Add New Bone`** penceresini açın, raporu kontrol edin ve **Kaydet (Register)** butonuna basın. C# kodu değiştirmek veya harici bir klasör kullanmak gerekmez.

> **Requirements / Gereksinimler:** Unity `6000.6.12f1` **with the Android Build Support module** (Unity Hub → *Installs* → *Add modules*). / Unity `6000.6.12f1` **ve Android Build Support modülü** kurulu olmalıdır (Unity Hub → *Installs* → *Add modules*).
>
> **First open after cloning / Klonladıktan sonra ilk açılış:** After cloning, Unity's first open of the project may switch off four OpenXR features for Android. Open **Edit > Project Settings > XR Plug-in Management > OpenXR**, select the **Android** tab and re-enable: **Meta Quest Support** (*OpenXR Feature Groups* list), and the **Oculus Touch**, **Meta Quest Touch Pro** and **Meta Quest Touch Plus** controller profiles (add any that are missing to the *Enabled Interaction Profiles* list at the top with the **+** button). Later opens do not change them again. Do not commit `Assets/XR/Settings/OpenXR Package Settings.asset` or `ProjectSettings/BuildProfileUtilityOpenXR.asset`. / Klonladıktan sonra Unity projeyi ilk açtığında Android için dört OpenXR özelliğini kapatabilir. **Edit > Project Settings > XR Plug-in Management > OpenXR** altında **Android** sekmesini seçin ve şunları yeniden etkinleştirin: **Meta Quest Support** (*OpenXR Feature Groups* listesi) ile **Oculus Touch**, **Meta Quest Touch Pro** ve **Meta Quest Touch Plus** kontrolcü profilleri (eksik olanları üstteki *Enabled Interaction Profiles* listesine **+** düğmesiyle ekleyin). Sonraki açılışlarda tekrar değişmezler. `Assets/XR/Settings/OpenXR Package Settings.asset` ve `ProjectSettings/BuildProfileUtilityOpenXR.asset` dosyalarını commit etmeyin.
>
> **Do not commit** changes to `Assets/XR/Settings/OpenXR Package Settings.asset` or `ProjectSettings/BuildProfileUtilityOpenXR.asset` in a bone PR — Unity may rewrite them on your machine. Revert them before committing (`git restore <file>`). / Kemik PR'larında `Assets/XR/Settings/OpenXR Package Settings.asset` ve `ProjectSettings/BuildProfileUtilityOpenXR.asset` değişikliklerini **commit etmeyin** — Unity bunları makinenizde yeniden yazabilir. Commit öncesi geri alın (`git restore <dosya>`).

---

## 🏷️ 1. File Naming Convention / Dosya Adlandırma Kuralı

```text
Assets/Models/Bones/{Animal}_{Bone}.fbx      (or .obj)
```

| `{Animal}` | Species in menu / Menüdeki tür |
| :--- | :--- |
| `Dog` | *Canis* (Köpek) |
| `Horse` | *Equus* (At) |
| `Cow` | *Ruminant* (Sığır) |
| `Pig` | *Sus* (Domuz) |

**Rules / Kurallar:**
* `{Animal}` is written exactly as in the table (case-sensitive). / `{Animal}` tablodaki gibi yazılır (büyük/küçük harf duyarlı).
* `{Bone}` uses only ASCII letters and digits — **no spaces, hyphens or Turkish characters** (`ç, ğ, ı, ö, ş, ü`). / `{Bone}` yalnızca İngilizce harf ve rakam içerir — **boşluk, tire veya Türkçe karakter kullanılmaz**.
* **Multi-word bones are written in PascalCase** (each word starts with a capital letter, no separator). / **Çok kelimeli kemik adları PascalCase yazılır** (her kelime büyük harfle başlar, arada ayraç yoktur):
  * *Os penis* → `Dog_OsPenis.fbx` → key `Dog_OsPenis`, menu name "Os penis"
  * *Os cordis* → `Cow_OsCordis.fbx`
* An underscore after `{Animal}_` is used **only** as a region qualifier when the same bone exists in two regions: `Dog_Pelvini_Phalanx.fbx` (*Phalanx* of the pelvic limb). / `{Animal}_` sonrasındaki ikinci alt çizgi **yalnızca** aynı kemik iki bölgede bulunduğunda bölge niteleyicisi olarak kullanılır.
* The **Addressable key** is the file name with the first letter of the bone capitalised: `Dog_humerus.fbx` → `Dog_Humerus`. New files should already start with a capital letter. / **Addressable anahtarı**, kemik adının ilk harfi büyütülmüş dosya adıdır. Yeni dosyalar zaten büyük harfle başlamalıdır.
* Prefer **`.fbx`** — only FBX can carry the Blender `Pin_*` landmarks. If both `.fbx` and `.obj` exist for the same key, the `.fbx` is used. / Mümkünse **`.fbx`** kullanın — `Pin_*` noktalarını yalnızca FBX taşıyabilir.

### Built-in Bone Names / Hazır Kemik Adları

These bones already have a menu slot (shown locked `[ - ]` until a model exists). Use exactly these `{Bone}` names and the bone is placed in its region automatically:

Aşağıdaki kemiklerin menüde yeri hazırdır (model eklenene kadar kilitli `[ - ]` görünür). Bu `{Bone}` adlarını aynen kullanırsanız kemik otomatik olarak ilgili bölgeye yerleşir:

| Region / Bölge | `{Bone}` → menu name / menü adı |
| :--- | :--- |
| *Ossa Membri Thoracici* | `Scapula`, `Humerus`, `Radius`, `Ulna`, `Carpal`, `Metacarpal`, `Phalanx` |
| *Ossa Membri Pelvini* | `Coxae`, `Femur`, `Tibia`, `Fibula`, `Tarsal`, `Metatarsal`, `Pelvini_Phalanx` (→ *Phalanx*) |
| *Columna Vertebralis* | `Atlas` (dog only / yalnızca köpek, C1), `Cervical` (→ *Vertebrae cervicales*; other animals / diğer türler), `Thoracic` (→ *Vertebrae thoracicae*), `Lumbal` (→ *Vertebrae lumbales*), `Sacrum` (→ *Os sacrum*), `Caudal` (→ *Vertebrae caudales*) |
| *Skeleton Thoracis* | `Costae`, `Sternum` |
| *Skeleton Axiale* | `Cranium`, `Mandibula` |

Any other name (e.g. `Dog_Axis.fbx`, `Dog_OsPenis.fbx`) is also accepted: the **Add New Bone** window asks for its region and NAV menu name once and stores them in `Assets/Data/BoneCatalog.asset`.

Listede olmayan adlar da (ör. `Dog_Axis.fbx`, `Dog_OsPenis.fbx`) kabul edilir: **Add New Bone** penceresi bölgeyi ve NAV menü adını bir kez sorar ve `Assets/Data/BoneCatalog.asset` dosyasına kaydeder.

---

## 🎨 2. Preparing the Model in Blender / Modelin Blender'da Hazırlanması

1. **Mesh budget / Poligon bütçesi:** Keep one bone **below ~100,000 vertices** for Meta Quest (use *Decimate* if needed). Above 65,535 vertices the 32-bit index format is required (the window sets it). These limits use the **Unity** vertex count shown in *Add New Bone*: Unity splits vertices at UV and normal seams, so it is usually 1.0–2.3× the count Blender shows (e.g. *Dog_Atlas*: 149,572 in Blender, 341,780 in Unity, 299,160 triangles in both). / Meta Quest için bir kemik **~100.000 vertex altında** tutulmalıdır (gerekirse *Decimate*). 65.535 vertex üzerinde 32-bit index formatı gerekir (pencere bunu ayarlar). Bu sınırlar *Add New Bone* penceresindeki **Unity** vertex sayısına göredir: Unity UV ve normal dikişlerinde köşeleri böler, bu yüzden sayı genellikle Blender'dakinin 1,0–2,3 katıdır (ör. *Dog_Atlas*: Blender'da 149.572, Unity'de 341.780; üçgen sayısı ikisinde de 299.160).
2. **Anatomical landmarks (pins) / Anatomik noktalar (pinler):** For each landmark add an **Empty** (`Add -> Empty -> Plain Axes`), snap it onto the bone surface and name it with the prefix **`Pin_`** followed by the Latin (NAV) term. Underscores become spaces in the label: / Her anatomik oluşum için bir **Empty** ekleyin, kemik yüzeyine yapıştırın ve **`Pin_`** ön eki + Latince (NAV) terimle adlandırın. Alt çizgiler etikette boşluğa dönüşür:
   * `Pin_Caput_humeri` → *Caput humeri*
   * `Pin_Tuberculum majus` → *Tuberculum majus*
   * `Pin_Fossa_olecrani` → *Fossa olecrani*

   The `Pin_` prefix is **recommended for new bones**. Empties without the prefix also become pins (childless Empties whose name is not on the importer's skip list such as `Camera`, `Light`, `Root`); the 8 built-in dog bones use unprefixed Empties like `Caput_humeri`, which is why *Add New Bone* lists them as information, not as an error. / **Yeni kemiklerde `Pin_` ön eki önerilir.** Ön eki olmayan Empty'ler de pin olur (alt objesi olmayan ve `Camera`, `Light`, `Root` gibi atlanan adlardan olmayan Empty'ler); hazır 8 köpek kemiği `Caput_humeri` gibi öneksiz Empty'ler kullanır, bu yüzden *Add New Bone* bunları hata değil bilgi olarak listeler.
3. **Keep the scene clean / Sahneyi temiz tutun:**
   * Every pin name must be **unique** (Blender's automatic `.001` suffix would end up in the label). / Her pin adı **benzersiz** olmalıdır (Blender'ın eklediği `.001` etikete yansır).
   * Delete cameras, lights and any Empty that is not a landmark before exporting — every unprefixed, childless Empty becomes a pin. *Add New Bone* **warns** about Empties that still have a Blender default name (`Empty`, `Empty.001`, `Cube.002` …). / Dışa aktarmadan önce kamera, ışık ve anatomik nokta olmayan Empty'leri silin — ön eksiz ve alt objesi olmayan her Empty pin olur. *Add New Bone*, Blender varsayılan adını taşıyan Empty'ler (`Empty`, `Empty.001`, `Cube.002` …) için **uyarı** verir.
4. **Export / Dışa aktarma:** `File -> Export -> FBX`, include *Mesh* and *Empty*, apply transforms, and save directly as `Assets/Models/Bones/{Animal}_{Bone}.fbx`. / *Mesh* ve *Empty* dahil edilerek doğrudan `Assets/Models/Bones/{Animal}_{Bone}.fbx` olarak kaydedin.

---

## ➕ 3. Registering the Bone in Unity / Kemiğin Unity'de Kaydedilmesi

Open / Açın: **`Tools -> Anatomi VR -> Add New Bone`**, select the model from the **Model** list (or select it in the Project window first) and check the five sections:

| Section / Bölüm | What it checks / Kontrol |
| :--- | :--- |
| **1. File name / Dosya adı** | Naming convention, resulting Addressable key, OBJ warning, duplicate keys. / Adlandırma kuralı, Addressable anahtarı, OBJ uyarısı, çakışan anahtarlar. |
| **2. Import settings / İçe aktarma** | *Read/Write* and *Index Format = 32-bit*. Click **"Fix import settings"** if either is ✘. / İkisinden biri ✘ ise **"Ayarları düzelt"** butonuna basın. |
| **3. Mesh / Quest budget** | Vertex and triangle count; warning above 100,000 vertices. / Vertex ve üçgen sayısı; 100.000 vertex üzerinde uyarı. |
| **4. Blender Pin_* empties** | Lists every `Pin_*` Empty, then unprefixed Empties that are imported as pins too (info), then Empties with Blender default names such as `Empty.001` (warning). If the bone already has a prefab, all of them **replace** its current landmarks. / Önce `Pin_*` Empty'leri, sonra pin olarak içe aktarılan öneksiz Empty'leri (bilgi), en son `Empty.001` gibi Blender varsayılan adlı Empty'leri (uyarı) listeler; prefab varsa hepsi mevcut etiketlerin **yerine geçer**. |
| **5. Menu & registration / Menü ve kayıt** | Region (built-in bones: fixed; other bones: choose region + NAV menu name), material, prefab and Addressable status. / Bölge, materyal, prefab ve Addressable durumu. |

Click **"Kaydet: Prefab + Menü + Addressables / Register"**. The tool:

**"Kaydet / Register"** butonuna basın. Araç şunları yapar:

1. Builds `Assets/Prefabs/Bones/{Key}.prefab` (realistic scale, convex `MeshCollider`, `Rigidbody`, `XRGrabInteractable`, pre-baked collision mesh and pin normals). / Prefab'ı oluşturur (gerçekçi ölçek, collider, fizik, tutma ve önceden pişirilmiş pin normalleri).
2. Uses `Assets/Materials/Bones/{Key}_Unlit.mat` if it exists, otherwise `Bone_Default_Unlit.mat`. / Varsa kemiğe özel materyali, yoksa varsayılan materyali kullanır.
3. Regenerates the menu data (`Assets/Data/*_MenuData.asset`, `AnatomyMenu_All.asset`) — the bone is now **unlocked** in the Smart Screen. / Menü verisini yeniden üretir — kemik Akıllı Ekran'da **açılır**.
4. Adds/updates the Addressable entry `{Key}` in *Default Local Group*. / *Default Local Group* içine `{Key}` Addressable kaydını ekler.

The open scene is **not** modified. Edit-mode preview buttons in `MainLab` refresh the next time **`Tools -> Anatomi VR -> Otomatik Sistem Kurulumu`** is run.

Açık sahne **değiştirilmez**. `MainLab` içindeki düzenleme modu önizleme butonları bir sonraki **Otomatik Sistem Kurulumu** çalıştırıldığında güncellenir.

**Files to commit / Commit edilecek dosyalar:** the model (+ `.meta`), `Assets/Prefabs/Bones/{Key}.prefab` (+ `.meta`), `Assets/Data/*.asset` (incl. `BoneCatalog.asset` for non-built-in bones) and `Assets/AddressableAssetsData/AssetGroups/Default Local Group.asset`.

---

## 🔁 4. Updating an Existing Bone / Mevcut Kemiği Güncelleme

When the **content** of a model in `Assets/Models/Bones/` changes (re-export or replacement), Unity shows a dialog after the import instead of rebuilding silently. The check compares the file's SHA-256 with the content the prefab was last built from (stored per machine in `Library/AnatomiVR/BoneModelHashes.json`, never committed). Opening a fresh clone, rebuilding the Library or using *Reimport* on an unchanged file shows no dialog; the first time a bone is seen its current content is taken as the baseline.

`Assets/Models/Bones/` içindeki bir modelin **içeriği** değiştiğinde (yeniden dışa aktarma veya değiştirme) Unity sessizce yeniden kurulum yapmaz, içe aktarma sonrasında bir diyalog gösterir. Kontrol, dosyanın SHA-256 değerini prefab'ın en son üretildiği içerikle karşılaştırır (makineye özel `Library/AnatomiVR/BoneModelHashes.json` içinde tutulur, commit edilmez). Yeni bir klonu açmak, Library'yi yeniden oluşturmak veya değişmemiş bir dosyada *Reimport* kullanmak diyalog açmaz; bir kemik ilk kez görüldüğünde mevcut içeriği referans olarak kaydedilir.

**Registered bones (prefab and menu region exist) / Kayıtlı kemikler (prefab'ı ve menü bölgesi olan):**
* **Yalnızca bunları güncelle / Rebuild these only** *(default)* — rebuilds only the prefabs of the models in this import, then the menu data and Addressables. Other bone prefabs and the scene are not changed. / *(varsayılan)* Yalnızca bu içe aktarmadaki modellerin prefab'larını, ardından menü verisini ve Addressables'ı günceller; diğer kemik prefab'larına ve sahneye dokunulmaz.
* **Daha sonra / Later** — nothing happens. / Hiçbir şey yapılmaz.
* **Tüm kemikleri yeniden üret / Rebuild all bones** — rebuilds every bone prefab (same as the menu command `Tools -> Anatomi VR -> Tüm Kemikleri Yeniden Üret (Rebuild All Bones)`). Use it only on purpose: it can also change prefabs of bones you did not touch. / Tüm kemik prefab'larını yeniden üretir (menüdeki *Tüm Kemikleri Yeniden Üret* komutuyla aynı). Yalnızca bilinçli olarak kullanın: dokunmadığınız kemiklerin prefab'larını da değiştirebilir.

**New bones (no prefab or no menu region yet) / Yeni kemikler (henüz prefab'ı veya menü bölgesi olmayan):** a second dialog offers **Add New Bone'u aç / Open Add New Bone**, with the model already selected (section 3). / İkinci bir diyalog, model seçili olarak **Add New Bone** penceresini açmayı önerir (bölüm 3).

To turn these dialogs off, untick the option under *Preferences -> Anatomi VR*. / Bu diyalogları kapatmak için *Preferences -> Anatomi VR* altındaki seçeneği kaldırın.

Landmarks: if the new FBX contains `Pin_*` empties they replace the prefab's landmarks; otherwise landmarks saved with the Pin Editor are kept.

Etiketler: yeni FBX `Pin_*` içeriyorsa prefab'daki etiketlerin yerine geçer; içermiyorsa Pin Düzenleyici ile kaydedilen etiketler korunur.

---

## 🖱️ 5. Unity In-Editor "Click-to-Place" Pin Tool / Unity İçi Pin Düzenleyici

You can also add, rename, move, or delete anatomical landmarks directly inside the Unity Editor without opening Blender:

Blender'ı açmadan anatomik noktaları doğrudan Unity içinde ekleyebilir, yeniden adlandırabilir, taşıyabilir veya silebilirsiniz:

1. Open **`Tools -> Anatomi VR -> Anatomik Etiket (Pin) Düzenleyici`**. The list contains every prefab in `Assets/Prefabs/Bones/`. / Liste `Assets/Prefabs/Bones/` içindeki tüm prefab'ları içerir.
2. Select the bone and click **"🔍 Sahneye Çağır ve Odaklan"**.
3. Type the Latin name in **"Yeni Etiket Adı (Latince)"** and click **"🖱️ Yüzeye Tıklayarak Pin Ekleme Modunu Aç"**.
4. **Left-click** on the bone surface in the Scene View to place the pin. / Scene ekranında kemik yüzeyine **sol tıklayın**.
5. Click **"💾 Prefab'a Kaydet"** to save and pre-bake the normals into the prefab.

---

## 🗂️ 6. Optional: External Folder Sync / Opsiyonel: Harici Klasör Senkronizasyonu

For authors who keep their scans in an external folder tree, Unity can copy newer models into the project automatically. This is **off by default** and stored per machine (EditorPrefs — never committed).

Taramalarını harici bir klasör ağacında tutan yazarlar için Unity, daha yeni modelleri projeye otomatik kopyalayabilir. Bu özellik **varsayılan olarak kapalıdır** ve makineye özeldir (EditorPrefs — repoya girmez).

Enable it under / Açmak için: **`Unity -> Settings (macOS) / Edit -> Preferences (Windows) -> Anatomi VR`** → *Senkronizasyonu aç / Enable sync* and choose the root folder:

```text
<Root>/
├── Canis/                         # Dog / Köpek
│   └── Systema Skeletale/
│       └── Ossa Membri Thoracici/
│           └── Humerus/           → Assets/Models/Bones/Dog_Humerus.fbx (existing Dog_humerus.fbx is overwritten in place)
├── Equus/                         # Horse / At   (legacy folder name "Equide" is also accepted)
├── Ruminant/                      # Cattle / Sığır
└── Sus/                           # Pig / Domuz
```

* The newest `.fbx` (or `.obj`) inside each bone folder is copied every 2 seconds while Unity is open; spaces in folder names are removed (`Os Penis` → `OsPenis`). / Her kemik klasöründeki en yeni model, Unity açıkken 2 saniyede bir kopyalanır; klasör adlarındaki boşluklar kaldırılır.
* Copied models trigger the same confirmation dialog as in section 4. / Kopyalanan modeller 4. bölümdeki onay diyaloğunu tetikler.
* The same page also sets the **APK output folder** (default `<project>/Builds`). / Aynı sayfada **APK çıktı klasörü** de ayarlanır.

---

## 🧰 7. Menu Reference & Troubleshooting / Menü Özeti ve Sorun Giderme

| Menu / Menü | Purpose / Amaç |
| :--- | :--- |
| `Tools -> Anatomi VR -> Otomatik Sistem Kurulumu` | Full setup: URP, materials, all bone prefabs, menu data, scene (rebuilt and saved), Addressables. / Tam kurulum (sahne yeniden oluşturulur ve kaydedilir). |
| `Tools -> Anatomi VR -> Add New Bone` | Validate and register one bone (scene untouched). / Tek kemiği doğrula ve kaydet. |
| `Tools -> Anatomi VR -> Tüm Kemikleri Yeniden Üret (Rebuild All Bones)` | Rebuild every bone prefab, menu data and Addressables (scene untouched). / Tüm kemik prefab'larını, menü verisini ve Addressables'ı yeniden üretir (sahne değişmez). |
| `Tools -> Anatomi VR -> Anatomik Etiket (Pin) Düzenleyici` | Click-to-place landmark editor. / Yüzeye tıklayarak pin düzenleyici. |
| `Tools -> Anatomi VR -> Quest VR APK Oluştur` | Auto-versioned Meta Quest APK (see [4. APK Build](4-APK-Build-and-Quest-Installation)). |
| `Tools -> Anatomi VR -> Kemik Kataloğunu Doğrula (Validate Bone Catalog)` | Read-only report of every bone model, key, material, prefab, region and naming problem (Console). / Salt okunur katalog raporu (Console). |

| Problem / Sorun | Fix / Çözüm |
| :--- | :--- |
| *"name must be '{Animal}_{Bone}'"* / *"invalid animal code"* | Rename the file in the Project window (keeps the `.meta` GUID). / Dosyayı Project penceresinde yeniden adlandırın. |
| Bone does not appear in the menu / Kemik menüde görünmüyor | Run *Validate Bone Catalog*; a bone without a region must be registered with *Add New Bone*. / Bölgesi olmayan kemik *Add New Bone* ile kaydedilmelidir. |
| Mesh looks split or broken / Mesh parçalı görünüyor | Section 2 → *Fix import settings* (32-bit index format). |
| Unexpected pins (e.g. "Empty.001") / Beklenmeyen pinler | Remove extra Empties/cameras/lights in Blender and re-export (section 2.3). |
| Low FPS on Quest / Quest'te düşük FPS | Decimate the mesh below ~100,000 Unity vertices (section 2.1). / Mesh'i ~100.000 Unity vertex altına indirin (bölüm 2.1). |
| `git status` shows `OpenXR Package Settings.asset` / `BuildProfileUtilityOpenXR.asset` | `git restore` both files; do not commit them. / İki dosyayı `git restore` ile geri alın; commit etmeyin. |
