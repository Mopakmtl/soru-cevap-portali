namespace SoruCevapPortal.Models;

public class Soru
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public string Icerik { get; set; }
    public DateTime Tarih { get; set; }
    public int KullaniciId { get; set; }
    public bool CozulduMu { get; set; }

    public Kullanici Kullanici { get; set; }
    public List<Cevap> Cevaplar { get; set; } = new();
}
