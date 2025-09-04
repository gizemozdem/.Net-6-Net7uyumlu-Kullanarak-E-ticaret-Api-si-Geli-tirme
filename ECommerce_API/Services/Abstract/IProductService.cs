using Entities;
using Entities.DTO;
using Entities.Models;

namespace ECommerce_API.Services.Abstract
{
    public interface IProductService
    {
        Task<ServiceResponse<ProductDTO>> AddProduct(ProductDTO productDTO); //ekleme
        Task<ServiceResponse<int>> DeleteProduct(int id);//silme
        Task<ServiceResponse<ProductDTO>> UpdateProduct(ProductDTO productDTO);//güncelleme
        Task<ServiceResponse<IEnumerable<ProductDTO>>>GetAll();//tüm öğeleri döndürme
        Task<ServiceResponse<ProductDTO>>GetAll(string productName);//ilgili product döndür
        Task<ServiceResponse<ProductDTO>> GetProduct(string productName);//ilgili product dönsün
        Task<ServiceResponse<List<Product>>>GetProdutsByCategory(int categoryId);//kategoriye ait ürüleri döndür
        Task<ServiceResponse<List<Product>>> SearchProducts(string searchText); //arama çubuğu
        Task<ServiceResponse<ProductSearchResult>> GetProduct(int page); //sayfalama

    }
}
