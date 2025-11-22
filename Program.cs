using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.IO;
using System.Threading;

namespace Beyaz_Eşya_Otomasyon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string kullaniciAdi, sifre, sifreBilgi, hashliSifre;

            
            List<string> Urun = new List<string>();
            List<string> Stok = new List<string>();
            List<string> Sube = new List<string>();


            int ekranGenislik = Console.WindowWidth;
            int kutuGenislik = 35;
            int solBosluk = (ekranGenislik - kutuGenislik) / 2;


            if (File.Exists("sifre.hç")==false)
            {
                Console.Clear();
                Console.SetCursorPosition(solBosluk - 25, 2);
                Console.WriteLine("Kullanici Dosyasi bulunamadi. Yonetici Girisi Yapilarak Kullanici Olusturmak Icın (E-H)");

                Console.SetCursorPosition(solBosluk +62, 2);
                if (Console.ReadLine().ToUpper()=="E")
                {
                    Console.Clear();
                    yoneticiGiris(solBosluk);
                    Console.SetCursorPosition(solBosluk + 17, 3);
                    string cevap = Console.ReadLine();

                    if(cevap=="Yntc.2728")//kendi sabit yönetici sifremiz.
                    {
                        Console.Clear();
                        KullaniciGiris(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 7, 1);
                        Console.WriteLine("KULLANICI KAYİT");
                        Console.ResetColor();
                        StreamWriter sw = new StreamWriter("sifre.hç", false, Encoding.Default);
                        
                        Console.SetCursorPosition(solBosluk + 16, 3);
                        kullaniciAdi = Console.ReadLine();
                        Console.SetCursorPosition(solBosluk + 8, 4);
                        sifre = Console.ReadLine();

                        sifreBilgi = kullaniciAdi + "-" + sifre + "-" + "GercegSifrebuLAAAA122.32..23";
                        hashliSifre= SifreleMD5(sifreBilgi);

                        sw.WriteLine(hashliSifre);
                        sw.Close();

                        Console.Clear();
                        Console.SetCursorPosition(solBosluk - 20, 2);
                        Console.WriteLine("Kullanici Olusturma Basarili. Devam Etmek Icin Herhangi Bir Tusa Basin.");
                        Console.ReadKey();
                        Console.Clear();
                        
                    }
                    else
                    {
                        Console.Clear();
                        Console.SetCursorPosition(solBosluk - 19, 2);
                        Console.WriteLine("Yonetici Sifresi Yanlis Oldugu Icin Giris Yapilamaz. Uygulama Kapatiliyor.");
                        Console.ReadKey();
                        Environment.Exit(0);
                    }

                }
                else
                {
                    Console.Clear();
                    Console.SetCursorPosition(solBosluk - 15, 2);
                    Console.WriteLine("Kullanici Olusturulmadigi Icin Giris Yapilamaz. Uygulama Kapatiliyor.");
                    Console.ReadKey();
                    Environment.Exit(0);
                }
            }
            else
            {
                KullaniciGiris(solBosluk);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(solBosluk + 8, 1);
                Console.WriteLine("KULLANICI GIRISI");
                Console.ResetColor();
                Console.SetCursorPosition(solBosluk + 16, 3);
                kullaniciAdi = Console.ReadLine();
                Console.SetCursorPosition(solBosluk + 8, 4);
                sifre = Console.ReadLine();

                sifreBilgi = SifreleMD5(kullaniciAdi + "-" + sifre + "-" + "GercegSifrebuLAAAA122.32..23");

                StreamReader sr = new StreamReader("sifre.hç",Encoding.Default);

                string oku = "";
                bool varmi = false;
                while((oku = sr.ReadLine()) != null)
                {
                    if(oku ==sifreBilgi)
                    {
                        varmi = true;
                        break;
                    }
                }
                sr.Close();
                if(varmi==false)
                {
                    Console.Clear();
                    Console.SetCursorPosition(solBosluk-7, 2);
                    Console.WriteLine("Kullanici Adi veya Sifre Hatali. Uygulama Kapatiliyor.");
                    Console.ReadKey();
                    Environment.Exit(0);
                }
                else
                {
                    Console.Clear() ;
                    Console.SetCursorPosition(solBosluk - 10, 2);
                    Console.WriteLine("Giris Basarili Devam Etmek Icin Herhangi Bir Tusa Basin...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            anaMenu:
            AnamenuBlok(solBosluk);
            Console.SetCursorPosition(solBosluk + 4, 1);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Yapilacak Islemi Secin");
            Console.ResetColor();

            Console.SetCursorPosition(solBosluk + 19, 8);
            string anaMenuSecim = Console.ReadLine();
            string menuIcıSecim = "0";
            Console.Clear();
            string yeniEkleme = "H";



            if (anaMenuSecim == "1")
            {
                //URUNLER TEXT DOSYASI OLUŞTURMA
                if (File.Exists("urunler.hç") == false)
                {
                    StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);
                    sw.Close();
                    Console.SetCursorPosition(solBosluk - 10, 2);
                    Console.WriteLine("Urunler Dosyasi Bulunamadi... yeni Dosya Olusturuldu");
                    Console.Clear();
                }
                //OKU NESNESİ İLE MEVCUT KAYITLI ÜRÜNLERİ EKRANA YAZDIRIYO
                StreamReader sr = new StreamReader("urunler.hç", Encoding.Default);
                string oku = " ";

                Console.SetCursorPosition(solBosluk + 5, 0);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Mevcut Kayıtlı Urunler");
                Console.ResetColor();
                int yukseklik = 1;
                while (true)
                {
                    oku = sr.ReadLine();

                    if (oku == null)
                        break;
                    Urun.Add(oku);
                    Console.SetCursorPosition(solBosluk - 8, yukseklik + 1);
                    Console.WriteLine(oku);
                    yukseklik++;
                }
                sr.Close();

                Console.ReadKey();
                Console.Clear();
            urunMenuIcıIslem:
                //URUN LİSESİ İCİNDE İSLEM SECME BLOĞU 
                while (true)
                {
                    while (true)
                    {


                        MenulerIcıIslemBlok(solBosluk);

                        Console.SetCursorPosition(solBosluk + 5, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("URUN ISLEMLERI MENUSU");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 18, 23);
                        menuIcıSecim = Console.ReadLine();

                        Console.Clear();


                        break;
                    }
                    //0 SEÇİNCE ÇIKIYO
                    if (menuIcıSecim == "0")
                        break;

                    //URUN EKLEME İSLEMİ
                    else if (menuIcıSecim == "1")
                    {
                        string urunKod, urunAd, urunFiyat, urunTur;
                        do
                        {


                            UrunEklemeBlok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 12, 1);
                            Console.WriteLine("Urun Ekleme Islemleri");
                            Console.ResetColor();

                            do
                            {
                                Console.SetCursorPosition(solBosluk - 8, 5);
                                urunKod = Console.ReadLine();

                            } while (urunKod.Length != 5 || sayiKontrol(urunKod) == false);

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 1, 5);
                                urunAd = Console.ReadLine();

                                if (karakterKontorl(urunAd) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Adi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (urunAd.Length < 2 || urunAd.Length > 20)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Adi En az 2 En fazla 20 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }
                            do
                            {
                                Console.SetCursorPosition(solBosluk + 22, 5);
                                urunFiyat = Console.ReadLine();
                            } while (sayiKontrol(urunFiyat) == false);
                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 36, 5);
                                urunTur = Console.ReadLine();
                                if (karakterKontorl(urunTur) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Turu Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (urunTur.Length < 2 || urunTur.Length > 19)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Turu En az 2 En fazla 19 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            //GİRİLEN ÜRÜNLERİ DOSYAYA YAZIYO
                            string bilgi = urunKod + "-" + urunAd + "-" + urunFiyat + "-" + urunTur;

                            Urun.Add(bilgi);
                            StreamWriter sw = new StreamWriter("urunler.hç", true, Encoding.Default);
                            sw.WriteLine(bilgi);
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Urun Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto urunMenuIcıIslem;
                            }

                            Console.Clear();
                        } while (yeniEkleme == "E");

                    }

                    //URUN SİLME İSLEMİ BASLADI
                    else if (menuIcıSecim == "2")
                    {
                        UrunOpsiyonelBlok(solBosluk);
                        Console.SetCursorPosition(solBosluk + 12, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Urun Silme Islemleri");
                        Console.ResetColor();
                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;
                        foreach (var item in Urun)
                        {

                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++ + "    " + p[0] + "       " + p[1] + " ");
                            Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                            Console.WriteLine(p[2]);
                            Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                            Console.WriteLine(p[3]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk - 15, Console.CursorTop);
                            Console.WriteLine("|Secim:          |------------------------------------------------------|");
                            Console.SetCursorPosition(solBosluk - 8, Console.CursorTop - 1);
                            string s = Console.ReadLine();
                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                Console.ReadKey();
                            }
                            else if (siraNo < 1 || siraNo > Urun.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            Urun.RemoveAt(siraNo-1);
                            StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);

                            foreach (var item in Urun)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 5, 2);
                            Console.WriteLine("Silme Islemi Tamamlandi. Menu Icın Herhangi Bır Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }

                    }
                    //URUN GUNCELLEME İSLEMİ BASLADI
                    else if (menuIcıSecim == "3")
                    {
                        UrunOpsiyonelBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 10, 1);
                        Console.WriteLine("Urun Guncelleme Islemleri");
                        Console.ResetColor();

                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;
                        foreach (var item in Urun)
                        {

                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++ + "    " + p[0] + "       " + p[1] + " ");
                            Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                            Console.WriteLine(p[2]);
                            Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                            Console.WriteLine(p[3]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk - 15, Console.CursorTop);
                            Console.WriteLine("|Secim:          |------------------------------------------------------|");
                            Console.SetCursorPosition(solBosluk - 8, Console.CursorTop - 1);
                            string s = Console.ReadLine();

                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                            }
                            else if (siraNo < 1 || siraNo > Urun.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            else
                                break;
                        }
                        string guncellenecekVeri = Urun[siraNo - 1];
                        string[] parca = guncellenecekVeri.Split('-');

                        Console.Clear();
                        string urunKod, urunAd, urunFiyat, urunTur;

                        UrunEklemeBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk - 7, 1);
                        Console.WriteLine("Guncellemeden Gecmek Istediginiz Kisimda Enter Tusuna Basin");

                        Console.SetCursorPosition(solBosluk - 8, 5);
                        urunKod = Console.ReadLine();
                        if (urunKod == "")
                            urunKod = parca[0];

                        Console.SetCursorPosition(solBosluk + 1, 5);
                        urunAd = Console.ReadLine();
                        if (urunAd == "")
                            urunAd = parca[1];

                        Console.SetCursorPosition(solBosluk + 22, 5);
                        urunFiyat = Console.ReadLine();
                        if (urunFiyat == "")
                            urunFiyat = parca[2];

                        Console.SetCursorPosition(solBosluk + 36, 5);
                        urunTur = Console.ReadLine();
                        if (urunKod == "")
                            urunKod = parca[3];

                        Console.ResetColor();
                        string bilgi = urunKod + "-" + urunAd + "-" + urunFiyat + "-" + urunTur;
                        Urun.RemoveAt(siraNo - 1);
                        Urun.Insert(siraNo - 1, bilgi);

                        StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);
                        foreach (var item in Urun)
                        {
                            sw.WriteLine(item);
                        }
                        sw.Close();

                        Console.Clear();
                        Console.SetCursorPosition(solBosluk - 3, 2);
                        Console.WriteLine("Guncelleme Islemi Tamamlandi. Menu Icin Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    //TUMUNU SİLME İSLEMİ BASLADİ
                    else if (menuIcıSecim == "4")
                    {
                        TumunuSilme(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Tumunu Silme Islemleri");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk - 8, 5);
                        string onay = Console.ReadLine().ToUpper();
                        if (onay == "E")
                        {
                            Urun.Clear();
                            StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);
                            sw.Close();
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 13, 2);
                            Console.WriteLine("Tum Kayitlar Silindi. Devam Etmek Icin Bir Tusa Basin");
                            Console.Clear();
                        }
                        else
                        {
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 10, 2);
                            Console.WriteLine("Islem Iptal Edildi. Devam etmek Icin Herhangi Bir Tusa Basin");
                            Console.Clear();
                        }
                        Console.ReadKey();
                    }
                    //ARAYA URUN EKLEME
                    else if (menuIcıSecim == "5")
                    {
                        string urunKod, urunAd, urunFiyat, urunTur;
                        do
                        {
                            UrunOpsiyonelBlok(solBosluk);
                            Console.SetCursorPosition(solBosluk + 20, 1);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Urunler");
                            Console.ResetColor();
                            int siraNo = 1;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {

                                string[] p = item.Split('-');
                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(siraNo++ + "    " + p[0] + "       " + p[1] + " ");
                                Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                Console.WriteLine(p[2]);
                                Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                Console.WriteLine(p[3]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------------------------------------------------|");
                                nerdenBaslicak += 2;
                            }

                            Console.SetCursorPosition(solBosluk - 4, nerdenBaslicak + 3);
                            Console.WriteLine("Devam Etmek Icin Herhangi Bir Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();

                            UrunEklemeBlok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 9, 1);
                            Console.WriteLine("Araya Urun Ekleme Islemleri");
                            Console.ResetColor();

                            do
                            {
                                Console.SetCursorPosition(solBosluk - 8, 5);
                                urunKod = Console.ReadLine();

                            } while (urunKod.Length != 5 || sayiKontrol(urunKod) == false);

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 1, 5);
                                urunAd = Console.ReadLine();

                                if (karakterKontorl(urunAd) == false)
                                {                                   
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Adi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (urunAd.Length < 2 || urunAd.Length > 20)
                                {
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Adi En az 2 En fazla 20 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }
                            do
                            {
                                Console.SetCursorPosition(solBosluk + 22, 5);
                                urunFiyat = Console.ReadLine();
                            } while (sayiKontrol(urunFiyat) == false);
                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 36, 5);
                                urunTur = Console.ReadLine();
                                if (karakterKontorl(urunTur) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Turu Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (urunTur.Length < 2 || urunTur.Length > 19)
                                {
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Urun Turu En az 2 En fazla 19 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            string bilgi = urunKod + "-" + urunAd + "-" + urunFiyat + "-" + urunTur;

                            Console.Clear();

                            
                            while (true)
                            {
                                Console.Clear();

                                Console.SetCursorPosition(solBosluk - 8, 2);
                                Console.Write("Araya Eklemek Istediginiz Sira Numarasi:");
                                Console.SetCursorPosition(solBosluk + 33, 2);
                                string s = Console.ReadLine();

                                if (int.TryParse(s, out siraNo) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 2, 5);
                                    Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else if (siraNo < 1 || siraNo > Urun.Count)
                                {
                                    Console.SetCursorPosition(solBosluk - 10, 5);
                                    Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else
                                    break;
                            }

                            Urun.Insert(siraNo - 1, bilgi);
                            StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);

                            foreach (var item in Urun)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Urun Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto urunMenuIcıIslem;
                            }

                            Console.Clear();
                        } while (yeniEkleme == "E");
                    }
                    //URUN ARAMA İSLEMİ BASLADİ
                    else if (menuIcıSecim == "6")
                    {
                        AramaMenu(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.WriteLine("Urun Arama Listesi");
                        Console.ResetColor();

                        Console.SetCursorPosition(solBosluk + 9, 13);
                        string aramaSecim = Console.ReadLine();

                        if (aramaSecim == "1")
                        {
                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Aranacak Urun Kod:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 11, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {
                                string[] p = item.Split('-');
                                if (p[0].Contains(ara) == true)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0] + "       " + p[1] + " ");
                                    Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                    Console.WriteLine(p[3]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();

                        }
                        else if (aramaSecim == "2")
                        {
                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Aranacak Urun Ad:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 9, 13);
                            string ara = Console.ReadLine();
                            Console.Clear();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {
                                string[] p = item.Split('-');
                                if (p[1].Contains(ara) == true)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0] + "       " + p[1] + " ");
                                    Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                    Console.WriteLine(p[3]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "3")
                        {
                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Aranacak Urun Fiyat:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 9, 13);
                            string ara = Console.ReadLine();
                            Console.Clear();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {
                                string[] p = item.Split('-');
                                if (p[2].Contains(ara) == true)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0] + "       " + p[1] + " ");
                                    Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                    Console.WriteLine(p[3]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "4")
                        {
                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Aranacak Urun Tur:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 9, 13);
                            string ara = Console.ReadLine();
                            Console.Clear();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {
                                string[] p = item.Split('-');
                                if (p[3].Contains(ara) == true)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0] + "       " + p[1] + " ");
                                    Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                    Console.WriteLine(p[3]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "5")
                        {
                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Aranacak Ad:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 9, 13);
                            string ara = Console.ReadLine();
                            Console.Clear();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {
                                string[] p = item.Split('-');
                                if (item.Contains(ara) == true)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0] + "       " + p[1] + " ");
                                    Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                    Console.WriteLine(p[3]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }
                    //URUN SİRALAMA İSLEMi
                    else if (menuIcıSecim == "7")
                    {
                        Console.Clear();
                        SiralamaMenu(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Siralama Islemleri Menusu");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 8, 7);
                        string siralamaSecim = Console.ReadLine();
                        if (siralamaSecim == "1")
                        {
                            Urun.Sort();

                            StreamWriter sw = new StreamWriter("urunler.hç", false, Encoding.Default);

                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Urunler");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun)
                            {

                                string[] p = item.Split('-');
                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(p[0] + "       " + p[1] + " ");
                                Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                Console.WriteLine(p[2]);
                                Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                Console.WriteLine(p[3]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------------------------------------------------|");
                                nerdenBaslicak += 2;
                            }
                            sw.Close();
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (siralamaSecim == "2")
                        {
                            List<string> Urun2 = new List<string>();
                            foreach (var item in Urun)
                            {
                                Urun2.Add(item);
                            }
                            Urun2.Sort();

                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Urunler");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;
                            foreach (var item in Urun2)
                            {

                                string[] p = item.Split('-');
                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(p[0] + "       " + p[1] + " ");
                                Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                                Console.WriteLine(p[2]);
                                Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                                Console.WriteLine(p[3]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------------------------------------------------|");
                                nerdenBaslicak += 2;
                            }
                            Console.ReadKey();
                            Console.Clear();
                        }

                    }
                    //URUN LİSTELEME İSLEMİ
                    else if (menuIcıSecim == "8")
                    {
                        UrunOpsiyonelBlok(solBosluk);
                        Console.SetCursorPosition(solBosluk + 13, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Kayitli Urun Listesi");
                        Console.ResetColor();
                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;
                        foreach (var item in Urun)
                        {

                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++ + "    " + p[0] + "       " + p[1] + " ");
                            Console.SetCursorPosition(solBosluk + 24, altinaYaz);
                            Console.WriteLine(p[2]);
                            Console.SetCursorPosition(solBosluk + 38, altinaYaz);
                            Console.WriteLine(p[3]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        Console.SetCursorPosition(solBosluk - 8, altinaYaz + 3);
                        Console.WriteLine("Kayitli Urunler Listelendi Menu Icin Herhangi Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    //ANA MENUYE DONME 
                    else if (menuIcıSecim == "9")
                    {
                        goto anaMenu;
                    }
                    //UYGULAMAYI KAPATMA
                    else if (menuIcıSecim == "0")
                    {
                        Environment.Exit(0);
                    }

                }

            }
            else if (anaMenuSecim == "2")
            {
                if (File.Exists("stok.hç") == false)
                {
                    StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);
                    sw.Close();
                    Console.SetCursorPosition(solBosluk - 10, 2);
                    Console.WriteLine("Stok Dosyasi Bulunamadi... yeni Dosya Olusturuldu");
                    Console.Clear();
                }
                StreamReader sr = new StreamReader("stok.hç", Encoding.Default);
                string oku = " ";

                Console.SetCursorPosition(solBosluk + 5, 0);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Mevcut Kayıtlı Stok");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.SetCursorPosition(solBosluk + 6, 2);
                Console.WriteLine("|urunKod | stokAdet|");
                Console.ResetColor();
                int yukseklik = 2;
                while (true)
                {
                    oku = sr.ReadLine();

                    if (oku == null)
                        break;
                    Stok.Add(oku);
                    Console.SetCursorPosition(solBosluk + 10, yukseklik + 1);
                    Console.WriteLine(oku);
                    yukseklik++;
                }
                sr.Close();

                Console.ReadKey();
                Console.Clear();

            stokMenuIcıIslem:
                while (true)
                {
                    while (true)
                    {
                        MenulerIcıIslemBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 5, 1);
                        Console.WriteLine("STOK ISLEMLERI MENUSU");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 18, 23);
                        menuIcıSecim = Console.ReadLine();

                        Console.Clear();
                        break;
                    }

                    if (menuIcıSecim == "0")
                        break;

                    else if (menuIcıSecim == "1")
                    {
                        string urunKod, stokAdet;

                        do
                        {
                            stokEklemeBlok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 6, 1);
                            Console.WriteLine("Stok Ekleme Islemleri");
                            Console.ResetColor();

                            do
                            {
                                Console.SetCursorPosition(solBosluk + 5, 5);
                                urunKod = Console.ReadLine();

                            } while (urunKod.Length != 5 || sayiKontrol(urunKod) == false);

                            do
                            {
                                Console.SetCursorPosition(solBosluk + 16, 5);
                                stokAdet = Console.ReadLine();

                            } while (sayiKontrol(stokAdet) == false || stokAdet.Length > 12);

                            string bilgi = urunKod + "-" + stokAdet;

                            Stok.Add(bilgi);
                            StreamWriter sw = new StreamWriter("stok.hç", true, Encoding.Default);
                            sw.WriteLine(bilgi);
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Stok Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto stokMenuIcıIslem;
                            }

                            Console.Clear();

                        } while (yeniEkleme == "E");
                    }

                    else if (menuIcıSecim == "2")
                    {
                        stokSilmeBlok(solBosluk);
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Stok Silme Islemleri");
                        Console.ResetColor();
                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Stok)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk + 6, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                            Console.WriteLine(p[1]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk, Console.CursorTop);
                            Console.WriteLine("|Secim:        |--------------|");
                            Console.SetCursorPosition(solBosluk + 7, Console.CursorTop - 1);
                            string s = Console.ReadLine();
                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                Console.ReadKey();
                            }
                            else if (siraNo < 1 || siraNo > Stok.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            Stok.RemoveAt(siraNo);
                            StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);

                            foreach (var item in Stok)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 5, 2);
                            Console.WriteLine("Silme Islemi Tamamlandi. Menu Icın Herhangi Bır Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }
                    }

                    else if (menuIcıSecim == "3")
                    {
                        stokSilmeBlok(solBosluk);
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Guncelleme Islemleri");
                        Console.ResetColor();
                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Stok)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk + 6, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                            Console.WriteLine(p[1]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk, Console.CursorTop);
                            Console.WriteLine("|Secim:        |--------------|");
                            Console.SetCursorPosition(solBosluk + 7, Console.CursorTop - 1);
                            string s = Console.ReadLine();
                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                Console.ReadKey();
                            }
                            else if (siraNo < 1 || siraNo > Urun.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            break;
                        }
                        string guncellenecekVeri = Stok[siraNo - 1];
                        string[] parca = guncellenecekVeri.Split('-');
                        Console.Clear();

                        string urunKod, stokAdet;

                        stokEklemeBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 7, 1);
                        Console.WriteLine("Guncelleme Islemleri");
                        Console.SetCursorPosition(solBosluk - 7, 8);
                        Console.WriteLine("Guncellemeden Gecmek Icin Enter'a Basin");

                        Console.SetCursorPosition(solBosluk + 5, 5);
                        urunKod = Console.ReadLine();
                        if (urunKod == "")
                            urunKod = parca[0];

                        Console.SetCursorPosition(solBosluk + 16, 5);
                        stokAdet = Console.ReadLine();
                        if (stokAdet == "")
                            stokAdet = parca[1];

                        Console.ResetColor();

                        string bilgi = urunKod + "-" + stokAdet;

                        Stok.RemoveAt(siraNo - 1);
                        Stok.Insert(siraNo - 1, bilgi);

                        StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);
                        foreach (var item in Stok)
                        {
                            sw.WriteLine(item);
                        }
                        sw.Close();

                        Console.Clear();
                        Console.SetCursorPosition(solBosluk - 3, 2);
                        Console.WriteLine("Guncelleme Islemi Tamamlandi. Menu Icin Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }

                    else if (menuIcıSecim == "4")
                    {
                        TumunuSilme(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Tumunu Silme Islemleri");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk - 8, 5);
                        string onay = Console.ReadLine().ToUpper();
                        if (onay == "E")
                        {
                            Stok.Clear();
                            StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);
                            sw.Close();
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 13, 2);
                            Console.WriteLine("Tum Kayitlar Silindi. Devam Etmek Icin Bir Tusa Basin");
                            Console.Clear();
                        }
                        else
                        {
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 10, 2);
                            Console.WriteLine("Islem Iptal Edildi. Devam etmek Icin Herhangi Bir Tusa Basin");
                            Console.Clear();
                        }
                        Console.ReadKey();
                    }
                    else if (menuIcıSecim == "5")
                    {
                        string urunKod, stokAdet;

                        do
                        {

                            stokSilmeBlok(solBosluk);
                            Console.SetCursorPosition(solBosluk + 6, 1);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Stok Kayitlari");
                            Console.ResetColor();
                            int siraNo = 1;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok)
                            {
                                string[] p = item.Split('-');
                                Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                Console.WriteLine(siraNo++);
                                Console.SetCursorPosition(solBosluk + 6, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                Console.WriteLine(p[1]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------|");
                                nerdenBaslicak += 2;
                            }

                            Console.SetCursorPosition(solBosluk-4, nerdenBaslicak + 3);
                            Console.WriteLine("Devam Etmek Icin Herhangi Bir Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();

                            stokEklemeBlok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 2, 1);
                            Console.WriteLine("Araya Stok Ekleme Islemleri");
                            Console.ResetColor();

                            do
                            {
                                Console.SetCursorPosition(solBosluk + 5, 5);
                                urunKod = Console.ReadLine();

                            } while (urunKod.Length != 5 || sayiKontrol(urunKod) == false);

                            do
                            {
                                Console.SetCursorPosition(solBosluk + 16, 5);
                                stokAdet = Console.ReadLine();

                            } while (sayiKontrol(stokAdet) == false || stokAdet.Length > 12);

                            string bilgi = urunKod + "-" + stokAdet;
                            Console.Clear();

                            
                            while (true)
                            {
                                

                                Console.SetCursorPosition(solBosluk - 8, 2);
                                Console.Write("Araya Eklemek Istediginiz Sira Numarasi:");
                                Console.SetCursorPosition(solBosluk +33, 2);
                                string s = Console.ReadLine();

                                if (int.TryParse(s, out siraNo) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 2, 5);
                                    Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else if (siraNo < 1 || siraNo > Stok.Count)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 10, 5);
                                    Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else
                                    break;
                            }

                            Stok.Insert(siraNo - 1, bilgi);
                            StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);

                            foreach (var item in Stok)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Stok Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto stokMenuIcıIslem;
                            }

                            Console.Clear();

                        } while (yeniEkleme == "E");
                    }

                    else if (menuIcıSecim == "6")
                    {
                        stokAramaBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.WriteLine("Stok Arama Listesi");
                        Console.ResetColor();

                        Console.SetCursorPosition(solBosluk + 9, 9);
                        string aramaSecim = Console.ReadLine();

                        if (aramaSecim == "1")
                        {
                            Console.Clear();
                            stokBulmaBlok(solBosluk);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 5, 1);
                            Console.WriteLine("Aranacak Urun Kod:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 23, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok)
                            {
                                string[] p = item.Split('-');
                                if (p[0].Contains(ara) == false)
                                {

                                    Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "2")
                        {
                            Console.Clear();
                            stokBulmaBlok(solBosluk);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 5, 1);
                            Console.WriteLine("Aranacak Stok Adet:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 24, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok)
                            {
                                string[] p = item.Split('-');
                                if (p[1].Contains(ara) == false)
                                {

                                    Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "3")
                        {
                            Console.Clear();
                            stokBulmaBlok(solBosluk);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 5, 1);
                            Console.WriteLine("Aranacak Ad:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 17, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok)
                            {
                                string[] p = item.Split('-');
                                if (item.Contains(ara) == false)
                                {

                                    Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                    Console.WriteLine("|-----------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }
                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }

                    }

                    else if (menuIcıSecim == "7")
                    {
                        Console.Clear();
                        SiralamaMenu(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Siralama Islemleri Menusu");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 8, 7);
                        string siralamaSecim = Console.ReadLine();
                        if (siralamaSecim == "1")
                        {
                            Stok.Sort();

                            StreamWriter sw = new StreamWriter("stok.hç", false, Encoding.Default);

                            Console.Clear();
                            stokBulmaBlok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Stoklar");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok)
                            {
                                string[] p = item.Split('-');

                                Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                Console.WriteLine(p[1]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------|");
                                nerdenBaslicak += 2;

                            }
                            sw.Close();
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (siralamaSecim == "2")
                        {
                            List<string> Stok2 = new List<string>();
                            foreach (var item in Urun)
                            {
                                Stok2.Add(item);
                            }
                            Stok2.Sort();

                            Console.Clear();
                            UrunBulmaBLok(solBosluk);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Urunler");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Stok2)
                            {
                                string[] p = item.Split('-');

                                Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                                Console.WriteLine(p[1]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                                Console.WriteLine("|-----------------------------|");
                                nerdenBaslicak += 2;

                            }
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }

                    else if (menuIcıSecim == "8")
                    {
                        stokSilmeBlok(solBosluk);
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Kayitli Stok Listesi");
                        Console.ResetColor();
                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Stok)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk + 1, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk + 6, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 17, altinaYaz);
                            Console.WriteLine(p[1]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk, nerdenBaslicak);
                            Console.WriteLine("|-----------------------------|");
                            nerdenBaslicak += 2;
                        }
                        Console.SetCursorPosition(solBosluk - 8, altinaYaz + 3);
                        Console.WriteLine("Kayitli Stoklar Listelendi Menu Icin Herhangi Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }

                    else if (menuIcıSecim == "9")
                    {
                        goto anaMenu;
                    }
                    else if (menuIcıSecim == "0")
                    {
                        Environment.Exit(0);
                    }
                }
            }
            else if (anaMenuSecim == "3")
            {

                if (File.Exists("sube.hç") == false)
                {
                    StreamWriter sw = new StreamWriter("sube.hç", false, Encoding.Default);
                    sw.Close();
                    Console.SetCursorPosition(solBosluk - 10, 2);
                    Console.WriteLine("Sube Dosyasi Bulunamadi... yeni Dosya Olusturuldu");
                    Console.Clear();
                }
                StreamReader sr = new StreamReader("sube.hç", Encoding.Default);
                string oku = " ";

                Console.SetCursorPosition(solBosluk + 5, 0);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Mevcut Kayıtlı Sube");
                Console.ResetColor();

                int yukseklik = 2;
                while (true)
                {
                    oku = sr.ReadLine();

                    if (oku == null)
                        break;
                    Sube.Add(oku);
                    Console.SetCursorPosition(solBosluk - 8, yukseklik + 1);
                    Console.WriteLine(oku);
                    yukseklik++;
                }
                sr.Close();
                Console.ReadKey();
                Console.Clear();

            subeMenuIcıIslem:
                while (true)
                {
                    while (true)
                    {
                        MenulerIcıIslemBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 5, 1);
                        Console.WriteLine("SUBE ISLEMLERI MENUSU");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 18, 23);
                        menuIcıSecim = Console.ReadLine();

                        Console.Clear();
                        break;
                    }
                    if (menuIcıSecim == "0")
                        break;
                    else if (menuIcıSecim == "1")
                    {
                        string ad, adres, telefon;
                        do
                        {
                            subeEklemeBlok(solBosluk - 10);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 10, 1);
                            Console.WriteLine("Sube Ekleme Islemleri");
                            Console.ResetColor();

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk - 9, 5);
                                ad = Console.ReadLine();

                                if (karakterKontorl(ad) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (ad.Length < 2 || ad.Length > 20)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adi En az 2 En fazla 20 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 7, 5);
                                adres = Console.ReadLine();

                                if (karakterKontorl(adres) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adresi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (adres.Length < 2 || adres.Length > 25)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adresi En az 2 En fazla 25 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 35, 5);
                                telefon = Console.ReadLine();

                                if (sayiKontrol(telefon) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon Sadece Rakamlardan Olusmalidir. Tekrar Deneyin. ");
                                }

                                else if (telefon.Length != 11)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon 11 Karakter Olarak Girilecektir. Tekrar Deneyin ");
                                }
                                else if (telefon.Substring(0, 1) != "0")
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon Numarasi 0 Ile Baslamalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;

                            }
                            string bilgi = ad + "-" + adres + "-" + telefon;

                            Sube.Add(bilgi);
                            StreamWriter sw = new StreamWriter("sube.hç", true, Encoding.Default);
                            sw.WriteLine(bilgi);
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Stok Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto subeMenuIcıIslem;
                            }

                            Console.Clear();

                        } while (yeniEkleme == "E");
                    }
                    else if (menuIcıSecim == "2")
                    {
                        subeSilmeBlok(solBosluk - 15);
                        Console.SetCursorPosition(solBosluk + 7, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Sube Silme Islemleri");
                        Console.ResetColor();


                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Sube)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk - 9, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 7, altinaYaz);
                            Console.WriteLine(p[1]);
                            Console.SetCursorPosition(solBosluk + 35, altinaYaz);
                            Console.WriteLine(p[2]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|--------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk - 15, Console.CursorTop);
                            Console.WriteLine("| Secim:   ----------------------------------------------------|");
                            Console.SetCursorPosition(solBosluk - 6, Console.CursorTop - 1);
                            string s = Console.ReadLine();

                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                Console.ReadKey();
                            }
                            else if (siraNo < 1 || siraNo > Sube.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            Sube.RemoveAt(siraNo);
                            StreamWriter sw = new StreamWriter("sube.hç", false, Encoding.Default);

                            foreach (var item in Sube)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 5, 2);
                            Console.WriteLine("Silme Islemi Tamamlandi. Menu Icın Herhangi Bır Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();
                            break;
                        }

                    }
                    else if (menuIcıSecim == "3")
                    {
                        subeSilmeBlok(solBosluk - 15);
                        Console.SetCursorPosition(solBosluk + 7, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Guncelleme Islemleri");
                        Console.ResetColor();


                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Sube)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk - 9, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 7, altinaYaz);
                            Console.WriteLine(p[1]);
                            Console.SetCursorPosition(solBosluk + 35, altinaYaz);
                            Console.WriteLine(p[2]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|--------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        while (true)
                        {
                            Console.SetCursorPosition(solBosluk - 15, Console.CursorTop);
                            Console.WriteLine("| Secim:   |---------------------------------------------------|");
                            Console.SetCursorPosition(solBosluk - 6, Console.CursorTop - 1);
                            string s = Console.ReadLine();

                            if (int.TryParse(s, out siraNo) == false)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 2, 2);
                                Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                Console.ReadKey();
                            }
                            else if (siraNo < 1 || siraNo > Sube.Count)
                            {
                                Console.Clear();
                                Console.SetCursorPosition(solBosluk - 10, 2);
                                Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                            }
                            break;
                        }
                        string guncellenecekVeri = Sube[siraNo - 1];
                        string[] parca = guncellenecekVeri.Split('-');
                        Console.Clear();

                        string ad, adres, telefon;

                        subeEklemeBlok(solBosluk - 10);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 10, 1);
                        Console.WriteLine("Guncelleme Islemleri");
                        Console.SetCursorPosition(solBosluk - 7, 8);
                        Console.WriteLine("Guncellemeden Gecmek Icin Enter'a Basin");

                        Console.SetCursorPosition(solBosluk - 9, 5);
                        ad = Console.ReadLine();
                        if (ad == "")
                            ad = parca[0];

                        Console.SetCursorPosition(solBosluk + 7, 5);
                        adres = Console.ReadLine();
                        if (adres == "")
                            adres = parca[1];

                        Console.SetCursorPosition(solBosluk + 35, 5);
                        telefon = Console.ReadLine();
                        if (telefon == "")
                            telefon = parca[2];

                        Console.ResetColor();

                        string bilgi = ad + "-" + adres + "-" + telefon;


                        Sube.RemoveAt(siraNo - 1);
                        Sube.Insert(siraNo - 1, bilgi);

                        StreamWriter sw = new StreamWriter("sube.hç", false, Encoding.Default);
                        foreach (var item in Sube)
                        {
                            sw.WriteLine(item);
                        }
                        sw.Close();

                        Console.Clear();
                        Console.SetCursorPosition(solBosluk - 3, 2);
                        Console.WriteLine("Guncelleme Islemi Tamamlandi. Menu Icin Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else if (menuIcıSecim == "4")
                    {
                        TumunuSilme(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Tumunu Silme Islemleri");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk - 8, 5);
                        string onay = Console.ReadLine().ToUpper();
                        if (onay == "E")
                        {
                            Sube.Clear();
                            StreamWriter sw = new StreamWriter("sube.hç", false, Encoding.Default);
                            sw.Close();
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 13, 2);
                            Console.WriteLine("Tum Kayitlar Silindi. Devam Etmek Icin Bir Tusa Basin");
                            Console.Clear();
                        }
                        else
                        {
                            Console.Clear();
                            Console.SetCursorPosition(solBosluk - 10, 2);
                            Console.WriteLine("Islem Iptal Edildi. Devam etmek Icin Herhangi Bir Tusa Basin");
                            Console.Clear();
                        }
                        Console.ReadKey();
                    }
                    else if (menuIcıSecim == "5")
                    {
                        string ad, adres, telefon;
                        do
                        {
                            subeSilmeBlok(solBosluk - 15);
                            Console.SetCursorPosition(solBosluk + 8, 1);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Sube Kayitlari");
                            Console.ResetColor();


                            int siraNo = 1;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');
                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(siraNo++);
                                Console.SetCursorPosition(solBosluk - 9, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 7, altinaYaz);
                                Console.WriteLine(p[1]);
                                Console.SetCursorPosition(solBosluk + 35, altinaYaz);
                                Console.WriteLine(p[2]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|--------------------------------------------------------------|");
                                nerdenBaslicak += 2;
                            }

                            Console.SetCursorPosition(solBosluk - 4, nerdenBaslicak + 3);
                            Console.WriteLine("Devam Etmek Icin Herhangi Bir Tusa Basin.");
                            Console.ReadKey();
                            Console.Clear();

                            subeEklemeBlok(solBosluk - 10);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 4, 1);
                            Console.WriteLine("Araya Sube Ekleme Islemleri");
                            Console.ResetColor();

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk - 9, 5);
                                ad = Console.ReadLine();

                                if (karakterKontorl(ad) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (ad.Length < 2 || ad.Length > 20)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adi En az 2 En fazla 20 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 7, 5);
                                adres = Console.ReadLine();

                                if (karakterKontorl(adres) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adresi Sadece Metinsel Karakterlerden Olusmalidir. Tekrar Deneyin.");
                                }
                                else if (adres.Length < 2 || adres.Length > 25)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.WriteLine("Sube Adresi En az 2 En fazla 25 Karakterden Olusmalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;
                            }

                            while (true)
                            {
                                Console.SetCursorPosition(solBosluk + 35, 5);
                                telefon = Console.ReadLine();

                                if (sayiKontrol(telefon) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon Sadece Rakamlardan Olusmalidir. Tekrar Deneyin. ");
                                }

                                else if (telefon.Length != 11)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon 11 Karakter Olarak Girilecektir. Tekrar Deneyin ");
                                }
                                else if (telefon.Substring(0, 1) != "0")
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 5, 8);
                                    Console.Write("Telefon Numarasi 0 Ile Baslamalidir. Tekrar Deneyin.");
                                }
                                else
                                    break;

                            }
                            string bilgi = ad + "-" + adres + "-" + telefon;
                            Console.Clear();

                            
                            while (true)
                            {
                                Console.Clear();

                                Console.SetCursorPosition(solBosluk - 8, 2);
                                Console.Write("Araya Eklemek Istediginiz Sira Numarasi:");
                                Console.SetCursorPosition(solBosluk + 33, 2);
                                string s = Console.ReadLine();

                                if (int.TryParse(s, out siraNo) == false)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 2, 5);
                                    Console.WriteLine("Sira No Yanlis Girilmis...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else if (siraNo < 1 || siraNo > Sube.Count)
                                {
                                    Console.Clear();
                                    Console.SetCursorPosition(solBosluk - 10, 5);
                                    Console.WriteLine("Sira No Belirtilen Aralikta Degil ...Tekrar Deneyin.");
                                    Console.ReadKey();
                                    Console.Clear();
                                }
                                else
                                    break;
                            }

                            Sube.Insert(siraNo - 1, bilgi);
                            StreamWriter sw = new StreamWriter("sube.hç", false, Encoding.Default);

                            foreach (var item in Sube)
                            {
                                sw.WriteLine(item);
                            }
                            sw.Close();

                            Console.Clear();
                            Console.SetCursorPosition(solBosluk, 2);
                            Console.WriteLine("Yeni Stok Eklemek Istiyor Musunuz (E-H)");
                            Console.SetCursorPosition(solBosluk + 40, 2);
                            yeniEkleme = Console.ReadLine().ToUpper();

                            if (yeniEkleme == "H")
                            {
                                Console.Clear();
                                goto subeMenuIcıIslem;
                            }

                            Console.Clear();

                        } while (yeniEkleme == "E");
                    }
                    else if (menuIcıSecim == "6")
                    {
                        subeAramaBlok(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.WriteLine("Sube Arama Listesi");
                        Console.ResetColor();

                        Console.SetCursorPosition(solBosluk + 9, 11);
                        string aramaSecim = Console.ReadLine();

                        if (aramaSecim == "1")
                        {
                            Console.Clear();
                            subeBulmaBlok(solBosluk - 15);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 6, 1);
                            Console.WriteLine("Aranacak Sube Ad:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 31, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');
                                if (p[0].Contains(ara) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|---------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }

                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "2")
                        {
                            Console.Clear();
                            subeBulmaBlok(solBosluk - 15);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 3, 1);
                            Console.WriteLine("Aranacak Sube Adres:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 31, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');
                                if (p[1].Contains(ara) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|---------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }

                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "3")
                        {
                            Console.Clear();
                            subeBulmaBlok(solBosluk - 15);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 6, 1);
                            Console.WriteLine("Aranacak Telefon:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 31, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');
                                if (p[2].Contains(ara) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|---------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }

                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (aramaSecim == "4")
                        {
                            Console.Clear();
                            subeBulmaBlok(solBosluk - 15);

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk + 12, 1);
                            Console.WriteLine("Aranacak Urun Kod:");
                            Console.ResetColor();
                            Console.SetCursorPosition(solBosluk + 31, 1);
                            string ara = Console.ReadLine();

                            int sayac = 0;
                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');
                                if (item.Contains(ara) == false)
                                {
                                    Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                    Console.WriteLine(p[0]);
                                    Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                    Console.WriteLine(p[1]);
                                    Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                    Console.WriteLine(p[2]);
                                    altinaYaz += 2;
                                    Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                    Console.WriteLine("|---------------------------------------------------------|");
                                    nerdenBaslicak += 2;
                                    sayac++;
                                }

                            }
                            Console.SetCursorPosition(solBosluk + 12, nerdenBaslicak);
                            Console.WriteLine(sayac == 0 ? "Kayit Bulunamadi." : sayac + "Adet Kayit Bulundu.");
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }
                    else if (menuIcıSecim == "7")
                    {
                        Console.Clear();
                        SiralamaMenu(solBosluk);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.SetCursorPosition(solBosluk + 3, 1);
                        Console.WriteLine("Siralama Islemleri Menusu");
                        Console.ResetColor();
                        Console.SetCursorPosition(solBosluk + 8, 7);
                        string siralamaSecim = Console.ReadLine();
                        if (siralamaSecim == "1")
                        {
                            Sube.Sort();

                            StreamWriter sw = new StreamWriter("Sube.hç", false, Encoding.Default);

                            Console.Clear();
                            stokBulmaBlok(solBosluk - 15);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Subeler");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube)
                            {
                                string[] p = item.Split('-');

                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                Console.WriteLine(p[1]);
                                Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                Console.WriteLine(p[2]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|---------------------------------------------------------|");
                                nerdenBaslicak += 2;
                            }
                            sw.Close();
                            Console.ReadKey();
                            Console.Clear();
                        }
                        else if (siralamaSecim == "2")
                        {
                            List<string> Sube2 = new List<string>();
                            foreach (var item in Sube)
                            {
                                Sube2.Add(item);
                            }
                            Sube2.Sort();

                            Console.Clear();
                            subeBulmaBlok(solBosluk - 15);
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.SetCursorPosition(solBosluk - 7, 1);
                            Console.WriteLine("Kalici Siralanmis Subeler");
                            Console.ResetColor();

                            int altinaYaz = 5;
                            int nerdenBaslicak = 6;

                            foreach (var item in Sube2)
                            {
                                string[] p = item.Split('-');

                                Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                                Console.WriteLine(p[0]);
                                Console.SetCursorPosition(solBosluk + 2, altinaYaz);
                                Console.WriteLine(p[1]);
                                Console.SetCursorPosition(solBosluk + 28, altinaYaz);
                                Console.WriteLine(p[2]);
                                altinaYaz += 2;
                                Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                                Console.WriteLine("|---------------------------------------------------------|");
                                nerdenBaslicak += 2;

                            }
                            Console.ReadKey();
                            Console.Clear();
                        }
                    }
                    else if (menuIcıSecim == "8")
                    {
                        subeSilmeBlok(solBosluk - 15);
                        Console.SetCursorPosition(solBosluk + 6, 1);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Kayitli Sube Listesi");
                        Console.ResetColor();

                        int siraNo = 1;
                        int altinaYaz = 5;
                        int nerdenBaslicak = 6;

                        foreach (var item in Sube)
                        {
                            string[] p = item.Split('-');
                            Console.SetCursorPosition(solBosluk - 14, altinaYaz);
                            Console.WriteLine(siraNo++);
                            Console.SetCursorPosition(solBosluk - 9, altinaYaz);
                            Console.WriteLine(p[0]);
                            Console.SetCursorPosition(solBosluk + 7, altinaYaz);
                            Console.WriteLine(p[1]);
                            Console.SetCursorPosition(solBosluk + 35, altinaYaz);
                            Console.WriteLine(p[2]);
                            altinaYaz += 2;
                            Console.SetCursorPosition(solBosluk - 15, nerdenBaslicak);
                            Console.WriteLine("|--------------------------------------------------------------|");
                            nerdenBaslicak += 2;
                        }
                        Console.SetCursorPosition(solBosluk - 8, altinaYaz + 3);
                        Console.WriteLine("Kayitli Stoklar Listelendi Menu Icin Herhangi Bir Tusa Basin");
                        Console.ReadKey();
                        Console.Clear();
                    }
                    else if (menuIcıSecim == "9")
                    {
                        goto anaMenu;
                    }
                    else if (menuIcıSecim == "0")
                    {
                        Environment.Exit(0);
                    }
                }
            }
            else if (anaMenuSecim == "0")
            {
                Environment.Exit(0);
            }
            else
            {
                Console.Clear();
                Console.SetCursorPosition(solBosluk - 3, 3);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Yanlis Secim. Tekrar Denemek Icin Bir Tusa Basin");
                Console.ResetColor();
                Console.ReadKey();
                Console.Clear();
            }
        }
        public static string SifreleMD5(string text)
        {
            MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider();

            byte[] dizi = Encoding.UTF8.GetBytes(text);
            dizi = md5.ComputeHash(dizi);//şifreliyo

            StringBuilder sb = new StringBuilder();

            foreach (byte item in dizi)
            {
                sb.Append(item.ToString("x2").ToLower());
            }
            return sb.ToString();
        }

        public static void KullaniciGiris(int bosluk)
        {
            string[] kutuSekli = new string[]
                {
                "|------------------------------|",
                "|                              |",
                "|------------------------------|",
                "| Kullanici Adi:               |",
                "| Sifre:                       |",
                "|------------------------------|"
                };

            
            foreach (var item in kutuSekli)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
            
        }
        public static void yoneticiGiris(int bosluk)
        {
            string[] kutuSekli = new string[]
                {
                "|------------------------------|",
                "|                              |",
                "|------------------------------|",
                "| Yonetici Sifre:              |",
                "|------------------------------|"
                };

            
            foreach (var item in kutuSekli)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(bosluk + 7, 1);
            Console.WriteLine("YONETICI GIRISI");
            Console.ResetColor();
        }
        public static void AnamenuBlok(int bosluk)
        {
            string[] anamenuKutusu = new string[]
            {
                "|----------------------------|",
                "|                            |",
                "|----------------------------|",
                "|     (1) Urun Islemleri     |",
                "|     (2) Stok Islemleri     |",
                "|     (3) Sube Islemleri     |",
                "|     (0) Cikis              |",
                "|----------------------------|",
                "|        Seciminiz:          |",
            };

            foreach (var item in anamenuKutusu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }

        public static void MenulerIcıIslemBlok(int bosluk)
        {
            string[] menuKutusu = new string[]
            {
                "|----------------------------|",
                "|                            |",
                "|----------------------------|",
                "|       1-Ekleme             |",
                "|----------------------------|",
                "|       2-Silme              |",
                "|----------------------------|",
                "|       3-Güncelleme         |",
                "|----------------------------|",
                "|       4-Tümünü Silme       |",
                "|----------------------------|",
                "|       5-Araya Ekleme       |",
                "|----------------------------|",
                "|       6-Bul                |",
                "|----------------------------|",
                "|       7-Sırala             |",
                "|----------------------------|",
                "|       8-Listeleme          |",
                "|----------------------------|",
                "|       9-Ana Menüye Dönme   |",
                "|----------------------------|",
                "|       0-Çıkış              |",
                "|----------------------------|",
                "|       Seciminiz:           |",
                "|----------------------------|",
            };
            foreach (var item in menuKutusu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }

        public static void UrunEklemeBlok(int bosluk)
        {

            string[] EklemeBlok = new string[]
            {
                "|------------------------------------------------------------------|",
                "|                                                                  |",
                "|------------------------------------------------------------------|",
                "|UrunKod(5) |        Ad(20)      |UrunFiyat(14)|    UrunTur(19)    |",
                "|-----------|--------------------|-------------|-------------------|",
                "|           |                    |             |                   |",
                "|-----------|--------------------|-------------|-------------------|",
            };
            foreach (var item in EklemeBlok)
            {
                Console.SetCursorPosition(bosluk - 12, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void UrunOpsiyonelBlok(int bosluk)
        {
            string[] silme = new string[]
            {
                "|-----------------------------------------------------------------------|",
                "|                                                                       |",
                "|-----------------------------------------------------------------------|",
                "|sNo |UrunKod(5) |        Ad(20)      |UrunFiyat(14)|    UrunTur(19)    |",
                "|----|-----------|--------------------|-------------|-------------------|",
                "|                                                                       |"       
            };
            foreach (var item in silme)
            {
                Console.SetCursorPosition(bosluk - 15, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void UrunBulmaBLok(int bosluk)
        {
            string[] silme = new string[]
            {
                "|-----------------------------------------------------------------------|",
                "|                                                                       |",
                "|-----------------------------------------------------------------------|",
                "|UrunKod(5) |        Ad(20)      |  UrunFiyat(14)  |     UrunTur(19)    |",
                "|-----------|--------------------|-----------------|--------------------|"

            };
            foreach (var item in silme)
            {
                Console.SetCursorPosition(bosluk - 15, Console.CursorTop);
                Console.WriteLine(item);
            }
        }

        public static void TumunuSilme(int bosluk)
        {
            string[] tablo = new string[]
            {
                "|-------------------------------------------------------|",
                "|                                                       |",
                "|-------------------------------------------------------|",
                "|Tum Kayitlar Silinecek. Devam Etmek Istiyormusun? (E-H)|",
                "|-------------------------------------------------------|",
                "|Secim:   |---------------------------------------------|"
            };
            foreach (var item in tablo)
            {
                Console.SetCursorPosition(bosluk - 15, Console.CursorTop);
                Console.WriteLine(item);
            }
        }

        public static void AramaMenu(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  1) Urun No'ya Gore Arama   |",
                "|-----------------------------|",
                "|  2) Urun Ad'a Gore Arama    |",
                "|-----------------------------|",
                "|  3) Urun Fiyat'a Gore Arama |",
                "|-----------------------------|",
                "|  4) Urun Tur'e Gore Arama   |",
                "|-----------------------------|",
                "|  5) Tumunde Ara             |",
                "|-----------------------------|",
                "|  Secim:                     |",
                "|-----------------------------|",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void SiralamaMenu(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  1) Kalici Olarak Sirala    |",
                "|-----------------------------|",
                "|  2) Gecici Olarak Sirala    |",
                "|-----------------------------|",
                "|  Secim:                     |",
                "|-----------------------------|"
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static bool karakterKontorl(string metin)
        {
            foreach (char item in metin)
            {
                if (char.IsLetter(item) == false && item != ' ')
                    return false;
            }
            return true;
        }
        public static bool sayiKontrol(string metin)
        {
            foreach (char item in metin)
            {
                if (char.IsNumber(item) == false)
                    return false;
            }
            return true;
        }

        public static void stokEklemeBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  UrunKod(5) | Stok Adet(12) |",
                "|-------------|---------------|",
                "|             |               |",
                "|-----------------------------|",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void stokSilmeBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|sNo |UrunKod(5)|Stok Adet(12)|",
                "|----|----------|-------------|",
                "|                             |",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void stokAramaBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  1) Urun Kod'a Gore Arama   |",
                "|-----------------------------|",
                "|  2) Stok Adet'e Gore Arama  |",
                "|-----------------------------|",
                "|  3) Tumunde Ara             |",
                "|-----------------------------|",
                "|  Secim:                     |",
                "|-----------------------------|",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void stokBulmaBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  UrunKod(5) | Stok Adet(12) |",
                "|-------------|---------------|"
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }

        public static void subeEklemeBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|---------------------------------------------------------|",
                "|                                                         |",
                "|---------------------------------------------------------|",
                "|   SubeAd(15)  |        Adres(25)        |    Telefon    |",
                "|---------------|-------------------------|---------------|",
                "|               |                         |               |",
                "|---------------------------------------------------------|"
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void subeSilmeBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|--------------------------------------------------------------|",
                "|                                                              |",
                "|--------------------------------------------------------------|",
                "|sNo |   SubeAd(15)  |        Adres(25)        |    Telefon    |",
                "|----|---------------|-------------------------|---------------|",
                "|    |               |                         |               |",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void subeBulmaBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|---------------------------------------------------------|",
                "|                                                         |",
                "|---------------------------------------------------------|",
                "|   SubeAd(15)  |        Adres(25)        |    Telefon    |",
                "|---------------|-------------------------|---------------|",
                "|               |                         |               |",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
        public static void subeAramaBlok(int bosluk)
        {
            string[] kutu = new string[]
            {
                "|-----------------------------|",
                "|                             |",
                "|-----------------------------|",
                "|  1) Sube Ad'a Gore Arama    |",
                "|-----------------------------|",
                "|  2) Sube Adres'e Gore Arama |",
                "|-----------------------------|",
                "|  3) Telefon'a Gore Arama    |",
                "|-----------------------------|",
                "|  4) Tumunde Ara             |",
                "|-----------------------------|",
                "|  Secim:                     |",
                "|-----------------------------|",
            };
            foreach (var item in kutu)
            {
                Console.SetCursorPosition(bosluk, Console.CursorTop);
                Console.WriteLine(item);
            }
        }
    }
}
