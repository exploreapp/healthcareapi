using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

public static class FirebaseInitializer
{
    public static void Init()
    {
        if (FirebaseApp.DefaultInstance == null)
        {
            FirebaseApp.Create(new AppOptions
            {
                Credential = GoogleCredential.FromFile("healthcare-d1ae0-firebase-adminsdk-fbsvc-ffd09bb334.json"),
                ProjectId = "healthcare-d1ae0"
                //Credential = GoogleCredential.GetApplicationDefault()
            });
        }
    }
}
