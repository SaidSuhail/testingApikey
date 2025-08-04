namespace testingApikey
{
    // Change from class to interface, and remove method body.
    public interface IApiKeyRotationService
    {
        string RotateApiKey();

        string GetCurrentApiKey(); // <-- Add this

    }
}
