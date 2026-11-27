using Microsoft.AspNetCore.Components;
using System.Timers;

namespace ECommerceApp.WebSite.Pages;

public partial class Home : ComponentBase
{
    public List<HeroImage> HeroImages = new()
    {
        new HeroImage { Url = "/images/hero_bg1.png", Alt = "كاميرا مراقبة فوق مدخل منزل في عُمان" },
        new HeroImage { Url = "/images/hero_bg3.jpg", Alt = "كاميرا مراقبة خارجية على جدار موقع في عُمان" },
        new HeroImage { Url = "/images/hero_bg4.jpg", Alt = "كاميرا قبّة داخلية ضمن نظام مراقبة" },
        new HeroImage { Url = "/images/hero_bg5.jpg", Alt = "كاميرا بولت خارجية مع جهاز تسجيل NVR" },
        new HeroImage { Url = "/images/hero_bg6.jpg", Alt = "شاشة مراقبة تعرض بث الكاميرات" },
    };

    private int CurrentImageIndex = 0;
    private System.Timers.Timer ImageRotationTimer;

    protected override void OnInitialized()
    {
        ImageRotationTimer = new System.Timers.Timer(5000); // تغيير الصورة كل 5 ثواني
        ImageRotationTimer.Elapsed += RotateImage;
        ImageRotationTimer.AutoReset = true;
        ImageRotationTimer.Enabled = true;
    }

    private void RotateImage(object sender, ElapsedEventArgs e)
    {
        CurrentImageIndex = (CurrentImageIndex + 1) % HeroImages.Count;
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        ImageRotationTimer?.Dispose();
    }
}

    public class HeroImage
    {
        public string Url { get; set; }
        public string Alt { get; set; }
    }
