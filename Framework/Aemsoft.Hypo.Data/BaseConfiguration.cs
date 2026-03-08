using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration; 

namespace Aemsoft.Hypo.Data
{
    public static class BaseConfiguration
	{
		public static void SaveConfiguration()
		{
			System.Configuration.Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

			config.AppSettings.Settings.Clear();
			foreach (string settingKey in ConfigurationManager.AppSettings.Keys)
			{
				string settingValue = ConfigurationManager.AppSettings[settingKey];
				if (settingValue != null)
					config.AppSettings.Settings.Add(settingKey, settingValue);
			}
			config.Save();
		}
	}    
}
