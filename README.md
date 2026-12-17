# TourApp v2 · Mac və VS Code

## Hazır ZIP-i əvvəlki bazaya qoşmaq

**TourAppDb-ni silmə.** Köhnə proqramı bağla. Yeni ZIP-i ayrıca aç. VS Code-da yeni qovluğun içində TourApp.sln, Domain, Repository, Service və TourApp birlikdə görünməlidir. Bu təlimat yalnız hazır ZIP üçündür.

### 1. SQL bağlantısını köçür

Köhnə layihədəki `TourApp/appsettings.json` faylını Finder və ya VS Code ilə yeni layihənin içindəki `TourApp` qovluğuna kopyala. Fayl `TourApp.csproj` ilə yanaşı olmalıdır. Köhnə faylda yeni sa şifrən artıq yazılıb. Database dəyərini `TourAppDb` saxla. Nümunə fayla şifrə yazma. .gitignore real faylı və build qovluqlarını nəzərə almır.

Köhnə faylı tapa bilməsən, yeni layihədə `TourApp/appsettings.example.json` faylının surətini eyni qovluqda `appsettings.json` adlandır. Yalnız surətdə Password= hissəsini doldur.

### 2. Docker Desktop-u aç və yeni layihənin terminalında bunları işə sal

```bash
docker start mssql
dotnet restore
dotnet tool restore
dotnet build
```

**Hər hansı əmr uğursuz olsa, həmin addımda dayan.** Bu mərhələ bazadakı qeydlərə toxunmur. Yeni paket və yeni container lazım deyil.

### 3. Təkrarları yoxla

Mühüm məlumatların varsa əvvəl SQL Server-də bazanın ehtiyat nüsxəsini götür. Layihə qovluğunun surəti SQL məlumatlarının ehtiyat nüsxəsi deyil.

VS Code-da SQL Server bağlantısını seç. Yeni qovluqdakı **CheckTours.sql** faylını açıb SQL sorğusu kimi Run et. Bu sorğu yalnız oxuyur. SQL bazasının adını əvvəl dəyişmisənsə, fayldakı USE sətrini uyğunlaşdır.

- Nəticə cədvəlində sətir yoxdursa, 4-cü addıma keç.
- Sətirlər görünürsə, hər qrupda bütün beş sahəsi eyni olan turlar var. ID-ləri qeyd et. Köhnə tətbiqdə Turlar → Yenilə ilə səhv təkrarı düzəlt. Tarix, ad, istiqamət, qiymət və tutumdan birinin faktiki fərqli olması kifayətdir. Təkcə böyük-kiçik hərf fərqi kifayət etmir. Qeydləri silməyə ehtiyac yoxdur. Yoxlamanı təkrarla.
- Köhnə məlumatları dəyişmədən ayrıca sınaq istəyirsənsə, yalnız yeni appsettings.json-da baza adını istifadə olunmayan `TourAppDbV2` kimi seç. Bu variant boş baza yaradacaq, köhnə hesablar avtomatik köçməyəcək. Yeni baza üçün 3-cü addım lazım deyil.

### 4. Migration tətbiq et

Yeni qovluğun terminalında bir dəfə işə sal.

```bash
dotnet ef database update --project Repository --startup-project TourApp
```

Köhnə bazada EF artıq tətbiq olunmuş InitialCreate mərhələsini ötürür və TourDetails mərhələsini tətbiq edir. Hər iki migration ZIP-də var. Yeni migration yaratma. Yeni mərhələ tam təkrarı əvvəlcədən yoxlayır, turun adı üçün limiti 150-yə qaldırır, axtarış sütunlarının hərf müqayisəsini müəyyənləşdirir və beş sahəyə birgə unikal indeks qoyur. Əvvəlki turlar, rezervasiyalar və istifadəçilər avtomatik silinmir. Mövcud tarixlər date olaraq qalır.

Əgər “Təkrarlanan turlar var” mesajı gəlsə, 3-cü addıma qayıt. Konsolun öz mesajları tətbiq daxilində işləyir. Terminalda EF aləti quraşdırma xətasının texniki mətnini göstərə bilər. Şifrə və bağlantı sətrini paylaşma.

### 5. Proqramı aç

Done. gördükdən sonra işlət.

```bash
dotnet run --project TourApp
```

Eyni bazanı seçmisənsə, əvvəlki hesabınla daxil ol. Şifrələr bu tədris layihəsində açıq saxlanılır və yazarkən görünür. Yalnız uydurma test məlumatlarından istifadə et. Sonrakı açılışlarda Docker Desktop və mssql işləyirsə yalnız sonuncu əmr kifayətdir.

## İstifadə

- Menyuda 0 geri qaytarır, giriş və əsas menyuda proqramı bağlayır. Əməliyyat içində `exit` menyuya qaytarır. Ctrl+C proqramı dayandırır. Boş sətirdə Ctrl+D girişi bitirir.
- Hər sualda 3 cəhd var. Adi Enter yeniləmədə əvvəlki dəyəri saxlayır, istəyə bağlı filtri keçir. Təkcə boşluqlar səhv sayılır. Sonda bütün məlumatlar etibarlı olduqda yazı aparılır.
- Tarix gg.aa.iiii, qiymət 0.10–999999.99, tutum 1–500. Qiymət filtrində 0 aşağı sərhəd kimi qəbul edilir. Hər iki tarix sahəsi saat saxlamır. Tarix cihazın yerli gününə görə hesablanır.
- Eyni adlı turda hətta yalnız qiymət fərqlidirsə ayrıca qeyd yaratmaq olar. Eyni ad və tarixli turları ID ilə ayır. Keçmiş turun tarixini yeniləyərkən yeni tarixi bugünə və ya gələcəyə çək.
- Rezervasiya yaradılarkən ödəniləcək məbləğ həmin anın adambaşına qiyməti ilə hesablanır. Tarixi qiymət bazada ayrıca saxlanmır. Cancel tarixçəni saxlayır, Delete təsdiqdən sonra silir.
- Yeni qeydiyyatda e-poçt 100, şifrə 64 simvolla məhdudlaşır. Köhnə məlumatlar qısaldılmasın deyə mövcud SQL sütunlarının ölçüləri saxlanılıb. Köhnə qaydalarla yaradılmış qeyd yenilənəndə yeni yoxlamalardan keçməlidir.

## Təqdimatdan əvvəl sınaq

| Yoxlama | Gözlənilən nəticə |
|---|---|
| ID üçün 007, -0, abc | Üç mesaj və menyuya dönüş |
| Ad üçün A1, sonra Məktəb turu | Eyni sahə təkrarlanır və ikinci cavab keçir |
| Qiymət üçün 0.09, 1 000, 65,50 | Sonuncu qəbul olunur və 65.50 AZN göstərilir |
| Beş eyni sahə, sonra yalnız tutumu dəyiş | Tam təkrar rədd olunur, fərqli tutum qəbul edilir |
| 10 yerə 4 və 3 rezervasiya, sonra daha 4 | Sorğu rədd olunur, 3 boş yer göstərilir |
| İlk 4 yeri 7 et | Öz yeri iki dəfə sayılmır və 0 boş yer qalır |
| Həmin 7 yeri iki dəfə ləğv et | 7 boş yer qalır və tarixçə saxlanılır |
| Ləğv olunmuş rezervasiyanı yenilə | Ad və yer soruşulmadan xəbərdarlıq göstərilir |
| Rezervasiyanın ortasında exit | Yeni qeyd yaranmır |
| 3 yer, 65 AZN | 195.00 AZN |
| Eyni qiymət və ya yer sayı | ID kiçikdən böyüyə sıralanır |
| QƏB, ŞƏKİ, SUMQAYIT, İSMAYILLI, NƏR | Uyğun qeyd varsa hərf registrindən asılı olmayaraq tapılır |
| Proqramı bağla və aç | Əvvəl yazılmış məlumatlar qalır |

CheckLetters.sql əlavə, yalnız oxuyan SQL sınağıdır. SQL Server-də beş nümunənin hər birində “Uyğundur” gözlənilir.

## Kodun quruluşu

Domain modelləri, enum-ları və filtrləri saxlayır. Repository EF Core ilə sorğu, SQL sıralaması və tranzaksiyaları idarə edir. Service DTO-ları çevirir, biznes qaydalarını yoxlayır. TourApp daxilində Controllers sualların sırasını, Helpers/Inputs giriş formatını, exit və cəhdləri idarə edir. ErrorHandler gözlənilən xətaları Azərbaycan dilində göstərir. HTTP, async/await və avtomatik seed istifadə edilmir.

PDF-dəki hər iki modelin Create, GetAll, GetById, Update və Delete metodları ayrıca saxlanılıb. Əlavə metodlar TourService və BookingService-dədir. Register və Login AuthService-dədir. PDF-in ən azı 10 commit tələbi üçün sonrakı məşqdə mərhələləri özün yazıb yoxladıqca Git-ə əlavə et. ZIP-də uydurma commit tarixçəsi yoxdur.

Təklif olunan məşq sırası — solution və reference-lar, Domain, filtrlər, DbContext, migration, Generic Repository, konkret repository-lər, Unit of Work, DTO-lar, validator-lar, servislər, giriş qaydaları, controller-lər və sınaqlar.
