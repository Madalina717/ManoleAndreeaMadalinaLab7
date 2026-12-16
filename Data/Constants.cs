namespace ManoleAndreeaMadalinaLab7.Data;

public static class Constants
{
    public static string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5242/"
            : "http://localhost:5242/";
}