namespace MySite.DTO.Abstract
{
    // İşaretçi (marker) interface: bu projedeki tüm veri taşıma sınıfları IDto'dur.
    public interface IDto
    {
    }

    // Güncelleme DTO'ları hangi kaydın güncelleneceğini bilmek için Id taşır.
    public interface IUpdateDto : IDto
    {
        int Id { get; set; }
    }
}
