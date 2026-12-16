using Core.Entities.Concrete;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Constants
{
    public static class Messages
    {
        public static string ProductAdded = "Ürün başarıyla eklendi.(Product added successfully)";
        public static string ProductNameInvalid = "(Ürün adı geçersizdir.)";
        public static string MaintenanceTime = "(Sistem bakımda.)";
        public static string ProductListed = "(Ürünler başarıyla listelendi.)";
        public static string ProductCountOfCategoryError = "(Bir kategori en fazla 10 ürün içerebilir.(A category can have at most 10 products))";
        public static string ProductNameAlreadyExists = "(Ürün bu isimle zaten mevcut.(A product with this name already exists))";

        public static string CategoryLimitExceded = "Kategori limiti aşıldı.(Category limit exceeded)";
        public static string AuthorizationDenied = "Bu işlemi gerçekleştirmek için gerekli izne sahip değilsiniz.(You do not have permission to perform this operation)";
        public static string  UserRegistered="Kullanıcı başarıyla kaydedildi.(User registered successfully)";
        public static string UserNotFound= "Kullanıcı bulunamadı.(User not found)";
        public static string UserAlreadyExists= "Kullanıcı zaten mevcut.(User already exists)";
        public static string SuccessfulLogin= "Giriş başarılı.(Login successful)";
        public static string PasswordError= "Parola hatalı.(Incorrect password)";
        public static string AccessTokenCreated= "Erişim tokenı oluşturuldu.(Access token created)" ;
    }
}
