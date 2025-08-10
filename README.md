# 📚 Sınıf ve Öğrenci Listesi - Group Join Örneği

Bu proje, C# dilinde **LINQ** kullanarak sınıflar ile öğrenci listelerini birleştiren ve her sınıfa ait öğrencileri gruplayarak listeleyen basit bir konsol uygulamasıdır.

---

## 🚀 Proje Özeti

- `sinif` listesi sınıf bilgilerini tutar (ClassId, ClassName).  
- `ogrenci` listesi öğrencilerin bilgilerini tutar (StudentId, StudentName, ClassId).  
- LINQ ile **group join** yaparak, her sınıfa ait öğrenciler gruplanır.  
- Elde edilen sonuç, sınıf adı ile birlikte o sınıfa ait öğrencilerin isimlerini listeler.

---

## ⚙️ Kullanılan Teknoloji

- C#  
- LINQ (Language Integrated Query)  
- Konsol uygulaması  

---

## 🧩 Çalışma Prensibi

1. `from s in sinif` ile sınıf listesinde döngü başlar.  
2. `join o in ogrenci on s.ClassId equals o.ClassId into ogrencilerGrubu` ifadesi ile sınıflar ve öğrenciler `ClassId` üzerinden birleştirilir ve eşleşen öğrenciler gruplandırılır.  
3. `select` ile sınıf adı ve o sınıfa ait öğrenciler anonim nesne olarak seçilir.  
4. Sonuç, her sınıf ve altındaki öğrencilerin isimleriyle ekrana yazdırılır.
