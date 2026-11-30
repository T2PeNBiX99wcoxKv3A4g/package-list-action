using System;
using System.Linq;
using Serilog;

namespace VRC.PackageManagement.Automation;

public static class Program
{
    public static int Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console()
            .CreateLogger();

        if (args.Any(argument => argument is "--help" or "-h" or "/?"))
        {
            Console.WriteLine(ListingBuildSettings.Usage);
            return 0;
        }

        try
        {
            var settings = ListingBuildSettings.Parse(args);
            new Build(settings).BuildRepoListing().GetAwaiter().GetResult();
            return 0;
        }
        catch (Exception exception)
        {
            Log.Fatal(exception, "Listing build failed");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
