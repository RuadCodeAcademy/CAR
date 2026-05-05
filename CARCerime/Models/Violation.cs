namespace CARCerime.Models
{
    public class Violation
    {
        public int Id { get; set; }
        public string Reason { get; set; } // Məsələn: "İşıqforun qırmızı işığında keçmək"
        public int Point { get; set; } // Bu qayda pozuntusuna görə sürücüdən neçə bal çıxılacaq

        // Həmin qayda pozuntusuna aid olan bütün cərimələrin siyahısı
        public List<Fine> Fines { get; set; }
    }
}
