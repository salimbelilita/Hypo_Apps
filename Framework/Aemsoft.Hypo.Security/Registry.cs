using System;

using Microsoft.Win32;

namespace Aemsoft.Hypo.Security
{

	public class Registry
	{
        public Registry()
		{			
		}

		static public void CreateSubKey(RegistryKey regKey, string key, string subKey )
		{			
			regKey = regKey.OpenSubKey( key, true );
			if ( regKey != null )
			{
				regKey.CreateSubKey( subKey );
			}				
		}

		static public void DeleteSubKey(RegistryKey regKey, string key, string subKey )
		{	
			
			RegistryKey regKeyToDelete = regKey.OpenSubKey( key + @"\" + subKey, true );
			if ( regKeyToDelete != null )
			{
				string[] subSubKeys = regKeyToDelete.GetSubKeyNames();
				if ( subSubKeys != null )
				{
					foreach ( string subSubKey in subSubKeys )
					{
						DeleteSubKey( regKey, key  + @"\" + subKey, subSubKey );
					}
				}
				regKeyToDelete = regKey.OpenSubKey( key, true );
				regKeyToDelete.DeleteSubKey( subKey, false );
			}				
		}

		static public void SetValue( RegistryKey regKey, string key, string valueName, object value )
		{

			regKey = regKey.OpenSubKey( key, true );
			if ( regKey != null )
			{
				regKey.SetValue( valueName, value );
			}


		}
		static public string[] GetSubFolders(RegistryKey regKey, string key )
		{			
			regKey = regKey.OpenSubKey( key, true );
			return regKey.GetSubKeyNames();			
		}

		static public string GetStringValue(RegistryKey regKey, string key, string valueName )
		{			
			regKey = regKey.OpenSubKey( key, true );
			if ( regKey != null )
			{
				return regKey.GetValue( valueName ) as string;
			}
			else
			{
				return null;
			}
		}
	}
}
