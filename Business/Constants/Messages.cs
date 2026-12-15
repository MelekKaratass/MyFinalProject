using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Constants
{
    public static class Messages
    {
        public static string ProductAdded = "Product added successfully";
        public static string ProductNameInvalid = "Product name is invalid";
        public static string MaintenanceTime = "System is under maintenance";
        public static string ProductListed = "Products listed successfully";
        public static string ProductCountOfCategoryError = "A category can have at most 10 products";
        public static string ProductNameAlreadyExists = "A product with this name already exists";

        public static string CategoryLimitExceded = "Category limit exceeded";
    }
}
