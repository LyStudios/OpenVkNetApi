using OpenVkNetApi.Utils;

sealed class EnumProbe
{
    [ApiParameter("mode")]
    public TestNonFlagsEnum Mode { get; set; }
}
