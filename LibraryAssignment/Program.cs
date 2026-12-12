using System;

class Program
{
    static void Main()
    {
        // 01: أسعار الكتب
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        // 02: عدد النسخ على الأرفف
        int[,] shelfCopies =
        {
            { 3, 5 },
            { 1, 4 }
        };
        Console.WriteLine(shelfCopies[1, 0]);

        // 03: رسالة الترحيب
        PrintWelcomeMessage();

        // 04: عنوان الكتاب
        PrintBookTitle("Clean Code");

        // 05: إضافة صفحات بدون ref
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages); // متوقع: 400

        // 06: تعديل عنصر داخل المصفوفة
        double[] discountPrices = { 25.5, 40.0 };
        ApplyDiscount(discountPrices);
        Console.WriteLine(discountPrices[0]); // متوقع: 20.5

        // 07: إضافة صفحات باستخدام ref
        int pagesByRef = 400;
        AddBonusPagesByRef(ref pagesByRef);
        Console.WriteLine(pagesByRef); // متوقع: 450

        // 08: استبدال المصفوفة كاملة
        ReplaceArray(ref discountPrices);
        Console.WriteLine(discountPrices.Length); // متوقع: 3

        // 09: استدعاء المعامل الاختياري
        PrintBookInfo("The Hobbit");
        PrintBookInfo("The Hobbit", 310);

        // 10: معاملات مسماة، مع كتابة pages قبل title
        PrintBookInfo(pages: 310, title: "The Hobbit");
    }

    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"{title} - {pages} pages");
    }
}