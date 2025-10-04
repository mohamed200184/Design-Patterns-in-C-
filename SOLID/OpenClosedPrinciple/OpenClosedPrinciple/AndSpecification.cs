using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenClosedPrinciple
{
    public class AndSpecification<T>: ISpecification<Product>
    {
        private ISpecification<Product> first, second;

        public AndSpecification(ISpecification<Product> first, ISpecification<Product> second)
        {
            this.first = first;
            this.second = second;
        }

        public bool IsSatisfied(Product p)
        {
            return first.IsSatisfied(p) && second.IsSatisfied(p);
        }
    }
}
