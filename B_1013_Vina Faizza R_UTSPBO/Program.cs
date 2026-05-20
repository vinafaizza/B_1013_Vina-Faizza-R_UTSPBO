using System;
class pesananTransportasi()
{
    public string namaPenumpang { get; set; }
    private int idPesanan { get; set; }
    public string lokasiTujuan { get; set; }
    
    public void tampilInfo (string namaPenumpang, int idPesanan, string lokasiTujuan);
}
    this.namaPenumpang = namaPenumpang;
    this.idPesanan = idPesanan;
    this.lokasiTujuan = lokasiTujuan;
    
}

Console.WriteLine($"namaPenumpang");
Console.WriteLine($"id Pesanan");
Console.WriteLine($"lokasi Tujuan");
class LayananMotor : pesananTransportasi
{
   
}
class LayananMobil : pesananTransportasi
{

}
