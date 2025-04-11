namespace CajaMenu.Components.Pages
{
    public class TempCategory
    {
        public string Name { get; set; }
        public List<TempProduct> Products { get; set; }
    }

    public class TempProduct
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Amount { get; set; } = 1;
        public string ImageUrl { get; set; }
    }

    public class TempClient
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<TempProduct> Products { get; set; }
    }
}
