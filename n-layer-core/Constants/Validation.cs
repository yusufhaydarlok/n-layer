namespace n_layer_core.Constants
{
    public static class Validation
    {
        public static class Product
        {
            public static class Rules
            {
                public const int NameMinLength = 3;
                public const int NameMaxLength = 50;

                public const int StockMinCreate = 1;
                public const int StockMinUpdate = 0;
                public const int StockMax = 1000;

                public const decimal MinPriceExclusive = 0m;
                public const int MinCategoryIdExclusive = 0;
            }

            public static class Messages
            {
                public const string NameRequired = "Ürün ismi gereklidir.";
                public static readonly string NameLength =
                    $"Ürün ismi {Rules.NameMinLength} ile {Rules.NameMaxLength} karakter arasında olmalıdır.";
                public const string NameAlreadyExists = "Bu isimde bir ürün zaten mevcut.";

                public const string PriceGreaterThanZero = "Ürün fiyatı 0'dan büyük olmalıdır.";

                public static readonly string StockCreateRange =
                    $"Stok adedi {Rules.StockMinCreate} ile {Rules.StockMax} arasında olmalıdır.";
                public static readonly string StockUpdateRange =
                    $"Stok adedi {Rules.StockMinUpdate} ile {Rules.StockMax} arasında olmalıdır.";

                public const string CategoryRequired = "Kategori seçimi zorunludur.";
            }
        }
    }
}
