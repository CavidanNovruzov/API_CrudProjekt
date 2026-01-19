using Microsoft.AspNetCore.Mvc;
using API_CrudProject.Data;
using API_CrudProject.Entitties;
using API_CrudProject.Services;

namespace API_CrudProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _productService.GetAll();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var existingProduct = await _productService.GetById(id);
        if (existingProduct == null)
            return NotFound("Product was not found");
        return Ok(existingProduct);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        var createdProduct = await _productService.Create(product);
        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Product>> Update(int id, Product product)
    {
        var updated = await _productService.Update(id, product);
        if (updated == null)
            return NotFound("Product not found");

        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {

        var deleted = await _productService.Delete(id);

        if (deleted == null)
        {
            return NotFound("Product was not found");
        }
         return NoContent();
    }
    
}


