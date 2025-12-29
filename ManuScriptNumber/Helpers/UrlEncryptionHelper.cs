using Microsoft.AspNetCore.DataProtection;

namespace ManuScriptNumber.Helpers
{
    public class UrlEncryptionHelper
    {
        private readonly IDataProtector _protector;

        public UrlEncryptionHelper(IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector("AlumniMeet.Id.Protector");
        }

        public string EncryptId(int id)
        {
            return _protector.Protect(id.ToString());
        }

        public int DecryptId(string encryptedId)
        {
            return int.Parse(_protector.Unprotect(encryptedId));
        }
    }
}
