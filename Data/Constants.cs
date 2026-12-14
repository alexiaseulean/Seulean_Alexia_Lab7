namespace SeuleanAlexiaLab7.Data;

public static class Constants
{
#if ANDROID
    // emulatorul Android vede calculatorul la adresa 10.0.2.2
    public const string BaseAddress = "http://10.0.2.2:5176/";
#else
    public const string BaseAddress = "http://localhost:5176/";
#endif

    public const string ShopListsUrl = "api/shoplists";
}