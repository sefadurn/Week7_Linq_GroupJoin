using GroupJoin;

var ogrenci = new List<Ogrenci>
{
    new Ogrenci{StudentId = 1, StudentName = "Ali", ClassId = 1},
    new Ogrenci{StudentId = 2, StudentName = "Ayşe", ClassId = 2},
    new Ogrenci{StudentId = 3, StudentName = "Mehmet", ClassId = 1},
    new Ogrenci{StudentId = 4, StudentName = "Fatma", ClassId = 3},
    new Ogrenci{StudentId = 5, StudentName = "Ahmet", ClassId = 2},

};

var sinif = new List<Sınıflar>
{
    new Sınıflar{ClassId = 1, ClassName = "Matematik"},
    new Sınıflar{ClassId = 2, ClassName = "Türkçe"},
    new Sınıflar{ClassId = 3, ClassName = "Kimya"}
};

var SınıfÖgrenciGrupları = from s in sinif
                           join o in ogrenci
                           on s.ClassId equals o.ClassId into OgrencilerGrubu
                           select new
                           {
                               SinifAdi = s.ClassName,
                               Ogrenciler = OgrencilerGrubu,
                           };

foreach (var grup in SınıfÖgrenciGrupları)
{
    Console.WriteLine($"Sınıf: {grup.SinifAdi}");
    foreach (var ogr in grup.Ogrenciler)
    {
        Console.WriteLine($" - {ogr.StudentName}");
    }
    Console.WriteLine();
}