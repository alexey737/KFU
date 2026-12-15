

namespace Project
{
    public class Category
    {
        public string Name;
        public List<Product> Products;
        public List<Category> SubCategories;
        public Category(string name)
        {
            Name = name;
            Products = new List<Product>();
            SubCategories = new List<Category>();
        }
    }
}
