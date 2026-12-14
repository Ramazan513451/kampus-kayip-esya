using CampusLostFound.Models;

namespace CampusLostFound.Data;

public static class SampleItemData
{
    public static IReadOnlyList<string> Categories { get; } = new[]
    {
        "Elektronik",
        "Cüzdan ve Kart",
        "Anahtar",
        "Çanta ve Kıyafet",
        "Kitap ve Kırtasiye",
        "Diğer"
    };

    public static IReadOnlyList<string> CampusLocations { get; } = new[]
    {
        "Merkez Kütüphane",
        "Mühendislik Fakültesi",
        "Merkez Yemekhane",
        "Öğrenci Merkezi",
        "Spor Salonu",
        "A Blok Amfiler"
    };

    public static IReadOnlyList<Item> Items { get; } = new[]
    {
        new Item
        {
            Id = 1,
            Title = "Siyah Kablosuz Kulaklık Kutusu",
            Type = ItemType.Found,
            Category = "Elektronik",
            CampusLocation = "Merkez Kütüphane",
            ItemDate = new DateTime(2026, 12, 6),
            Description = "2. kat sessiz çalışma salonundaki cam kenarı masaların birinin altında bulundu. Şarj kutusunun kapağında hafif çizikler mevcut.",
            VerificationQuestion = "Kulaklık kutusunun markası nedir ve Bluetooth eşleşme adı nasıl görünüyor?"
        },
        new Item
        {
            Id = 2,
            Title = "Kahverengi Deri Kartlık ve Öğrenci Kimliği",
            Type = ItemType.Lost,
            Category = "Cüzdan ve Kart",
            CampusLocation = "Merkez Yemekhane",
            ItemDate = new DateTime(2026, 12, 5),
            Description = "Öğle yemeği sırasında yemekhane çıkışındaki turnikelerin yakınında düşürdüm. İçinde öğrenci kimliğim ve ulaşım kartım bulunuyor.",
            VerificationQuestion = "Kartlığın içindeki öğrenci kimliğinin bölüm bilgisi nedir?"
        },
        new Item
        {
            Id = 3,
            Title = "Mavi Kapaklı Analiz Ders Notu Defteri",
            Type = ItemType.Found,
            Category = "Kitap ve Kırtasiye",
            CampusLocation = "A Blok Amfiler",
            ItemDate = new DateTime(2026, 12, 4),
            Description = "A-104 amfisinde ders bitiminde arka sırada bırakılmış halde bulundu. İç kapağında el yazısı ile haftalık program notu var.",
            VerificationQuestion = "Defterin ilk sayfasının sağ üst köşesinde yazan isim veya numara nedir?"
        },
        new Item
        {
            Id = 4,
            Title = "Gri Sırt Çantası Yağmurluğu ve Anahtarlık",
            Type = ItemType.Lost,
            Category = "Anahtar",
            CampusLocation = "Mühendislik Fakültesi",
            ItemDate = new DateTime(2026, 12, 3),
            Description = "Bilgisayar laboratuvarı koridorundaki oturma banklarında üç adet ev anahtarı takılı metal bir anahtarlık kaybettim.",
            VerificationQuestion = "Anahtarlığın ucundaki bez parçası veya figür ne renktedir?"
        },
        new Item
        {
            Id = 5,
            Title = "Lacivert Katlanabilir Şemsiye",
            Type = ItemType.Found,
            Category = "Çanta ve Kıyafet",
            CampusLocation = "Öğrenci Merkezi",
            ItemDate = new DateTime(2026, 12, 2),
            Description = "Kafeterya girişindeki şemsiyelikte akşam saatlerine kadar sahipsiz kaldığı için danışmaya teslim edildi. Ahşap saplı model.",
            VerificationQuestion = "Şemsiyenin tutma sapının alt kısmında hangi harf veya işaret kazılı?"
        },
        new Item
        {
            Id = 6,
            Title = "İnce Çerçeveli Numaralı Gözlük",
            Type = ItemType.Lost,
            Category = "Diğer",
            CampusLocation = "Spor Salonu",
            ItemDate = new DateTime(2026, 12, 1),
            Description = "Soyunma odası dolaplarının önündeki bankta siyah sert kılıfıyla birlikte unutulmuş olabilir.",
            VerificationQuestion = "Gözlük kılıfının iç astar rengi ve yanında bulunan temizleme bezinin deseni nedir?"
        }
    };

    public static IReadOnlyList<Item> Filter(
        ItemType? type,
        string? category,
        string? campusLocation,
        string? searchQuery)
    {
        IEnumerable<Item> query = Items;

        if (type.HasValue)
        {
            query = query.Where(item => item.Type == type.Value);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(item => string.Equals(item.Category, category, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(campusLocation))
        {
            query = query.Where(item => string.Equals(item.CampusLocation, campusLocation, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            var term = searchQuery.Trim();
            query = query.Where(item =>
                item.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.CampusLocation.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                item.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query
            .OrderByDescending(item => item.ItemDate)
            .ThenBy(item => item.Id)
            .ToList();
    }

    public static Item? GetById(int id) => Items.FirstOrDefault(item => item.Id == id);
}
