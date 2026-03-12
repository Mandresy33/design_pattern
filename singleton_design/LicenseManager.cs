class LicenseManager {
    private static LicenseManager license;
    private string LicenseKey { get; set;}
    private LicenseManager() {
        LicenseKey = "AXZ-123-HEX";
    }
    public static LicenseManager Instance() {
        if(license == null) {
            license = new LicenseManager();
        }
        return license;
    }
    public void checkLicense() {
        Console.WriteLine("Valid license: " + LicenseKey);
    }
}