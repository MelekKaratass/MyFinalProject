using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class CategoryManager : ICategoryService
    {
        ICategoryDal _categoryDal;
        IProductDal _productDal;

        public CategoryManager(ICategoryDal categoryDal, IProductDal productDal)
        {
            _categoryDal = categoryDal;
            _productDal = productDal;
        }

        public IDataResult<List<Category>> GetAll()
        {
            //iş kodları
            return new SuccessDataResult<List<Category>>(_categoryDal.GetAll());

        }

        public IDataResult<Category> GetAllByCategoryId(int id)
        {
            return new SuccessDataResult<Category>(_categoryDal.Get(c => c.CategoryId == id));
        }

        public IResult Add(Category category)
        {
            if (category == null || string.IsNullOrWhiteSpace(category.CategoryName) || category.CategoryName.Trim().Length > 15)
                return new ErrorResult("Kategori adı boş olamaz ve en fazla 15 karakter olabilir.");
            category.CategoryName = category.CategoryName.Trim();
            if (_categoryDal.GetAll(c => c.CategoryName == category.CategoryName).Any())
                return new ErrorResult("Bu kategori adı zaten mevcut.");
            _categoryDal.Add(category);
            return new SuccessResult("Kategori başarıyla eklendi.");
        }

        public IResult Delete(Category category)
        {
            if (category == null || category.CategoryId <= 0)
                return new ErrorResult("Kategori bulunamadı.");
            var existingCategory = _categoryDal.Get(c => c.CategoryId == category.CategoryId);
            if (existingCategory == null)
                return new ErrorResult("Kategori bulunamadı.");
            if (_productDal.GetAll(p => p.CategoryId == category.CategoryId).Any())
                return new ErrorResult("Kategoriye bağlı ürünler var. Önce ürünleri silin veya başka kategoriye taşıyın.");
            _categoryDal.Delete(existingCategory);
            return new SuccessResult("Kategori başarıyla silindi.");
        }

    }
}
