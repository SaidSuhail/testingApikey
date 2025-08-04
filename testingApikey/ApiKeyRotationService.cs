using System.Security.Cryptography;
using System.Text;

namespace testingApikey
{
    public class ApiKeyRotationService : IApiKeyRotationService
    {
        private readonly AppDbContext _appDbContext;
       
        public ApiKeyRotationService(ILogger<ApiKeyRotationService> logger, IServiceProvider serviceProvider, AppDbContext appDbContext)
        {
           
            _appDbContext = appDbContext;
        }


        public string RotateApiKey()
        {
            var master = _appDbContext.MasterApiKeys.FirstOrDefault();
            if(master == null)
            {
                master = new MasterApiKey
                {
                    KeyName = "MasterKey",
                    LastRotated = DateTime.UtcNow
                };
                _appDbContext.MasterApiKeys.Add(master);
            }

            var masterkey = master.KeyName;

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(masterkey + DateTime.UtcNow.Ticks));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString()));
            var convert = Convert.ToBase64String(hash);
            
            master.KeyValue = convert;
            master.LastRotated = DateTime.UtcNow;
            _appDbContext.SaveChanges();
            return convert;
        }
        public string GetCurrentApiKey()
        {
            var master = _appDbContext.MasterApiKeys.FirstOrDefault();
            return master?.KeyValue ?? "API key not found.";
        }
    }

}
