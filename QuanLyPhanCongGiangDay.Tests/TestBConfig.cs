using System.Runtime.CompilerServices;
[assembly:Xunit.CollectionBehavior(DisableTestParallelization=true)]
internal static class TestBConfig
{
    [ModuleInitializer] internal static void Init() =>
        Environment.SetEnvironmentVariable("MTA_TMS_FINAL_CONNECTION_STRING",@"Server=.\SQLEXPRESS;Database=PhanCongGiangDay_Final_Test;Integrated Security=True;TrustServerCertificate=True");
}