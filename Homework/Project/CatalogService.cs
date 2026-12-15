using System;
using System.Collections.Generic;
using System.Text;

namespace Project
{
    public class CatalogService
    {
        public void PrintCategory(Category category, int level)
        {
            string indent = new string('-', level * 2);

            int totalProducts = CountProductsInBranch(category);

            Console.WriteLine($"{indent}{category.Name} (Товаров: {totalProducts})");

            foreach (var subCat in category.SubCategories)
            {
                PrintCategory(subCat, level + 1);
            }
            
        }

        public int CountProductsInBranch(Category category)
        {
            int count = category.Products.Count;

            foreach (var subCat in category.SubCategories)
            {
                count += CountProductsInBranch(subCat);
            }
            return count;
        }

        public List<Product> SearchProducts(Category root, string searchTerm)
        {
            List<Product> foundProducts = new List<Product>();
            string lowerSearchTerm = searchTerm.ToLower();

            SearchRecursive(root, lowerSearchTerm, foundProducts);
            return foundProducts;
        }

        private void SearchRecursive(Category category, string searchTerm, List<Product> found)
        {
            foreach (var product in category.Products)
            {
                if (product.Name.ToLower().Contains(searchTerm))
                {
                    found.Add(product);
                }
            }

            foreach(var subCat in category.SubCategories)
            {
                SearchRecursive(subCat, searchTerm, found);
            }
        }

        public List<Product> FilterByPrice(Category root, decimal minPrice, decimal maxPrice)
        {
            List<Product> result = new List<Product>();
            FilterRecursive(root, minPrice, maxPrice, result);
            return result;
        }

        private void FilterRecursive(Category category, decimal min, decimal max, List<Product> result)
        {
            foreach (var product in category.Products)
            {
                if(product.Price >= min && product.Price <= max)
                {
                    result.Add(product);
                }
            }
            foreach (var sub in category.SubCategories)
            {
                FilterRecursive(sub, min, max, result);
            }
        }

        public decimal CalculateTotalPrice(List<Product> products)
        {
            return products.Sum(product => product.Price);
        }
    }
}
