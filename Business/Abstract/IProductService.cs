using Core.Utilities.Results;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IProductService
    {
        IDataResult<List<Product>> GetAll();
        IDataResult<List<Product>> GetAllByCategoryId(int id);
        IDataResult<List<Product>> GetByUnitPrice(decimal min, decimal max);
        IDataResult<List<ProductDetailDto>> GetProductDetails();
        IDataResult<Product> GetById(int productId);
        IResult Update(Product product);
        IResult Add(Product product);
        IResult Delete(Product product);

        //transactional: Bir metodun içinde birden fazla işlem yapılacaksa ve bu işlemlerden herhangi biri başarısız olursa diğer işlemler de geri alınır. Bu sayede veri bütünlüğü sağlanır. Örneğin bir ürün eklenirken stoktan düşülmesi gerekiyor. Eğer stoktan düşme işlemi başarısız olursa ürün ekleme işlemi de geri alınır. Bu sayede veri bütünlüğü sağlanır.
        IResult AddTransactionalTest(Product product);

    }
}
