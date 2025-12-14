using Microsoft.AspNetCore.Mvc;
using OrchardCore.ContentManagement;
using OrchardCore.Queries;

namespace MyCompany.Website.Controllers
{
    // ⭐ กำหนดให้ Controller นี้เป็นหน้าแรก
    [Route("/")]
    public class ProductController : Controller
    {
        private readonly IQueryManager _queryManager;

        public ProductController(IQueryManager queryManager)
        {
            _queryManager = queryManager;
        }

        // ⭐ หน้า /
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var query = await _queryManager.GetQueryAsync("allProductList");

            if (query == null)
            {
                return NotFound("Lucene query 'allProductList' not found");
            }

            var result = await _queryManager.ExecuteQueryAsync(
                query,
                new Dictionary<string, object>()
            );

            var products = result.Items
                .Cast<ContentItem>()
                .ToList();

            return View(products);
        }
    }
}
