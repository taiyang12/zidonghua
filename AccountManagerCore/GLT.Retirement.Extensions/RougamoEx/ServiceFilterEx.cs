using Test.Retirement.IServices.AccountManager.Log;

namespace Test.Retirement.Extensions.RougamoEx
{
    public class ServiceFilterEx
    {
        private readonly ILogServices _logServices;

        public ServiceFilterEx(ILogServices logServices)
        {
            _logServices = logServices;
        }
    }
}