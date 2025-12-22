using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrchardCore.ContentManagement;
using OrchardCore.Queries;

namespace OrchardProductCatalog.Pages.Product
{
    public class IndexModel : PageModel
    {
        private readonly IQueryManager _queryManager;

        public IndexModel(IQueryManager queryManager)
        {
            _queryManager = queryManager;
        }

        public List<ContentItem> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            var query = await _queryManager.GetQueryAsync("allProductList");

            if (query == null)
            {
                return;
            }

            var result = await _queryManager.ExecuteQueryAsync(
                query,
                new Dictionary<string, object>()
            );

            Products = result.Items
                .Cast<ContentItem>()
                .ToList();

        }
    }
}
