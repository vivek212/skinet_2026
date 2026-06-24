using Core.Entities;
using Core.Interfaces;

namespace Core.Specifications;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(ProductSpecParameters specParameters) : base(x =>
        (string.IsNullOrEmpty(specParameters.Search) || x.Name.ToLower().Contains(specParameters.Search)) &&
        (specParameters.Brands.Count == 0 || specParameters.Brands.Contains(x.Brand)) &&
        (specParameters.Types.Count == 0 || specParameters.Types.Contains(x.Type)))
    {

        ApplyPaging(specParameters.PageSize * (specParameters.PageIndex - 1), 
            specParameters.PageSize);

        switch (specParameters.Sort)
        {
            case "priceAsc":
                AddOrderBy(p => p.Price);
                break;
            case "priceDesc":
                AddOrderByDescending(p => p.Price);
                break;
            default:
                AddOrderBy(p => p.Name);
                break;
        }
    }
}