using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple
{
    public interface IFilter<T>
    {
        IEnumerable<Product> Filter(IEnumerable<Product> products, ISpecification<Product> spec);
    }
}
