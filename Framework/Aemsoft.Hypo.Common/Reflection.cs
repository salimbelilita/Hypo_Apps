using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Aemsoft.Hypo.Common
{
	public class Reflection
	{
        public static Hashtable GetFieldCustomAttribute( Type type ) 
		{
			Hashtable fieldCustomAttributes = new Hashtable();
			foreach( FieldInfo fInfo in type.GetFields() )
			{
				fieldCustomAttributes[fInfo.Name] = fInfo.GetCustomAttributes( true );
			}
			return fieldCustomAttributes;
		}
		
        public static Hashtable GetPropertyCustomAttribute( Type type, Type attributeType ) 
		{
			Hashtable propertyCustomAttributes = new Hashtable();
			foreach( PropertyInfo pInfo in type.GetProperties() )
			{
				object[] attributes = pInfo.GetCustomAttributes( attributeType , true );

				if ( ( attributes != null ) && ( attributes.Length == 1 ) )
				{
					propertyCustomAttributes[pInfo.Name] = attributes[0];
				}
			}
			return propertyCustomAttributes;
		}

        public static Dictionary<PropertyInfo, AttributeType> GetPropertyCustomAttribute<AttributeType>( Type type ) where AttributeType : Attribute
        {
         
            Dictionary<PropertyInfo, AttributeType> propertyCustomAttributes = new Dictionary<PropertyInfo, AttributeType>( );
			foreach( PropertyInfo pInfo in type.GetProperties() )
			{
                object[ ] attributes = pInfo.GetCustomAttributes( typeof( AttributeType ), true );

				if ( ( attributes != null ) && ( attributes.Length == 1 ) )
				{
                    propertyCustomAttributes[pInfo] = (AttributeType) attributes[0];
				}
			}
			return propertyCustomAttributes;
        }

        public static AttributeType GetPropertyCustomAttribute<AttributeType>( string propertyName, Type type ) where AttributeType : Attribute
        {
            AttributeType attribute = default( AttributeType );
            PropertyInfo pInfo = type.GetProperty( propertyName );
            if ( pInfo != null )
            {
                object[] attributes = pInfo.GetCustomAttributes( typeof( AttributeType ), true );
                if ( ( attributes != null ) && ( attributes.Length == 1 ) )
                {
                    attribute = (AttributeType) attributes[0];
                }
            }                           
            return attribute;
        }
		
        public static Hashtable GetPropertyCustomAttributeDerivedFrom( Type type, Type attributeBaseType )
		{	
			Hashtable propertyCustomAttributes = new Hashtable();
			foreach( PropertyInfo pInfo in type.GetProperties() )
			{
				object[] attributes = pInfo.GetCustomAttributes( true );

				foreach ( Attribute att in attributes )
				{
					if ( att.GetType().IsSubclassOf(attributeBaseType) )
					{
						if ( propertyCustomAttributes[pInfo.Name] == null )
						{
							propertyCustomAttributes[pInfo.Name] = new ArrayList();
						}
						((ArrayList)propertyCustomAttributes[pInfo.Name]).Add( att );
					}
				}
			}
			return propertyCustomAttributes;
		}

        public static Type FindBaseGenericType( Type typeToSearchIn, Type typeToFind )
        {
            if ( ( typeToSearchIn.IsGenericType ) && (  typeToSearchIn.GetGenericTypeDefinition() == typeToFind ) )
            {
                return typeToSearchIn;
            }
            else if ( typeToSearchIn.BaseType != null )
            {
                return FindBaseGenericType( typeToSearchIn.BaseType, typeToFind );
            }
            else
            {
                return null;
            }
        }
        
		public static object GetValue( object obj, string propertyName )
		{
			object propertyValue = null;			
			FieldInfo fieldInfo = obj.GetType().GetField(propertyName);
			if (fieldInfo != null)
			{
				propertyValue = fieldInfo.GetValue(obj);                
			}
			else
			{
				PropertyInfo propertyInfo = obj.GetType().GetProperty(propertyName);
				if ((propertyInfo != null) && (propertyInfo.CanRead))
				{
					propertyValue = propertyInfo.GetValue(obj,null);
				}
			}
			return propertyValue;
		}

        public static Type GetType( object obj, string propertyName )
        {
            Type propertyType = null;

            FieldInfo fieldInfo = obj.GetType( ).GetField( propertyName );

            if ( fieldInfo != null )
            {
                propertyType = fieldInfo.FieldType;
            }
            else
            {
                PropertyInfo propertyInfo = obj.GetType( ).GetProperty( propertyName );
                if ( propertyInfo != null )
                {
                    propertyType = propertyInfo.PropertyType;
                }
            }
            return propertyType;
        }

        public static T GetValue<T>( object obj, string propertyName )
        {
            T propertyValue = default( T );

            FieldInfo fieldInfo = obj.GetType( ).GetField( propertyName );

            if ( fieldInfo != null )
            {
                propertyValue = (T)fieldInfo.GetValue( obj );
            }
            else
            {
                PropertyInfo propertyInfo = obj.GetType( ).GetProperty( propertyName );
                if ( ( propertyInfo != null ) && ( propertyInfo.CanRead ) )
                {
                    propertyValue = (T)propertyInfo.GetValue( obj, null );
                }
            }
            return propertyValue;
        }


        public static void SetValue( object obj, string propertyName, object value )
        {
            FieldInfo fieldInfo = obj.GetType( ).GetField( propertyName );

            if ( fieldInfo != null )
            {
                fieldInfo.SetValue( obj, value );
            }
            else
            {
                PropertyInfo propertyInfo = obj.GetType( ).GetProperty( propertyName );
                if ( ( propertyInfo != null ) && ( propertyInfo.CanWrite ) )
                {
                    propertyInfo.SetValue( obj, value, new object[0] );
                }
            }
        }


        public static PropertyInfo FindFirstMatchingProperty( Type type, string propertyName )
        {
            foreach ( PropertyInfo i in type.GetProperties( ) )
            {
                if ( i.Name.ToUpper( ) == propertyName.ToUpper( ) )
                {
                    return i;
                }
            }   
            return null;
        }

        public static AttributeType GetClassSingleCustomAttribute<AttributeType>( Type type )
        {
            AttributeType attribute = default( AttributeType );
            object[] attributes = type.GetCustomAttributes( typeof( AttributeType ), true );
            if ( ( attributes != null ) && ( attributes.Length == 1 ) )
            {
                attribute = (AttributeType) attributes[0];
            }
            return attribute;
        }


        public static PropertyInfo FindProperty(ICollection propertiesInfo, string propertyName)
        {
            foreach (PropertyInfo info in propertiesInfo)
            {
                if (info.Name == propertyName)
                {
                    return info;
                }
            }
            return null;
        }
    }
}
