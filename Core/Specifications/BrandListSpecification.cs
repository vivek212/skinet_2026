using Core.Entities;
using Core.Interfaces;
namespace Core.Specifications;

public class BrandListSpecification : BaseSpecification<Product, string>
{
    public BrandListSpecification()
    {
        AddSelector(x => x.Brand);
        ApplyDistinct();
    }
   
}