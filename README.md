# Sanal Laboratuvar

[![Lisans](https://img.shields.io/badge/License-GPLv3-red.svg)](https://www.gnu.org/licenses/gpl-3.0)

**Proje Amacı**

TÜBİTAK yarışmamız için geliştirilen bu proje, sağlık ve tıp fakültesi öğrencilerine **güvenli, düşük maliyetli sanal ortamda** laboratuvar ve klinik prosedürler hakkında interaktif eğitim vermek amacını taşır.

## Proje Hedefi

Geleneksel eğitimdeki riskleri (hata maliyeti, biyolojik tehlike) ortadan kaldırarak, öğrencilerin gerçekçi simülasyonlar aracılığıyla tekrar tekrar pratik yapmasını sağlamak. Hedef kitlemiz tıp, hemşirelik ve laboratuvar teknisyenliği öğrencileri ve eğitimcileridir.

## Özellikler ve Eğitim Modülleri

Uygulamamız, öğrencilerin el hareketlerini algılayarak gerçekçi prosedürleri uygulamasına olanak tanır.

### **Simülasyon Senaryoları**

* **HIV/AIDS Test Prosedürleri**
* **Influenza Tanı Testleri**
* **Lejyoner Hastalığı Örnek Testleri**

### **İnteraktif Prosedürler**

* **Kan Alım Adımları** Simülasyonu.
* **ELISA Test Kiti** kullanımı.
* Hareket Algılama (Leap Motion) ile cihazları **tutma, yerleştirme ve bırakma** mekanikleri.

## Teknolojiler ve Donanım Gereksinimleri

Bu proje, standart bir yazılım yerine özel donanım gerektiren bir simülasyon uygulamasıdır.

| Kategori | Teknoloji | Not |
| :--- | :--- | :--- |
| **Oyun Motoru** | `Unity` | Projenin ana geliştirme motoru. |
| **Hareket Algılama** | `Leap Motion Controller (Ultraleap)` | Kullanıcıların el ve parmak hareketlerini algılamak için temel mekanik. |
| **Programlama Dili** | `C#` | Unity Scripting dili olarak kullanılmıştır. |

### **Ön Koşullar**

Projeyi çalıştırmak için aşağıdaki donanımın kurulu ve çalışır durumda olması gerekir:

1.  **Leap Motion Controller Cihazı:** Fiziksel donanım.
2.  **Ultraleap/Leap Motion Sürücüleri:** Cihazın bilgisayarınızda tanınması ve çalışması için gerekli yazılım.

## Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1.  **Leap Motion Sürücülerini Kurun:** Cihazınızın güncel sürücülerinin kurulu olduğundan emin olun.
2.  **Depoyu Klonlayın:**
    ```bash
    git clone [https://github.com/erenncakir/Sanal-Laboratuvar.git](https://github.com/erenncakir/Sanal-Laboratuvar.git)
    ```
3.  **Projeyi Unity ile Açın:** Klonladığınız dizini, projenin geliştirildiği Unity sürümü (Unity Hub ile uyumlu sürümü kontrol edin) ile açın.
4.  **Uygulamayı Çalıştırın:** Unity Editor içinde Play tuşuna basarak simülasyonu başlatın.

## Geliştiriciler

Bu proje, TÜBİTAK yarışması için aşağıdaki ekip tarafından geliştirilmiştir:

* [Eren Çakır](https://github.com/erenncakir)
* [Emir Yüksekdağ](https://github.com/Quitera)
* Berkay Karaman

##  Lisans

Bu proje **GNU Genel Kamu Lisansı sürüm 3 (GPLv3)** ile lisanslanmıştır.
