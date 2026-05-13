using System.Collections.Generic;

namespace ArraySearch
{
    /// <summary>
    /// Запускає всі зареєстровані методи пошуку та повертає список результатів.
    /// </summary>
    public class SearchEngine
    {
        private readonly List<ISearchMethod> _methods = new List<ISearchMethod>
        {
            new SequentialSearch(),
            new FibonacciSearch(),
            new InterpolationSearch(),
            new HashSearch()
        };

        /// <summary>
        /// Виконує пошук <paramref name="target"/> у масиві <paramref name="arr"/>
        /// усіма зареєстрованими методами.
        /// </summary>
        public List<SearchResult> SearchAll(int[] arr, int target)
        {
            var results = new List<SearchResult>(_methods.Count);
            foreach (var method in _methods)
                results.Add(method.Search(arr, target));
            return results;
        }
    }
}
