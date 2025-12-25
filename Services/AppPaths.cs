using System;
using System.IO;

namespace RealEstateAgency.Services;

public static class AppPaths
{
    public static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");

    public static string Clients => Path.Combine(DataDir, "clients.json");
    public static string Requests => Path.Combine(DataDir, "requests.json");
    public static string Offers => Path.Combine(DataDir, "offers.json");
    public static string Deals => Path.Combine(DataDir, "deals.json");
}
