using API_CrudProject.Entitties;

namespace API_CrudProject.Services;

public interface IProductService
{
    Task<List<Product>> GetAll();
    Task<Product> GetById(int id);
    Task<Product> Create(Product product);
    Task<Product> Update(int id, Product product);   
    Task<Product> Delete(int id);
}
