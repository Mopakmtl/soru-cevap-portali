namespace SoruCevapPortal.Models;

public class Cevap
{
    public int Id { get; set; }
    public string Icerik { get; set; }
    public int SoruId { get; set; }
    public int KullaniciId { get; set; }
    public DateTime Tarih { get; set; }
    public bool OnaylandiMi { get; set; }

    public Soru Soru { get; set; }
    public Kullanici Kullanici { get; set; }
}
