using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        HolidayService service = new HolidayService();

        Console.WriteLine("API verileri yükleniyor...");
        await service.LoadAllAsync();
        Console.WriteLine("Veriler yüklendi!\n");

        while (true)
        {
            Console.WriteLine("===== PublicHolidayTracker =====");
            Console.WriteLine("1. Tatil listesini göster (yıl seçmeli)");
            Console.WriteLine("2. Tarihe göre tatil ara (gg-aa)");
            Console.WriteLine("3. İsme göre tatil ara");           // ← BURASI ARTIK WriteLine
            Console.WriteLine("4. Tüm tatilleri göster (2023–2025)");
            Console.WriteLine("5. Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    Console.Write("Yıl giriniz (2023/2024/2025): ");
                    int year = int.Parse(Console.ReadLine());

                    var holidays = service.GetHolidaysByYear(year);

                    Console.WriteLine($"\n{year} yılı tatilleri:");
                    foreach (var h in holidays)
                        Console.WriteLine($"{h.date} - {h.localName}");

                    Console.WriteLine("\nDevam için Enter...");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Write("Tarih (aa-gg): ");
                    string dayMonth = Console.ReadLine();

                    var found = service.SearchByDate(dayMonth);
                    if (found == null)
                        Console.WriteLine("Tatil bulunamadı.\n");
                    else
                        Console.WriteLine($"{found.date} - {found.localName}\n");

                    Console.WriteLine("Devam için Enter...");
                    Console.ReadLine();
                    break;

                case "3":
                    Console.Write("Tatil adı: ");
                    string name = Console.ReadLine();

                    var results = service.SearchByName(name);
                    if (results.Count == 0)
                        Console.WriteLine("Sonuç yok.\n");
                    else
                    {
                        foreach (var h in results)
                            Console.WriteLine($"{h.date} - {h.localName}");
                    }

                    Console.WriteLine("\nDevam için Enter...");
                    Console.ReadLine();
                    break;

                case "4":
                    var all = service.GetAll();
                    Console.WriteLine("Tüm tatiller:");
                    foreach (var h in all)
                        Console.WriteLine($"{h.date} - {h.localName}");

                    Console.WriteLine("\nDevam için Enter...");
                    Console.ReadLine();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Geçersiz seçim.\n");
                    Console.WriteLine("Devam için Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
