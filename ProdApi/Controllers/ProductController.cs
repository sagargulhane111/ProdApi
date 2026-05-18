using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdApi.Data;
using ProdApi.Models;

namespace ProdApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext dbContext ;

        public ProductController(AppDbContext _dbContext)
        {
            dbContext = _dbContext;
        }

        [HttpGet]
        public List<Product> Get()
        {
            var products = dbContext.Products.ToList();
            return products;
        }

        [HttpPost]
        public ActionResult Post(Product product)
        {
            dbContext.Products.Add(product);
            dbContext.SaveChanges();

            return Ok(product);

        }
    }
}
