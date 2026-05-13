namespace ArraySearch
{
    /// <summary>
    /// Результат роботи одного методу пошуку.
    /// </summary>
    public class SearchResult
    {
        /// <summary>Назва методу пошуку.</summary>
        public string MethodName { get; set; }

        /// <summary>Індекс знайденого елемента або -1.</summary>
        public int Index { get; set; }

        /// <summary>Час виконання в мілісекундах.</summary>
        public double ElapsedMs { get; set; }

        /// <summary>Чи знайдений елемент.</summary>
        public bool Found => Index >= 0;
    }
}
