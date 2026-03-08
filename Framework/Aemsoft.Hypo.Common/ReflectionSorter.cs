using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Reflection;


namespace Aemsoft.Hypo.Common
{
    public class ReflectionSorter : IComparer
    {
        private string  _propertyName;
        private bool    _isReverse = false;        
        
        public ReflectionSorter( string propertyName, bool isReverse )
        {
            _propertyName = propertyName;
            _isReverse = isReverse;
        }

        public ReflectionSorter( string propertyName ) : this ( propertyName, false )
        {
        }

        #region IComparer Members

        public int Compare( object x, object y )
        {
            IComparable xVal = x.GetType().GetProperty( _propertyName ).GetValue( x, new object[0] ) as IComparable;
            IComparable yVal = y.GetType().GetProperty( _propertyName ).GetValue( y, new object[0] ) as IComparable;

            if ( ( !_isReverse ) && ( xVal != null ) )
            {
                return xVal.CompareTo( yVal );
            }
            else if ( ( _isReverse ) && ( yVal != null ) )
            {
                return yVal.CompareTo( xVal );
            }
            else
            {
                return 0;
            }
            
        }

        #endregion

        public static T[] SortObjectArray<T>(T[] dataSource, string propertyName, bool ascendent)
        {
            List<T> list = new List<T>(dataSource);

            list.Sort(delegate(T x, T y)
            {
                PropertyInfo xInfo = x.GetType().GetProperty(propertyName);
                IComparable valueX = xInfo.GetValue(x, new object[0]) as IComparable;

                PropertyInfo yInfo = y.GetType().GetProperty(propertyName);
                IComparable valueY = yInfo.GetValue(y, new object[0]) as IComparable;

                if (valueX == null && valueY == null)
                {
                    return 0;
                }
                else if (valueX == null && ascendent == true)
                {
                    return -1;
                }
                else if (valueX == null && ascendent == false)
                {
                    return 1;
                }
                else if (valueY == null && ascendent == true)
                {
                    return 1;
                }
                else if (valueY == null && ascendent == false)
                {
                    return -1;
                }
                else if (ascendent)
                {
                    return valueX.CompareTo(valueY);
                }
                else
                {
                    return valueY.CompareTo(valueX);
                }
            });

            return list.ToArray();
        }
    }

    public class ReflectionSorter<T> : IComparer<T>
    {
        private string _propertyName;
        private bool _isReverse = false;


        public ReflectionSorter( string propertyName, bool isReverse )
        {
            _propertyName = propertyName;
            _isReverse = isReverse;
        }

        public ReflectionSorter( string propertyName )
            : this( propertyName, false )
        {
        }     

        #region IComparer<T> Members

        public int Compare( T x, T y )
        {
            IComparable xVal = x.GetType().GetProperty( _propertyName ).GetValue( x, new object[0] ) as IComparable;
            IComparable yVal = y.GetType().GetProperty( _propertyName ).GetValue( y, new object[0] ) as IComparable;

            if ( ( !_isReverse ) && ( xVal != null ) )
            {
                return xVal.CompareTo( yVal );
            }
            else if ( ( _isReverse ) && ( yVal != null ) )
            {
                return yVal.CompareTo( xVal );
            }
            else
            {
                return 0;
            }
        }

        #endregion
    }
}
