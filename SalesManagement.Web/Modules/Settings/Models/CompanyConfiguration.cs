using DSoft.Configuration;
using DSoft.Configuration.Providers;
using System;

namespace Settings.Models
{
    public class CompanyConfiguration : BaseConfiguration
    {
        private static Lazy<CompanyConfiguration> configuration = new Lazy<CompanyConfiguration>(() =>
        {
            var config = new CompanyConfiguration();
            config.Initialize();
            return config;
        });

        public static CompanyConfiguration Default => configuration.Value;

        public string Name { get; set; }
        public string Address { get; set; }
        public string Mobile { get; set; }

        public Company GetCompany()
        {
            return new Company
            {
                Name = Name,
                Address = Address,
                Mobile = Mobile
            };
        }

        public bool Write(ICompany company)
        {
            Name = company.Name;
            Address = company.Address;
            Mobile = company.Mobile;
            return Write();
        }

        protected override IConfigurationProvider OnCreateDefaultProvider(string sectionName, object configData)
        {
            return SaleManagementConfiguration.CreateConfigurationProvider<CompanyConfiguration>("Company");
        }
    }
}
